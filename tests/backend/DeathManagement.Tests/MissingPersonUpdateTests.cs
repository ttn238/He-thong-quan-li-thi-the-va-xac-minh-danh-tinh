using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[CollectionDefinition("MissingPerson access", DisableParallelization = true)]
public class MissingPersonAccessCollection { }

[Collection("MissingPerson access")]
public class MissingPersonUpdateTests
{
    private class FakeMissingPersonRepository : IMissingPersonRepository
    {
        public Task<MissingPersonDetailDto?> GetDetailByIdAsync(long id, long user, bool images, bool matches) => throw new NotSupportedException();
        public List<MissingPerson> Database { get; } = new();
        public List<string> ActionLogs { get; } = new();

        public Task<MissingPerson?> GetByIdAsync(long id, bool includeRelatives = true)
        {
            var item = Database.FirstOrDefault(x => x.MaHoSoMatTich == id);
            return Task.FromResult(item);
        }

        public Task<(List<MissingPerson> Items, int Total)> GetPagedListAsync(string? keyword = null, string? status = null, int page = 1, int pageSize = 20)
        {
            return FilterAsync(new MissingPersonFilterRequest { Keyword = keyword, TrangThai = status, Page = page, PageSize = pageSize });
        }

        public Task<(List<MissingPerson> Items, int Total)> FilterAsync(
            MissingPersonFilterRequest filter, long? currentUserId = null, bool isOwnScope = false)
        {
            var q = Database.AsQueryable();

            // Phân quyền theo phạm vi người tạo
            if (isOwnScope && currentUserId.HasValue)
                q = q.Where(x => !x.MaNguoiTao.HasValue || x.MaNguoiTao == currentUserId.Value);

            // Giới tính 
            if (!string.IsNullOrWhiteSpace(filter.GioiTinh) &&
                !filter.GioiTinh.Equals("TatCa", StringComparison.OrdinalIgnoreCase))
                q = q.Where(x => x.GioiTinh == filter.GioiTinh.Trim());

            // Trạng thái
            if (!string.IsNullOrWhiteSpace(filter.TrangThai) &&
                !filter.TrangThai.Equals("TatCa", StringComparison.OrdinalIgnoreCase))
                q = q.Where(x => x.TrangThai == filter.TrangThai.Trim());

            // Lọc độ tuổi
            var today = DateTime.UtcNow.Date;
            if (filter.TuTuoi.HasValue)
            {
                var maxBirth = today.AddYears(-filter.TuTuoi.Value);
                q = q.Where(x => x.NgaySinh.HasValue && x.NgaySinh.Value <= maxBirth);
            }
            if (filter.DenTuoi.HasValue)
            {
                var minBirth = today.AddYears(-(filter.DenTuoi.Value + 1)).AddDays(1);
                q = q.Where(x => x.NgaySinh.HasValue && x.NgaySinh.Value >= minBirth);
            }

            // Khoảng thời gian mất tích
            if (filter.TuNgay.HasValue)
                q = q.Where(x => x.ThoiGianMatTich.HasValue && x.ThoiGianMatTich.Value >= filter.TuNgay.Value);
            if (filter.DenNgay.HasValue)
                q = q.Where(x => x.ThoiGianMatTich.HasValue && x.ThoiGianMatTich.Value <= filter.DenNgay.Value);

            // Nơi mất tích
            if (!string.IsNullOrWhiteSpace(filter.NoiMatTich))
                q = q.Where(x => x.NoiMatTich != null && x.NoiMatTich.Contains(filter.NoiMatTich.Trim()));

            // Từ khóa tự do
            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.Trim();
                q = q.Where(x =>
                    x.HoTen.Contains(kw) ||
                    (x.NoiMatTich != null && x.NoiMatTich.Contains(kw)) ||
                    (x.DacDiemNhanDang != null && x.DacDiemNhanDang.Contains(kw)));
            }

            var total = q.Count();
            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            var items = q.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult((items, total));
        }

        public Task<MissingPerson> CreateAsync(MissingPerson entity, List<UpdateRelativeDto>? relatives, long? userId)
        {
            entity.MaHoSoMatTich = Database.Count + 1;
            entity.MaNguoiTao = userId;
            if (relatives != null)
            {
                long relId = 1;
                foreach (var r in relatives)
                {
                    entity.NguoiThans.Add(new Relative
                    {
                        MaNguoiThan = relId++,
                        HoTen = r.HoTen,
                        QuanHe = r.QuanHe,
                        SoDienThoai = r.SoDienThoai,
                        DiaChi = r.DiaChi,
                        MaHoSoMatTich = entity.MaHoSoMatTich
                    });
                }
            }
            Database.Add(entity);
            ActionLogs.Add($"CREATE#{entity.MaHoSoMatTich}");
            return Task.FromResult(entity);
        }

        public Task UpdateAsync(MissingPerson entity, List<UpdateRelativeDto> relatives, long? userId)
        {
            var existing = Database.FirstOrDefault(x => x.MaHoSoMatTich == entity.MaHoSoMatTich)
                ?? throw new KeyNotFoundException("Not found");

            existing.HoTen = entity.HoTen;
            existing.NgaySinh = entity.NgaySinh;
            existing.GioiTinh = entity.GioiTinh;
            existing.ThoiGianMatTich = entity.ThoiGianMatTich;
            existing.NoiMatTich = entity.NoiMatTich;
            existing.DacDiemNhanDang = entity.DacDiemNhanDang;

            // Sync relatives
            var incomingIds = relatives.Where(r => r.MaNguoiThan.HasValue && r.MaNguoiThan.Value > 0)
                .Select(r => r.MaNguoiThan!.Value).ToHashSet();

            // Delete removed
            var toRemove = existing.NguoiThans.Where(r => !incomingIds.Contains(r.MaNguoiThan)).ToList();
            foreach (var r in toRemove) existing.NguoiThans.Remove(r);

            // Update existing or add new
            long nextRelId = 100;
            foreach (var r in relatives)
            {
                if (r.MaNguoiThan.HasValue && r.MaNguoiThan.Value > 0)
                {
                    var existingRel = existing.NguoiThans.FirstOrDefault(x => x.MaNguoiThan == r.MaNguoiThan.Value);
                    if (existingRel != null)
                    {
                        existingRel.HoTen = r.HoTen;
                        existingRel.QuanHe = r.QuanHe;
                        existingRel.SoDienThoai = r.SoDienThoai;
                        existingRel.DiaChi = r.DiaChi;
                    }
                }
                else
                {
                    existing.NguoiThans.Add(new Relative
                    {
                        MaNguoiThan = nextRelId++,
                        HoTen = r.HoTen,
                        QuanHe = r.QuanHe,
                        SoDienThoai = r.SoDienThoai,
                        DiaChi = r.DiaChi,
                        MaHoSoMatTich = existing.MaHoSoMatTich
                    });
                }
            }

            ActionLogs.Add($"UPDATE#{existing.MaHoSoMatTich}");
            return Task.CompletedTask;
        }

        public Task UpdateCharacteristicsAsync(long id, decimal? chieuCao, string? dacDiemNhanDang, long? userId)
        {
            var existing = Database.FirstOrDefault(x => x.MaHoSoMatTich == id)
                ?? throw new KeyNotFoundException("Not found");
            existing.ChieuCao = chieuCao;
            existing.DacDiemNhanDang = dacDiemNhanDang;
            ActionLogs.Add($"UPDATE_CHARS#{id}");
            return Task.CompletedTask;
        }

        public Task ChangeStatusAsync(long id, string newStatus, string? reason, long? userId)
        {
            var existing = Database.FirstOrDefault(x => x.MaHoSoMatTich == id)
                ?? throw new KeyNotFoundException("Not found");

            var current = existing.TrangThai;
            existing.TrangThai = newStatus;
            ActionLogs.Add($"CHANGE_STATUS#{id}:{current}->{newStatus}");
            return Task.CompletedTask;
        }

        public Task<bool> IsValidStatusTransitionAsync(string currentStatus, string newStatus)
        {
            return Task.FromResult(MissingPerson.IsValidStatusTransition(currentStatus, newStatus));
        }
    }

    private static void SetUser(string userId, string role, string perm)
    {
        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(
            new[]
            {
                new Claim("sub", userId),
                new Claim("role", role),
                new Claim("perm", perm)
            }, "test"));
    }

    // ─────────────────────────────────────────────────────────────
    // 1. Tests for UpdateAsync (Quyền, DaDong, Validate, Transaction)
    // ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_WhenRecordIsDaDong_ThrowsInvalidOperationException()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:UPDATE:ALL");
        try
        {
            var repo = new FakeMissingPersonRepository();
            repo.Database.Add(new MissingPerson
            {
                MaHoSoMatTich = 10,
                HoTen = "Nguyễn Văn A",
                TrangThai = MissingPerson.StatusDaDong,
                MaNguoiTao = 1
            });

            var service = new MissingPersonService(repo);
            var req = new UpdateMissingPersonRequest
            {
                HoTen = "Nguyễn Văn A (Cập nhật)",
                GioiTinh = "Nam"
            };

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(10, req));
            Assert.Contains("DaDong", ex.Message);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task UpdateAsync_WhenCitizenEditsOthersRecord_ThrowsForbiddenException()
    {
        var prev = AccessControl.PrincipalProvider;
        // User 2 is NGUOI_DAN with OWN scope
        SetUser("2", "NGUOI_DAN", "MISSING_PERSON:UPDATE:OWN");
        try
        {
            var repo = new FakeMissingPersonRepository();
            // Record created by User 1
            repo.Database.Add(new MissingPerson
            {
                MaHoSoMatTich = 1,
                HoTen = "Trần Thị B",
                TrangThai = MissingPerson.StatusDangTimKiem,
                MaNguoiTao = 1
            });

            var service = new MissingPersonService(repo);
            var req = new UpdateMissingPersonRequest { HoTen = "Trần Thị B Mới", GioiTinh = "Nu" };

            await Assert.ThrowsAsync<ForbiddenException>(() => service.UpdateAsync(1, req));
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task UpdateAsync_WhenCitizenEditsOwnRecord_Succeeds()
    {
        var prev = AccessControl.PrincipalProvider;
        // User 2 is NGUOI_DAN with OWN scope
        SetUser("2", "NGUOI_DAN", "MISSING_PERSON:UPDATE:OWN");
        try
        {
            var repo = new FakeMissingPersonRepository();
            // Record created by User 2
            repo.Database.Add(new MissingPerson
            {
                MaHoSoMatTich = 5,
                HoTen = "Lê Văn C",
                TrangThai = MissingPerson.StatusDangTimKiem,
                MaNguoiTao = 2,
                NguoiThans = new List<Relative>
                {
                    new Relative { MaNguoiThan = 1, HoTen = "Người thân cũ", QuanHe = "Bố", MaHoSoMatTich = 5 }
                }
            });

            var service = new MissingPersonService(repo);
            var req = new UpdateMissingPersonRequest
            {
                HoTen = "Lê Văn C (Đã sửa)",
                GioiTinh = "Nam",
                NoiMatTich = "Hà Nội",
                DacDiemNhanDang = "Vết sẹo trán",
                NguoiThans = new List<UpdateRelativeDto>
                {
                    new UpdateRelativeDto { MaNguoiThan = 1, HoTen = "Người thân sửa tên", QuanHe = "Cha" },
                    new UpdateRelativeDto { HoTen = "Người thân mới thêm", QuanHe = "Mẹ" }
                }
            };

            var result = await service.UpdateAsync(5, req);

            Assert.Equal("Lê Văn C (Đã sửa)", result.HoTen);
            Assert.Equal("Vết sẹo trán", result.DacDiemNhanDang);
            Assert.Equal(2, result.NguoiThans.Count);
            Assert.Contains(result.NguoiThans, x => x.HoTen == "Người thân sửa tên" && x.QuanHe == "Cha");
            Assert.Contains(result.NguoiThans, x => x.HoTen == "Người thân mới thêm");
            Assert.Contains("UPDATE#5", repo.ActionLogs);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task UpdateAsync_WhenOfficerEditsAnyRecord_Succeeds()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("99", "CONG_AN", "MISSING_PERSON:UPDATE:ALL");
        try
        {
            var repo = new FakeMissingPersonRepository();
            repo.Database.Add(new MissingPerson
            {
                MaHoSoMatTich = 8,
                HoTen = "Phạm Văn D",
                TrangThai = MissingPerson.StatusDangTimKiem,
                MaNguoiTao = 1
            });

            var service = new MissingPersonService(repo);
            var req = new UpdateMissingPersonRequest
            {
                HoTen = "Phạm Văn D Đã Cập Nhật",
                GioiTinh = "Nam",
                ThoiGianMatTich = DateTime.Now.AddDays(-2)
            };

            var result = await service.UpdateAsync(8, req);
            Assert.Equal("Phạm Văn D Đã Cập Nhật", result.HoTen);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task UpdateAsync_WhenFutureDateProvided_ThrowsArgumentException()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:UPDATE:ALL");
        try
        {
            var repo = new FakeMissingPersonRepository();
            repo.Database.Add(new MissingPerson { MaHoSoMatTich = 1, HoTen = "Test", TrangThai = MissingPerson.StatusDangTimKiem });

            var service = new MissingPersonService(repo);
            var req = new UpdateMissingPersonRequest
            {
                HoTen = "Test",
                ThoiGianMatTich = DateTime.Now.AddDays(2) // Future date
            };

            var ex = await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateAsync(1, req));
            Assert.Contains("tương lai", ex.Message);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    // ─────────────────────────────────────────────────────────────
    // 2. Tests for ChangeStatusAsync (fn_ChuyenTrangThaiHopLe & Log)
    // ─────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("DangTimKiem", "CoHoSoNghiVan", true)]
    [InlineData("DangTimKiem", "DaDong", true)]
    [InlineData("CoHoSoNghiVan", "DangTimKiem", true)]
    [InlineData("CoHoSoNghiVan", "DaTimThay", true)]
    [InlineData("DaTimThay", "DaDong", true)]
    [InlineData("DaDong", "DangTimKiem", true)] // Reopening
    [InlineData("DangTimKiem", "DaTimThay", false)] // Invalid jump
    [InlineData("DaDong", "DaTimThay", false)] // Invalid jump
    [InlineData("DaDong", "CoHoSoNghiVan", false)] // Invalid jump
    public async Task ChangeStatusAsync_ValidatesTransitionsAccordingToSqlFunction(
        string currentStatus, string targetStatus, bool shouldSucceed)
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:UPDATE:ALL");
        try
        {
            var repo = new FakeMissingPersonRepository();
            repo.Database.Add(new MissingPerson
            {
                MaHoSoMatTich = 20,
                HoTen = "Test Status Person",
                TrangThai = currentStatus
            });

            var service = new MissingPersonService(repo);

            if (shouldSucceed)
            {
                var result = await service.ChangeStatusAsync(20, targetStatus, "Chuyển theo quy trình");
                Assert.Equal(targetStatus, result.TrangThai);
                Assert.Contains($"CHANGE_STATUS#20:{currentStatus}->{targetStatus}", repo.ActionLogs);
            }
            else
            {
                var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                    () => service.ChangeStatusAsync(20, targetStatus, "Chuyển nhảy cóc"));
                Assert.Contains("Không cho phép chuyển trạng thái", ex.Message);
            }
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    // ─────────────────────────────────────────────────────────────
    // 3. Tests for MissingPersonController Endpoints
    // ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Controller_PutEndpoint_ReturnsOkOrNotFound()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:UPDATE:ALL");
        try
        {
            var repo = new FakeMissingPersonRepository();
            repo.Database.Add(new MissingPerson { MaHoSoMatTich = 100, HoTen = "Người A", TrangThai = MissingPerson.StatusDangTimKiem });

            var service = new MissingPersonService(repo);
            var controller = new MissingPersonController(service);

            // Valid ID
            var okResult = await controller.Update(100, new UpdateMissingPersonRequest { HoTen = "Người A Sửa", GioiTinh = "Nam" });
            var ok = Assert.IsType<OkObjectResult>(okResult.Result);
            var dto = Assert.IsType<MissingPersonDto>(ok.Value);
            Assert.Equal("Người A Sửa", dto.HoTen);

            // Non-existent ID
            var notFound = await controller.Update(999, new UpdateMissingPersonRequest { HoTen = "Không có" });
            Assert.IsType<NotFoundObjectResult>(notFound.Result);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task Controller_PatchStatusEndpoint_ReturnsOkOrBadRequest()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:UPDATE:ALL");
        try
        {
            var repo = new FakeMissingPersonRepository();
            repo.Database.Add(new MissingPerson { MaHoSoMatTich = 50, HoTen = "Người B", TrangThai = MissingPerson.StatusDangTimKiem });

            var service = new MissingPersonService(repo);
            var controller = new MissingPersonController(service);

            // Valid status change: DangTimKiem -> CoHoSoNghiVan
            var okResult = await controller.ChangeStatus(50, new ChangeMissingPersonStatusRequest
            {
                TrangThaiMoi = MissingPerson.StatusCoHoSoNghiVan,
                LyDo = "Tìm thấy thi thể nghi vấn khớp 85%"
            });
            Assert.IsType<OkObjectResult>(okResult.Result);

            // Invalid status change: CoHoSoNghiVan -> DaDong (must go through DaTimThay or back to DangTimKiem)
            var badResult = await controller.ChangeStatus(50, new ChangeMissingPersonStatusRequest
            {
                TrangThaiMoi = MissingPerson.StatusDaDong
            });
            Assert.IsType<BadRequestObjectResult>(badResult.Result);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }
}
