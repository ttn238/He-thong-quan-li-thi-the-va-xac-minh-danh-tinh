using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.Tests;

[Collection("Body access")]
public class VerificationHistoryTests
{
    private sealed class FakeVerificationRepository : IVerificationRepository
    {
        public Task<VerificationHistoryDto> GetVerificationHistoryAsync(long? maHoSoThiThe = null, long? maHoSoMatTich = null)
        {
            var items = new List<VerificationHistoryItemDto>
            {
                new()
                {
                    MaXacMinh = 10,
                    PhuongPhap = "Đối chiếu khuôn mặt + đặc điểm nhận dạng",
                    ThoiGianXacMinh = new DateTime(2026, 9, 23, 10, 0, 0),
                    TrangThaiXacMinh = "DaDuyet",
                    KetQua = "Khop",
                    NhanXet = "Trùng khớp vết sẹo cẳng tay và ảnh chân dung.",
                    MucDoChacChan = 95.5m,
                    BangChung = "BienBanGiamDinh_10.pdf",
                    MaTaiKhoanThucHien = 2,
                    NguoiThucHien = "Nguyễn Văn An (canbo01)",
                    MaDoiSanh = 5,
                    MaHoSoThiThe = 1,
                    MaHoSoMatTich = 1,
                    HoTenNguoiMatTich = "Nguyễn Văn Bảo",
                    DiemDoiSanh = 89.2m,
                    MucDoPhuHop = "RatCao",
                    TrangThaiDoiSanh = "DaXacNhan",
                    ThoiGianDoiSanh = new DateTime(2026, 9, 22, 15, 30, 0),
                    NguoiYeuCauDoiSanh = "Nguyễn Văn An",
                    MaPheDuyet = 3,
                    ThoiGianPheDuyet = new DateTime(2026, 9, 24, 8, 15, 0),
                    TrangThaiPheDuyet = "DaDuyet",
                    YKienPheDuyet = "Đồng ý xác nhận danh tính và tiến hành thông báo thân nhân.",
                    MaNguoiDuyet = 4,
                    NguoiDuyet = "Trần Minh Đức (lanhdao01)"
                },
                new()
                {
                    MaXacMinh = 9,
                    PhuongPhap = "So sánh hình ảnh AI",
                    ThoiGianXacMinh = new DateTime(2026, 9, 21, 14, 0, 0),
                    TrangThaiXacMinh = "TuChoiDuyet",
                    KetQua = "Khop",
                    NhanXet = "Nghi vấn khớp sơ bộ.",
                    MucDoChacChan = 72.0m,
                    MaTaiKhoanThucHien = 2,
                    NguoiThucHien = "Nguyễn Văn An (canbo01)",
                    MaDoiSanh = 4,
                    MaHoSoThiThe = 1,
                    MaHoSoMatTich = 2,
                    HoTenNguoiMatTich = "Lê Thị Hoa",
                    DiemDoiSanh = 71.0m,
                    MucDoPhuHop = "CanXacMinh",
                    TrangThaiDoiSanh = "DangXacMinh",
                    ThoiGianDoiSanh = new DateTime(2026, 9, 21, 11, 0, 0),
                    MaPheDuyet = 2,
                    ThoiGianPheDuyet = new DateTime(2026, 9, 21, 16, 45, 0),
                    TrangThaiPheDuyet = "TuChoi",
                    YKienPheDuyet = "Chưa đủ cơ sở, đề nghị bổ sung đối chiếu đặc điểm răng.",
                    MaNguoiDuyet = 4,
                    NguoiDuyet = "Trần Minh Đức (lanhdao01)"
                }
            };

            if (maHoSoThiThe.HasValue)
                items = items.Where(x => x.MaHoSoThiThe == maHoSoThiThe.Value).ToList();
            if (maHoSoMatTich.HasValue)
                items = items.Where(x => x.MaHoSoMatTich == maHoSoMatTich.Value).ToList();

            var logs = new List<VerificationAuditEntryDto>
            {
                new()
                {
                    MaNhatKy = 101,
                    ThoiGian = new DateTime(2026, 9, 24, 8, 15, 0),
                    HanhDong = "UPDATE",
                    DoiTuongTacDong = "PheDuyet#3 (ChoDuyet -> DaDuyet)",
                    MaTaiKhoan = 4,
                    NguoiThaoTac = "Trần Minh Đức (lanhdao01)"
                },
                new()
                {
                    MaNhatKy = 100,
                    ThoiGian = new DateTime(2026, 9, 23, 10, 0, 0),
                    HanhDong = "INSERT",
                    DoiTuongTacDong = "XacMinh#10",
                    MaTaiKhoan = 2,
                    NguoiThaoTac = "Nguyễn Văn An (canbo01)"
                }
            };

            return Task.FromResult(new VerificationHistoryDto
            {
                MaHoSoThiThe = maHoSoThiThe,
                MaHoSoMatTich = maHoSoMatTich,
                PhienXacMinh = items,
                NhatKyLienQuan = logs
            });
        }

        public Task<VerificationDto?> GetByIdAsync(long maXacMinh) => throw new NotSupportedException();
        public Task<(long MaHoSoThiThe, long MaHoSoMatTich, string TrangThai)?> GetMatchPairAsync(long maDoiSanh) => throw new NotSupportedException();
        public Task<long> CreateVerificationAsync(long maDoiSanh, long maTaiKhoan, string? phuongPhap) => throw new NotSupportedException();
        public Task ConcludeVerificationAsync(long maXacMinh, long maTaiKhoan, string ketLuan, string? nhanXet, decimal? mucDoChacChan, string? bangChung) => throw new NotSupportedException();
        public Task ApproveVerificationAsync(long maXacMinh, long maNguoiDuyet, string quyetDinh, string? yKien) => throw new NotSupportedException();
    }

    private static IDisposable WithPrincipal(string? role, params string[] perms)
    {
        var previous = AccessControl.PrincipalProvider;
        if (role == null)
        {
            AccessControl.PrincipalProvider = () => null;
        }
        else
        {
            var claims = new List<Claim> { new("sub", "2"), new("role", role) };
            claims.AddRange(perms.Select(p => new Claim("perm", p)));
            AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        }
        return new RestoreScope(previous);
    }

    private sealed class RestoreScope(Func<ClaimsPrincipal?> previous) : IDisposable
    {
        public void Dispose() => AccessControl.PrincipalProvider = previous;
    }

    [Fact]
    public async Task OfficerAndApproverCanViewVerificationHistoryWithSessionsApprovalAndAuditLogs()
    {
        var repo = new FakeVerificationRepository();
        var service = new VerificationService(repo);
        var controller = new VerificationController(service);

        using (WithPrincipal("CONG_AN", "VERIFICATION:VIEW:ALL"))
        {
            var res = await controller.GetHistoryByBody(1);
            var ok = Assert.IsType<OkObjectResult>(res.Result);
            var dto = Assert.IsType<VerificationHistoryDto>(ok.Value);

            Assert.Equal(2, dto.TongSoPhien);
            Assert.Equal(1, dto.SoPhienDaDuyet);
            Assert.Equal(1, dto.SoPhienTuChoi);
            Assert.Equal(2, dto.NhatKyLienQuan.Count);
            Assert.Equal("Phê duyệt", dto.NhatKyLienQuan[0].LoaiSuKien);
            Assert.Equal("Thẩm tra / Xác minh", dto.NhatKyLienQuan[1].LoaiSuKien);
        }

        using (WithPrincipal("NGUOI_DUYET", "VERIFICATION:APPROVE:ALL"))
        {
            var res = await controller.GetHistoryByMissingPerson(1);
            var ok = Assert.IsType<OkObjectResult>(res.Result);
            var dto = Assert.IsType<VerificationHistoryDto>(ok.Value);

            Assert.Single(dto.PhienXacMinh);
            Assert.Equal("Đã phê duyệt", dto.PhienXacMinh[0].NhanTrangThaiXacMinh);
            Assert.Equal("Trần Minh Đức (lanhdao01)", dto.PhienXacMinh[0].NguoiDuyet);
            Assert.Contains("Đồng ý xác nhận", dto.PhienXacMinh[0].YKienPheDuyet);
        }
    }

    [Fact]
    public async Task UnauthorizedAndForbiddenRolesAreRejected()
    {
        var service = new VerificationService(new FakeVerificationRepository());
        var controller = new VerificationController(service);

        using (WithPrincipal(null))
        {
            await Assert.ThrowsAsync<UnauthenticatedException>(() => service.GetVerificationHistoryAsync());
            Assert.IsType<UnauthorizedObjectResult>((await controller.GetHistory()).Result);
        }

        using (WithPrincipal("NGUOI_DAN", "MISSING_PERSON:VIEW:OWN"))
        {
            await Assert.ThrowsAsync<ForbiddenException>(() => service.GetVerificationHistoryAsync(maHoSoThiThe: 1));
            var res = await controller.GetHistory(maHoSoThiThe: 1);
            var forbidden = Assert.IsType<ObjectResult>(res.Result);
            Assert.Equal(403, forbidden.StatusCode);
        }
    }

    [Fact]
    public async Task InvalidFilterIdsReturnBadRequest()
    {
        using var _ = WithPrincipal("ADMIN", "VERIFICATION:VIEW:ALL");
        var controller = new VerificationController(new VerificationService(new FakeVerificationRepository()));

        Assert.IsType<BadRequestObjectResult>((await controller.GetHistory(maHoSoThiThe: 0)).Result);
        Assert.IsType<BadRequestObjectResult>((await controller.GetHistory(maHoSoMatTich: -5)).Result);
    }

    [Fact]
    [Trait("Category", "LocalDatabase")]
    public async Task SqlServerGetVerificationHistoryReadsRealTables()
    {
        var connection = Environment.GetEnvironmentVariable("QLTT_TEST_DB");
        if (connection == null) return;

        using var _ = WithPrincipal("CONG_AN", "VERIFICATION:VIEW:ALL");
        await using var db = new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(connection).Options);

        var service = new VerificationService(new VerificationRepository(db));
        var history = await service.GetVerificationHistoryAsync();

        Assert.NotNull(history);
        Assert.NotNull(history.PhienXacMinh);
        Assert.NotNull(history.NhatKyLienQuan);
    }
}
