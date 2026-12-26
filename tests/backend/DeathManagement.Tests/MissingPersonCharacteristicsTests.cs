using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Forms;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[Collection("MissingPerson access")]
public class MissingPersonCharacteristicsTests
{
    private sealed class FakeCharacteristicsRepo : IMissingPersonRepository
    {
        public List<MissingPerson> Records { get; } = new();
        public List<string> Logs { get; } = new();

        public Task<MissingPerson?> GetByIdAsync(long id, bool includeRelatives = true) =>
            Task.FromResult(Records.FirstOrDefault(x => x.MaHoSoMatTich == id));

        public Task<(List<MissingPerson> Items, int Total)> GetPagedListAsync(string? keyword = null, string? status = null, int page = 1, int pageSize = 20) =>
            throw new NotSupportedException();

        public Task<(List<MissingPerson> Items, int Total)> FilterAsync(MissingPersonFilterRequest filter, long? currentUserId = null, bool isOwnScope = false) =>
            throw new NotSupportedException();

        public Task<MissingPerson> CreateAsync(MissingPerson entity, List<UpdateRelativeDto>? relatives, long? userId)
        {
            entity.MaHoSoMatTich = Records.Count + 1;
            entity.MaNguoiTao = userId;
            Records.Add(entity);
            Logs.Add($"CREATE#{entity.MaHoSoMatTich}");
            return Task.FromResult(entity);
        }

        public Task UpdateAsync(MissingPerson entity, List<UpdateRelativeDto> relatives, long? userId)
        {
            var existing = Records.FirstOrDefault(x => x.MaHoSoMatTich == entity.MaHoSoMatTich)
                ?? throw new KeyNotFoundException("Not found");
            existing.HoTen = entity.HoTen;
            existing.ChieuCao = entity.ChieuCao;
            existing.DacDiemNhanDang = entity.DacDiemNhanDang;
            Logs.Add($"UPDATE#{entity.MaHoSoMatTich}");
            return Task.CompletedTask;
        }

        public Task UpdateCharacteristicsAsync(long id, decimal? chieuCao, string? dacDiemNhanDang, long? userId)
        {
            var existing = Records.FirstOrDefault(x => x.MaHoSoMatTich == id)
                ?? throw new KeyNotFoundException("Not found");
            existing.ChieuCao = chieuCao;
            existing.DacDiemNhanDang = dacDiemNhanDang;
            Logs.Add($"UPDATE_CHARS#{id}");
            return Task.CompletedTask;
        }

        public Task ChangeStatusAsync(long id, string newStatus, string? reason, long? userId) => throw new NotSupportedException();
        public Task<bool> IsValidStatusTransitionAsync(string currentStatus, string newStatus) => throw new NotSupportedException();
        public Task<MissingPersonDetailDto?> GetDetailByIdAsync(long maHoSoMatTich, long maTaiKhoan, bool coQuyenXemHinhAnh, bool coQuyenXemDoiSanh) => throw new NotSupportedException();
    }

    private static IDisposable WithRole(string? userId, string? roleCode)
    {
        var previous = AccessControl.PrincipalProvider;
        if (string.IsNullOrEmpty(roleCode))
        {
            AccessControl.PrincipalProvider = () => null;
        }
        else
        {
            var claims = new List<Claim>
            {
                new(JwtTokenService.ClaimSub, userId ?? "1"),
                new(JwtTokenService.ClaimRole, roleCode)
            };
            claims.AddRange(AuthorizationPolicies.BuildPermissionClaims(roleCode)
                .Select(p => new Claim(JwtTokenService.ClaimPerm, p)));
            AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        }

        return new RestorePrincipal(previous);
    }

    private sealed class RestorePrincipal(Func<ClaimsPrincipal?> previous) : IDisposable
    {
        public void Dispose() => AccessControl.PrincipalProvider = previous;
    }

    [Fact]
    public void Helper_ResolveAndParse_RoundtripsNormalizedCharacteristics()
    {
        var input = new MissingPersonCharacteristicsDto
        {
            ChieuCao = 171.5m,
            MauDa = " Trung bình / Vàng ",
            MauToc = "Đen",
            DauVetDacBiet = ["vết sẹo", "Nốt ruồi", "Vết sẹo", "  "],
            MoTaDauVet = "Sẹo 3cm ở cẳng tay phải",
            TrangPhucVatDung = "Áo sơ mi trắng, quần xanh",
            GhiChuThem = "Đeo kính cận"
        };

        var (height, formatted) = MissingPersonCharacteristicsHelper.Resolve(null, null, input);
        Assert.Equal(171.5m, height);
        Assert.NotNull(formatted);
        Assert.Contains("Chiều cao: 171.5 cm", formatted);
        Assert.Contains("Dấu vết đặc biệt: Vết sẹo, Nốt ruồi", formatted);

        var parsed = MissingPersonCharacteristicsHelper.Parse(height, formatted);
        Assert.Equal(171.5m, parsed.ChieuCao);
        Assert.Equal("Trung bình / Vàng", parsed.MauDa);
        Assert.Equal("Đen", parsed.MauToc);
        Assert.Equal(new[] { "Vết sẹo", "Nốt ruồi" }, parsed.DauVetDacBiet);
        Assert.Equal("Sẹo 3cm ở cẳng tay phải", parsed.MoTaDauVet);
        Assert.Equal("Áo sơ mi trắng, quần xanh", parsed.TrangPhucVatDung);
        Assert.Equal("Đeo kính cận", parsed.GhiChuThem);
    }

    [Fact]
    public void Helper_ParseLegacyFreeText_PreservesAsGhiChuThem()
    {
        var parsed = MissingPersonCharacteristicsHelper.Parse(165m, "Cao 1m65, mặc áo khoác đen");
        Assert.Equal(165m, parsed.ChieuCao);
        Assert.Equal("Cao 1m65, mặc áo khoác đen", parsed.GhiChuThem);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(300.5)]
    public void Helper_Resolve_RejectsOutOfRangeHeight(decimal invalidHeight)
    {
        Assert.Throws<ArgumentException>(() =>
            MissingPersonCharacteristicsHelper.Resolve(invalidHeight, null, null));
    }

    [Fact]
    public async Task CreateAsync_WithStructuredCharacteristics_SavesHeightAndNormalizedText()
    {
        using var _ = WithRole("10", AuthorizationPolicies.RoleOfficer);
        var repo = new FakeCharacteristicsRepo();
        var service = new MissingPersonService(repo);

        var created = await service.CreateAsync(new CreateMissingPersonRequest
        {
            HoTen = "Nguyễn Văn An",
            GioiTinh = "Nam",
            DacDiemChiTiet = new MissingPersonCharacteristicsDto
            {
                ChieuCao = 172m,
                MauDa = "Sáng",
                MauToc = "Đen",
                DauVetDacBiet = ["Vết xăm", "Răng giả"],
                TrangPhucVatDung = "Áo thun xám"
            }
        });

        Assert.Equal(172m, created.ChieuCao);
        Assert.Contains("Màu da: Sáng", created.DacDiemNhanDang);
        Assert.Equal(new[] { "Vết xăm", "Răng giả" }, created.DacDiemChiTiet.DauVetDacBiet);
        Assert.Equal("Áo thun xám", created.DacDiemChiTiet.TrangPhucVatDung);
    }

    [Fact]
    public async Task UpdateCharacteristicsAsync_EnforcesOwnershipAndClosedRule()
    {
        var repo = new FakeCharacteristicsRepo();
        repo.Records.Add(new MissingPerson
        {
            MaHoSoMatTich = 1,
            HoTen = "Hồ sơ của user 20",
            TrangThai = MissingPerson.StatusDangTimKiem,
            MaNguoiTao = 20
        });
        repo.Records.Add(new MissingPerson
        {
            MaHoSoMatTich = 2,
            HoTen = "Hồ sơ đã đóng",
            TrangThai = MissingPerson.StatusDaDong,
            MaNguoiTao = 20
        });
        var service = new MissingPersonService(repo);

        // 1. Citizen không thể sửa hồ sơ người mất tích (chỉ cán bộ chuyên trách mới được sửa)
        using (WithRole("99", AuthorizationPolicies.RoleCitizen))
        {
            await Assert.ThrowsAsync<ForbiddenException>(() =>
                service.UpdateCharacteristicsAsync(1, new UpdateMissingPersonCharacteristicsRequest { ChieuCao = 160m }));
        }

        // 2. Cán bộ Công an sửa được hồ sơ đang mở
        using (WithRole("20", AuthorizationPolicies.RoleOfficer))
        {
            var updated = await service.UpdateCharacteristicsAsync(1, new UpdateMissingPersonCharacteristicsRequest
            {
                DacDiemChiTiet = new MissingPersonCharacteristicsDto
                {
                    ChieuCao = 168m,
                    MauToc = "Nâu",
                    DauVetDacBiet = ["Vết bớt"]
                }
            });
            Assert.Equal(168m, updated.ChieuCao);
            Assert.Contains("Màu tóc: Nâu", updated.DacDiemNhanDang);
        }

        // 3. Hồ sơ DaDong bị từ chối kể cả với Công an
        using (WithRole("5", AuthorizationPolicies.RoleOfficer))
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.UpdateCharacteristicsAsync(2, new UpdateMissingPersonCharacteristicsRequest { ChieuCao = 170m }));
        }
    }

    [Fact]
    public async Task MissingPersonController_CatalogAndUpdateCharacteristics_ReturnExpectedResponses()
    {
        using var _ = WithRole("5", AuthorizationPolicies.RoleOfficer);
        var repo = new FakeCharacteristicsRepo();
        repo.Records.Add(new MissingPerson
        {
            MaHoSoMatTich = 7,
            HoTen = "Trần Thị B",
            TrangThai = MissingPerson.StatusDangTimKiem
        });

        var controller = new MissingPersonController(new MissingPersonService(repo));

        var catalogResult = controller.GetCharacteristicsCatalog();
        var catalogOk = Assert.IsType<OkObjectResult>(catalogResult.Result);
        var catalog = Assert.IsType<MissingPersonCharacteristicsCatalogDto>(catalogOk.Value);
        Assert.Contains("Vết sẹo", catalog.DauVetDacBietOptions);
        Assert.Contains("Răng giả", catalog.DauVetDacBietOptions);

        var okAction = await controller.UpdateCharacteristics(7, new UpdateMissingPersonCharacteristicsRequest
        {
            DacDiemChiTiet = new MissingPersonCharacteristicsDto
            {
                ChieuCao = 158m,
                MauDa = "Sáng",
                DauVetDacBiet = ["Nốt ruồi", "Dị tật"]
            }
        });
        var okObj = Assert.IsType<OkObjectResult>(okAction.Result);
        var dto = Assert.IsType<MissingPersonDto>(okObj.Value);
        Assert.Equal(158m, dto.ChieuCao);
        Assert.Equal(new[] { "Nốt ruồi", "Dị tật" }, dto.DacDiemChiTiet.DauVetDacBiet);

        var notFound = await controller.UpdateCharacteristics(999, new UpdateMissingPersonCharacteristicsRequest
        {
            ChieuCao = 160m
        });
        Assert.IsType<NotFoundObjectResult>(notFound.Result);
    }

    [Fact]
    public void WinFormsCharacteristicsControl_LoadsAndReadsWithoutThrowing()
    {
        using var ctrl = new MissingPersonCharacteristicsControl();
        ctrl.LoadCharacteristics(170m, null, new MissingPersonCharacteristicsDto
        {
            ChieuCao = 170m,
            MauDa = "Ngăm đen",
            MauToc = "Đen",
            DauVetDacBiet = ["Vết sẹo", "Vết xăm"],
            MoTaDauVet = "Vết xăm ở vai trái",
            TrangPhucVatDung = "Áo khoác xanh"
        });

        var readBack = ctrl.GetCharacteristics();
        Assert.Equal(170m, readBack.ChieuCao);
        Assert.Equal("Ngăm đen", readBack.MauDa);
        Assert.Equal("Đen", readBack.MauToc);
        Assert.Equal(new[] { "Vết sẹo", "Vết xăm" }, readBack.DauVetDacBiet);
    }
}
