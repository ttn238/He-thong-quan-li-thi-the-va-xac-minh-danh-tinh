using System.Security.Claims;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Xunit;

namespace DeathManagement.Tests;

/// <summary>
/// Bộ kiểm thử cho Task 8.8 — Lọc dữ liệu hồ sơ người mất tích đa tiêu chí
/// Các test case bao gồm: lọc giới tính, trạng thái, độ tuổi, thời gian, địa bàn, từ khóa tự do
/// và phân quyền theo scope OWN (Người dân)
/// </summary>
[CollectionDefinition("MissingPerson filter", DisableParallelization = true)]
public class MissingPersonFilterCollection { }

[Collection("MissingPerson filter")]
public class MissingPersonFilterTests
{
    // ─── Fake Repository dùng riêng cho bộ test 8.8 ───────────────
    private class FakeFilterRepo : IMissingPersonRepository
    {
        public Task<MissingPersonDetailDto?> GetDetailByIdAsync(long id, long user, bool images, bool matches) => throw new NotSupportedException();
        public List<MissingPerson> Database { get; } = new();

        public Task<MissingPerson?> GetByIdAsync(long id, bool includeRelatives = true)
            => Task.FromResult(Database.FirstOrDefault(x => x.MaHoSoMatTich == id));

        public Task<(List<MissingPerson> Items, int Total)> GetPagedListAsync(
            string? keyword = null, string? status = null, int page = 1, int pageSize = 20)
            => FilterAsync(new MissingPersonFilterRequest { Keyword = keyword, TrangThai = status, Page = page, PageSize = pageSize });

        public Task<(List<MissingPerson> Items, int Total)> FilterAsync(
            MissingPersonFilterRequest filter, long? currentUserId = null, bool isOwnScope = false)
        {
            var q = Database.AsQueryable();

            if (isOwnScope && currentUserId.HasValue)
                q = q.Where(x => !x.MaNguoiTao.HasValue || x.MaNguoiTao == currentUserId.Value);

            if (!string.IsNullOrWhiteSpace(filter.GioiTinh) &&
                !filter.GioiTinh.Equals("TatCa", StringComparison.OrdinalIgnoreCase))
                q = q.Where(x => x.GioiTinh == filter.GioiTinh.Trim());

            if (!string.IsNullOrWhiteSpace(filter.TrangThai) &&
                !filter.TrangThai.Equals("TatCa", StringComparison.OrdinalIgnoreCase))
                q = q.Where(x => x.TrangThai == filter.TrangThai.Trim());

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

            if (filter.TuNgay.HasValue)
                q = q.Where(x => x.ThoiGianMatTich.HasValue && x.ThoiGianMatTich.Value >= filter.TuNgay.Value);
            if (filter.DenNgay.HasValue)
                q = q.Where(x => x.ThoiGianMatTich.HasValue && x.ThoiGianMatTich.Value <= filter.DenNgay.Value);

            if (!string.IsNullOrWhiteSpace(filter.NoiMatTich))
            {
                var nmt = filter.NoiMatTich.Trim();
                q = q.Where(x => x.NoiMatTich != null && x.NoiMatTich.Contains(nmt));
            }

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
            Database.Add(entity);
            return Task.FromResult(entity);
        }

        public Task UpdateAsync(MissingPerson entity, List<UpdateRelativeDto> relatives, long? userId)
            => Task.CompletedTask;

        public Task UpdateCharacteristicsAsync(long id, decimal? chieuCao, string? dacDiemNhanDang, long? userId)
            => Task.CompletedTask;

        public Task ChangeStatusAsync(long id, string newStatus, string? reason, long? userId)
            => Task.CompletedTask;

        public Task<bool> IsValidStatusTransitionAsync(string currentStatus, string newStatus)
            => Task.FromResult(MissingPerson.IsValidStatusTransition(currentStatus, newStatus));
    }

    // Helper: gán user đã xác thực với quyền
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

    // ─── Seed dữ liệu mẫu ─────────────────────────────────────────
    private static FakeFilterRepo SeedRepo()
    {
        var repo = new FakeFilterRepo();
        var today = DateTime.UtcNow.Date;

        repo.Database.AddRange(new[]
        {
            new MissingPerson {
                MaHoSoMatTich = 1, HoTen = "Nguyễn Văn A",
                GioiTinh = "Nam", TrangThai = MissingPerson.StatusDangTimKiem,
                NgaySinh = today.AddYears(-30), // 30 tuổi
                ThoiGianMatTich = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc),
                NoiMatTich = "Hà Nội, Quận Hoàn Kiếm",
                DacDiemNhanDang = "Vết sẹo tay trái",
                MaNguoiTao = 10
            },
            new MissingPerson {
                MaHoSoMatTich = 2, HoTen = "Trần Thị B",
                GioiTinh = "Nu", TrangThai = MissingPerson.StatusCoHoSoNghiVan,
                NgaySinh = today.AddYears(-45), // 45 tuổi
                ThoiGianMatTich = new DateTime(2026, 3, 20, 14, 0, 0, DateTimeKind.Utc),
                NoiMatTich = "TP Hồ Chí Minh, Quận 1",
                MaNguoiTao = 20
            },
            new MissingPerson {
                MaHoSoMatTich = 3, HoTen = "Lê Văn C",
                GioiTinh = "Nam", TrangThai = MissingPerson.StatusDaTimThay,
                NgaySinh = today.AddYears(-60), // 60 tuổi
                ThoiGianMatTich = new DateTime(2025, 11, 10, 10, 0, 0, DateTimeKind.Utc),
                NoiMatTich = "Đà Nẵng, Quận Hải Châu",
                MaNguoiTao = 10
            },
            new MissingPerson {
                MaHoSoMatTich = 4, HoTen = "Phạm Thị D",
                GioiTinh = "Nu", TrangThai = MissingPerson.StatusDaDong,
                NgaySinh = today.AddYears(-25), // 25 tuổi
                ThoiGianMatTich = new DateTime(2026, 5, 1, 9, 0, 0, DateTimeKind.Utc),
                NoiMatTich = "Hà Nội, Quận Đống Đa",
                MaNguoiTao = 20
            },
            new MissingPerson {
                MaHoSoMatTich = 5, HoTen = "Hoàng Văn E",
                GioiTinh = "Nam", TrangThai = MissingPerson.StatusDangTimKiem,
                NgaySinh = today.AddYears(-15), // 15 tuổi
                ThoiGianMatTich = new DateTime(2026, 6, 15, 7, 0, 0, DateTimeKind.Utc),
                NoiMatTich = "Cần Thơ, Quận Ninh Kiều",
                DacDiemNhanDang = "Cao 1m55 mang ba lô xanh",
                MaNguoiTao = 10
            }
        });

        return repo;
    }

    // ─── TEST CASES ────────────────────────────────────────────────

    [Fact]
    public async Task Filter_NoFilter_ReturnsAllRecords()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest());
            Assert.Equal(5, total);
            Assert.Equal(5, items.Count);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByGioiTinhNam_ReturnsOnlyMale()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest { GioiTinh = "Nam" });
            Assert.Equal(3, total);
            Assert.All(items, x => Assert.Equal("Nam", x.GioiTinh));
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByGioiTinhNu_ReturnsOnlyFemale()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest { GioiTinh = "Nu" });
            Assert.Equal(2, total);
            Assert.All(items, x => Assert.Equal("Nu", x.GioiTinh));
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByTrangThai_DangTimKiem_ReturnsTwoRecords()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest { TrangThai = "DangTimKiem" });
            Assert.Equal(2, total);
            Assert.All(items, x => Assert.Equal("DangTimKiem", x.TrangThai));
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByTrangThai_DaDong_ReturnsOneRecord()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest { TrangThai = "DaDong" });
            Assert.Equal(1, total);
            Assert.Equal("Phạm Thị D", items[0].HoTen);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByTuTuoi_20_DenTuoi_35_ReturnsAgeRange()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            // Người 25 tuổi và 30 tuổi nằm trong khoảng 20-35
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest { TuTuoi = 20, DenTuoi = 35 });
            Assert.Equal(2, total);
            Assert.Contains(items, x => x.HoTen == "Nguyễn Văn A"); // 30 tuổi
            Assert.Contains(items, x => x.HoTen == "Phạm Thị D");  // 25 tuổi
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByTuTuoi_50_DenTuoi_70_ReturnsElderlyOnly()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            // Chỉ người 60 tuổi Lê Văn C
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest { TuTuoi = 50, DenTuoi = 70 });
            Assert.Equal(1, total);
            Assert.Equal("Lê Văn C", items[0].HoTen);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByThoiGianMatTich_TuNgay_DenNgay_ReturnsInRange()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            // Từ 2026-01-01 đến 2026-04-30 => A (Jan 15), B (Mar 20)
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest
            {
                TuNgay = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                DenNgay = new DateTime(2026, 4, 30, 23, 59, 59, DateTimeKind.Utc)
            });
            Assert.Equal(2, total);
            Assert.Contains(items, x => x.HoTen == "Nguyễn Văn A");
            Assert.Contains(items, x => x.HoTen == "Trần Thị B");
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByNoiMatTich_HaNoi_ReturnsTwoRecords()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest { NoiMatTich = "Hà Nội" });
            Assert.Equal(2, total);
            Assert.Contains(items, x => x.HoTen == "Nguyễn Văn A");
            Assert.Contains(items, x => x.HoTen == "Phạm Thị D");
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByKeyword_HoTen_ReturnsMatchingRecord()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest { Keyword = "Trần" });
            Assert.Equal(1, total);
            Assert.Equal("Trần Thị B", items[0].HoTen);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ByKeyword_DacDiem_ReturnsMatchingRecord()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            // "ba lô xanh" => Hoàng Văn E
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest { Keyword = "ba lô xanh" });
            Assert.Equal(1, total);
            Assert.Equal("Hoàng Văn E", items[0].HoTen);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_CombineGenderAndStatus_ReturnsNarrowResult()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            // Nam + DangTimKiem => A, E
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest
            {
                GioiTinh = "Nam",
                TrangThai = "DangTimKiem"
            });
            Assert.Equal(2, total);
            Assert.Contains(items, x => x.HoTen == "Nguyễn Văn A");
            Assert.Contains(items, x => x.HoTen == "Hoàng Văn E");
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_CombineAllCriteria_ReturnsOneRecord()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            // Nam + DangTimKiem + Hà Nội + 20-40 tuổi => chỉ Nguyễn Văn A (30 tuổi, Hà Nội)
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest
            {
                GioiTinh = "Nam",
                TrangThai = "DangTimKiem",
                NoiMatTich = "Hà Nội",
                TuTuoi = 20,
                DenTuoi = 40
            });
            Assert.Equal(1, total);
            Assert.Equal("Nguyễn Văn A", items[0].HoTen);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ScopeOwnForNguoiDan_ReturnsOnlyOwnRecords()
    {
        var prev = AccessControl.PrincipalProvider;
        // Người dân userId=10, scope=OWN => chỉ thấy MaNguoiTao==10 (A, C, E)
        SetUser("10", "NGUOI_DAN", "MISSING_PERSON:VIEW:OWN");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest());
            Assert.Equal(3, total);
            Assert.All(items, x => Assert.Equal(10, x.MaNguoiTao));
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_ScopeOwnPlusGender_ReturnsIntersection()
    {
        var prev = AccessControl.PrincipalProvider;
        // userId=10, OWN: A(Nam,30), C(Nam,DaTimThay,60), E(Nam,15tuổi)
        // Lọc thêm DangTimKiem => A(30), E(15)
        SetUser("10", "NGUOI_DAN", "MISSING_PERSON:VIEW:OWN");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest
            {
                TrangThai = "DangTimKiem"
            });
            Assert.Equal(2, total);
            Assert.Contains(items, x => x.HoTen == "Nguyễn Văn A");
            Assert.Contains(items, x => x.HoTen == "Hoàng Văn E");
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_GioiTinhTatCa_IsEquivalentToNoFilter()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items1, total1) = await svc.FilterAsync(new MissingPersonFilterRequest());
            var (items2, total2) = await svc.FilterAsync(new MissingPersonFilterRequest { GioiTinh = "TatCa" });
            Assert.Equal(total1, total2);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task Filter_NoMatchingCriteria_ReturnsEmpty()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MISSING_PERSON:VIEW:ALL");
        try
        {
            var repo = SeedRepo();
            var svc = new MissingPersonService(repo);
            var (items, total) = await svc.FilterAsync(new MissingPersonFilterRequest
            {
                GioiTinh = "Khac", // Không có hồ sơ giới tính Khác trong seed
            });
            Assert.Equal(0, total);
            Assert.Empty(items);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }
}
