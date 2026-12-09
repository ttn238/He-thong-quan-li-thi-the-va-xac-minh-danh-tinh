using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.Tests;

/// <summary>
/// Bộ kiểm thử cho Task 9.1 — Xây dựng thuật toán matching (QLTT-85):
/// - Entity Identification ánh xạ bảng DoiSanh &amp; máy trạng thái DOI_SANH
/// - IdentificationService gọi sp_ChayDoiSanh &amp; fn_DiemCoBan / fn_DiemDiaDiem / fn_DiemThoiGian
/// - Kiểm tra phân quyền RBAC, trạng thái hồ sơ thi thể, tham số ngưỡng điểm &amp; sắp xếp kết quả
/// </summary>
[Collection("Body access")]
public sealed class IdentificationMatchingTests : IDisposable
{
    private readonly Func<ClaimsPrincipal?> _previousProvider;

    public IdentificationMatchingTests()
    {
        _previousProvider = AccessControl.PrincipalProvider;
    }

    public void Dispose()
    {
        AccessControl.PrincipalProvider = _previousProvider;
    }

    private static void SetRole(string roleCode, long userId = 10)
    {
        AccessControl.PrincipalProvider = () =>
        {
            var claims = new List<Claim>
            {
                new(JwtTokenService.ClaimSub, userId.ToString()),
                new(JwtTokenService.ClaimRole, roleCode)
            };
            foreach (var perm in AuthorizationPolicies.BuildPermissionClaims(roleCode))
                claims.Add(new Claim(JwtTokenService.ClaimPerm, perm));

            return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        };
    }

    private sealed class FakeIdentificationRepository : IIdentificationRepository
    {
        public Dictionary<long, string> BodyStatuses { get; } = new();
        public HashSet<long> MissingPersonIds { get; } = [];
        public List<MatchProcedureRow> ProcedureRows { get; set; } = [];
        public List<CandidateDetailDto> CandidateDetails { get; set; } = [];
        public ComponentMatchScores ComponentScores { get; set; } = new();
        public List<(long BodyId, long UserId, decimal MinScore)> RunCalls { get; } = [];
        public List<(long BodyId, long MissingId)> ComponentCalls { get; } = [];
        public List<(long BodyId, decimal? MinScore)> CandidateQueryCalls { get; } = [];

        public Task<string?> GetBodyStatusAsync(long maHoSoThiThe) =>
            Task.FromResult(BodyStatuses.TryGetValue(maHoSoThiThe, out var status) ? status : null);

        public Task<bool> MissingPersonExistsAsync(long maHoSoMatTich) =>
            Task.FromResult(MissingPersonIds.Contains(maHoSoMatTich));

        public Task<List<MatchProcedureRow>> RunMatchingProcedureAsync(
            long maHoSoThiThe,
            long maTaiKhoan,
            decimal diemToiThieu = 0)
        {
            RunCalls.Add((maHoSoThiThe, maTaiKhoan, diemToiThieu));
            return Task.FromResult(ProcedureRows.ToList());
        }

        public Task<ComponentMatchScores> GetComponentScoresAsync(long maHoSoThiThe, long maHoSoMatTich)
        {
            ComponentCalls.Add((maHoSoThiThe, maHoSoMatTich));
            return Task.FromResult(ComponentScores);
        }

        public Task<List<CandidateDetailDto>> GetCandidatesByBodyIdAsync(
            long maHoSoThiThe,
            decimal? diemToiThieu = null)
        {
            CandidateQueryCalls.Add((maHoSoThiThe, diemToiThieu));
            return Task.FromResult(CandidateDetails.Where(x => x.MaHoSoThiThe == maHoSoThiThe).ToList());
        }
    }

    [Fact]
    public void IdentificationEntity_StateMachineAndModelMapping_AreConfiguredCorrectly()
    {
        Assert.True(Identification.IsValidStatus(Identification.StatusChoXuLy));
        Assert.True(Identification.IsValidStatus(Identification.StatusChuyenXacMinh));
        Assert.True(Identification.IsValidStatus(Identification.StatusLoaiBo));
        Assert.False(Identification.IsValidStatus("KhongHopLe"));

        Assert.True(Identification.CanTransition(Identification.StatusChoXuLy, Identification.StatusChuyenXacMinh));
        Assert.True(Identification.CanTransition(Identification.StatusChoXuLy, Identification.StatusLoaiBo));
        Assert.True(Identification.CanTransition(Identification.StatusChuyenXacMinh, Identification.StatusLoaiBo));
        Assert.False(Identification.CanTransition(Identification.StatusLoaiBo, Identification.StatusChoXuLy));
        Assert.False(Identification.CanTransition(Identification.StatusChuyenXacMinh, Identification.StatusChoXuLy));

        Assert.Equal("Ưu tiên xác minh", Identification.GetLevelLabel(Identification.LevelUuTien));
        Assert.Equal("Chờ xử lý", Identification.GetStatusLabel(Identification.StatusChoXuLy));

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=.;Database=QL_XACMINHTHITHE;Trusted_Connection=True;")
            .Options;
        using var db = new ApplicationDbContext(options);
        var entityType = db.Model.FindEntityType(typeof(Identification));

        Assert.NotNull(entityType);
        Assert.Equal("DoiSanh", entityType!.GetTableName());
        Assert.Contains(entityType.GetDeclaredTriggers(), t => t.ModelName == "trg_DoiSanh_KiemTra");
        Assert.Contains(entityType.GetDeclaredTriggers(), t => t.ModelName == "trg_Audit_DoiSanh");
    }

    [Fact]
    public async Task RunMatchingAsync_OfficerValidBody_CallsProcedureAndSortsDescending()
    {
        SetRole(AuthorizationPolicies.RoleOfficer, userId: 25);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [7] = Body.StatusDangLuuGiu },
            ProcedureRows =
            [
                new MatchProcedureRow
                {
                    MaDoiSanh = 11,
                    MaHoSoMatTich = 2,
                    HoTen = "Trần Văn B",
                    DiemDoiSanh = 68.5m,
                    MucDoPhuHop = Identification.LevelCoKhaNang,
                    TrangThai = Identification.StatusChoXuLy,
                    TieuChi = "CoBan=70.00; DiaDiem=70.00; ThoiGian=60.00"
                },
                new MatchProcedureRow
                {
                    MaDoiSanh = 12,
                    MaHoSoMatTich = 3,
                    HoTen = "Nguyễn Văn A",
                    DiemDoiSanh = 92.0m,
                    MucDoPhuHop = Identification.LevelUuTien,
                    TrangThai = Identification.StatusChoXuLy,
                    TieuChi = "CoBan=100.00; DiaDiem=100.00; ThoiGian=70.00"
                }
            ]
        };
        var service = new IdentificationService(repo);

        var result = await service.RunMatchingAsync(new IdentificationMatchRequest
        {
            MaHoSoThiThe = 7,
            DiemToiThieu = 50
        });

        Assert.Single(repo.RunCalls);
        Assert.Equal((7L, 25L, 50m), repo.RunCalls[0]);
        Assert.Equal(7L, result.MaHoSoThiThe);
        Assert.Equal(2, result.TongUngVien);
        Assert.Equal(50m, result.DiemToiThieu);
        Assert.Equal(2, result.UngVien.Count);
        Assert.Equal(12L, result.UngVien[0].MaDoiSanh);
        Assert.Equal(92.0m, result.UngVien[0].DiemDoiSanh);
        Assert.Equal("Ưu tiên xác minh", result.UngVien[0].NhanMucDoPhuHop);
        Assert.Equal(11L, result.UngVien[1].MaDoiSanh);
    }

    [Theory]
    [InlineData(AuthorizationPolicies.RoleCitizen)]
    [InlineData(AuthorizationPolicies.RoleMorgue)]
    [InlineData(AuthorizationPolicies.RoleAdmin)]
    public async Task RunMatchingAsync_RolesWithoutMatchingCreate_ThrowsForbidden(string role)
    {
        SetRole(role);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [1] = Body.StatusMoiTiepNhan }
        };
        var service = new IdentificationService(repo);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.RunMatchingAsync(new IdentificationMatchRequest { MaHoSoThiThe = 1, DiemToiThieu = 50 }));

        Assert.Empty(repo.RunCalls);
    }

    [Theory]
    [InlineData(0, 50)]
    [InlineData(-1, 50)]
    [InlineData(1, -0.01)]
    [InlineData(1, 100.01)]
    public async Task RunMatchingAsync_InvalidInput_ThrowsArgumentException(long bodyId, double minScore)
    {
        SetRole(AuthorizationPolicies.RoleOfficer);
        var service = new IdentificationService(new FakeIdentificationRepository());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RunMatchingAsync(new IdentificationMatchRequest
            {
                MaHoSoThiThe = bodyId,
                DiemToiThieu = (decimal)minScore
            }));
    }

    [Fact]
    public async Task RunMatchingAsync_BodyNotFound_ThrowsKeyNotFoundException()
    {
        SetRole(AuthorizationPolicies.RoleOfficer);
        var service = new IdentificationService(new FakeIdentificationRepository());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.RunMatchingAsync(new IdentificationMatchRequest { MaHoSoThiThe = 999, DiemToiThieu = 50 }));
    }

    [Theory]
    [InlineData(Body.StatusDaXacDinh)]
    [InlineData(Body.StatusDaBanGiao)]
    [InlineData(Body.StatusDongHoSo)]
    public async Task RunMatchingAsync_ClosedOrIdentifiedBody_ThrowsInvalidOperationException(string status)
    {
        SetRole(AuthorizationPolicies.RoleApprover);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [5] = status }
        };
        var service = new IdentificationService(repo);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RunMatchingAsync(new IdentificationMatchRequest { MaHoSoThiThe = 5, DiemToiThieu = 50 }));

        Assert.Empty(repo.RunCalls);
    }

    [Fact]
    public async Task EvaluateComponentScoresAsync_ValidPair_ReturnsSqlFunctionScores()
    {
        SetRole(AuthorizationPolicies.RoleOfficer);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [4] = Body.StatusDangXacMinh },
            MissingPersonIds = { 9L },
            ComponentScores = new ComponentMatchScores
            {
                DiemCoBan = 88.00m,
                DiemDiaDiem = 70.00m,
                DiemThoiGian = 100.00m
            }
        };
        var service = new IdentificationService(repo);

        var scores = await service.EvaluateComponentScoresAsync(4, 9);

        Assert.Single(repo.ComponentCalls);
        Assert.Equal((4L, 9L), repo.ComponentCalls[0]);
        Assert.Equal(88.00m, scores.DiemCoBan);
        Assert.Equal(70.00m, scores.DiemDiaDiem);
        Assert.Equal(100.00m, scores.DiemThoiGian);
    }

    [Fact]
    public async Task EvaluateComponentScoresAsync_MissingRecord_ThrowsKeyNotFoundException()
    {
        SetRole(AuthorizationPolicies.RoleOfficer);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [4] = Body.StatusDangLuuGiu }
        };
        var service = new IdentificationService(repo);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.EvaluateComponentScoresAsync(4, 999));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.EvaluateComponentScoresAsync(999, 1));
    }

    [Theory]
    [InlineData(AuthorizationPolicies.RoleCitizen)]
    [InlineData(AuthorizationPolicies.RoleMorgue)]
    [InlineData(AuthorizationPolicies.RoleAdmin)]
    public async Task EvaluateComponentScoresAsync_RolesWithoutPermissions_ThrowsForbidden(string role)
    {
        SetRole(role);
        var service = new IdentificationService(new FakeIdentificationRepository());

        await Assert.ThrowsAsync<ForbiddenException>(() => service.EvaluateComponentScoresAsync(1, 1));
    }

    [Fact]
    public async Task IdentificationController_RunMatchAndComponentScores_ReturnExpectedHttpResults()
    {
        SetRole(AuthorizationPolicies.RoleOfficer, userId: 33);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [10] = Body.StatusDangLuuGiu },
            MissingPersonIds = { 20L },
            ProcedureRows =
            [
                new MatchProcedureRow
                {
                    MaDoiSanh = 100,
                    MaHoSoMatTich = 20,
                    HoTen = "Lê Minh C",
                    DiemDoiSanh = 81.5m,
                    MucDoPhuHop = Identification.LevelCanXacMinh,
                    TrangThai = Identification.StatusChoXuLy,
                    TieuChi = "CoBan=84.00; DiaDiem=70.00; ThoiGian=100.00"
                }
            ],
            ComponentScores = new ComponentMatchScores
            {
                DiemCoBan = 84.00m,
                DiemDiaDiem = 70.00m,
                DiemThoiGian = 100.00m
            }
        };
        var controller = new IdentificationController(new IdentificationService(repo));

        var matchAction = await controller.RunMatch(new IdentificationMatchRequest
        {
            MaHoSoThiThe = 10,
            DiemToiThieu = 60
        });
        var okMatch = Assert.IsType<OkObjectResult>(matchAction.Result);
        var matchPayload = Assert.IsType<IdentificationMatchResultDto>(okMatch.Value);
        Assert.Equal(1, matchPayload.TongUngVien);
        Assert.Equal(100L, matchPayload.UngVien[0].MaDoiSanh);

        var scoreAction = await controller.GetComponentScores(10, 20);
        var okScores = Assert.IsType<OkObjectResult>(scoreAction.Result);
        var scorePayload = Assert.IsType<ComponentMatchScores>(okScores.Value);
        Assert.Equal(84.00m, scorePayload.DiemCoBan);

        var notFoundAction = await controller.RunMatch(new IdentificationMatchRequest
        {
            MaHoSoThiThe = 404,
            DiemToiThieu = 50
        });
        Assert.IsType<NotFoundObjectResult>(notFoundAction.Result);
    }

    [Fact]
    public async Task GenerateCandidatesAsync_ValidBody_ExcludesRejectedAndLowScores_AndSortsDescending()
    {
        SetRole(AuthorizationPolicies.RoleOfficer, userId: 18);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [2] = Body.StatusMoiTiepNhan },
            ProcedureRows =
            [
                new MatchProcedureRow { MaDoiSanh = 1, MaHoSoMatTich = 10, HoTen = "Ứng viên A", DiemDoiSanh = 62.5m, TrangThai = Identification.StatusChoXuLy },
                new MatchProcedureRow { MaDoiSanh = 2, MaHoSoMatTich = 11, HoTen = "Ứng viên B", DiemDoiSanh = 88.0m, TrangThai = Identification.StatusChuyenXacMinh },
                new MatchProcedureRow { MaDoiSanh = 3, MaHoSoMatTich = 12, HoTen = "Đã loại", DiemDoiSanh = 95.0m, TrangThai = Identification.StatusLoaiBo },
                new MatchProcedureRow { MaDoiSanh = 4, MaHoSoMatTich = 13, HoTen = "Dưới ngưỡng", DiemDoiSanh = 40.0m, TrangThai = Identification.StatusChoXuLy }
            ],
            CandidateDetails =
            [
                new CandidateDetailDto
                {
                    MaDoiSanh = 1, MaHoSoThiThe = 2, MaHoSoMatTich = 10, HoTenNguoiMatTich = "Ứng viên A",
                    DiemDoiSanh = 62.5m, MucDoPhuHop = Identification.LevelCoKhaNang, TrangThai = Identification.StatusChoXuLy,
                    ThoiGianYeuCau = new DateTime(2026, 12, 9, 10, 0, 0), NguoiYeuCau = "Nguyễn Văn An"
                },
                new CandidateDetailDto
                {
                    MaDoiSanh = 2, MaHoSoThiThe = 2, MaHoSoMatTich = 11, HoTenNguoiMatTich = "Ứng viên B",
                    DiemDoiSanh = 88.0m, MucDoPhuHop = Identification.LevelCanXacMinh, TrangThai = Identification.StatusChuyenXacMinh,
                    ThoiGianYeuCau = new DateTime(2026, 12, 9, 10, 5, 0), NguoiYeuCau = "Nguyễn Văn An"
                },
                new CandidateDetailDto
                {
                    MaDoiSanh = 3, MaHoSoThiThe = 2, MaHoSoMatTich = 12, HoTenNguoiMatTich = "Đã loại",
                    DiemDoiSanh = 95.0m, MucDoPhuHop = Identification.LevelUuTien, TrangThai = Identification.StatusLoaiBo,
                    ThoiGianYeuCau = new DateTime(2026, 12, 9, 9, 0, 0), NguoiYeuCau = "Nguyễn Văn An"
                },
                new CandidateDetailDto
                {
                    MaDoiSanh = 4, MaHoSoThiThe = 2, MaHoSoMatTich = 13, HoTenNguoiMatTich = "Dưới ngưỡng",
                    DiemDoiSanh = 40.0m, MucDoPhuHop = Identification.LevelThap, TrangThai = Identification.StatusChoXuLy,
                    ThoiGianYeuCau = new DateTime(2026, 12, 9, 9, 30, 0), NguoiYeuCau = "Nguyễn Văn An"
                }
            ]
        };
        var service = new IdentificationService(repo);

        var candidates = await service.GenerateCandidatesAsync(2, 50m);

        Assert.Single(repo.RunCalls);
        Assert.Equal((2L, 18L, 50m), repo.RunCalls[0]);
        Assert.Single(repo.CandidateQueryCalls);
        Assert.Equal((2L, 50m), repo.CandidateQueryCalls[0]);
        Assert.Equal(2, candidates.Count);
        Assert.Equal(2L, candidates[0].MaDoiSanh);
        Assert.Equal("Ứng viên B", candidates[0].HoTenNguoiMatTich);
        Assert.Equal("Cần xác minh", candidates[0].NhanMucDoPhuHop);
        Assert.Equal("Đã chuyển xác minh", candidates[0].NhanTrangThai);
        Assert.Equal(1L, candidates[1].MaDoiSanh);
    }

    [Fact]
    public async Task GenerateCandidatesAsync_NoCandidatesMatch_ReturnsEmptyWithoutExtraViewQuery()
    {
        SetRole(AuthorizationPolicies.RoleApprover, userId: 3);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [2] = Body.StatusDangLuuGiu },
            ProcedureRows = []
        };
        var service = new IdentificationService(repo);

        var candidates = await service.GenerateCandidatesAsync(2, 90.01m);

        Assert.Empty(candidates);
        Assert.Single(repo.RunCalls);
        Assert.Empty(repo.CandidateQueryCalls);
    }

    [Fact]
    public async Task GetCandidatesByBodyIdAsync_FiltersLoaiBoAndThreshold_AndSortsDescending()
    {
        SetRole(AuthorizationPolicies.RoleOfficer);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [3] = Body.StatusDangXacMinh },
            CandidateDetails =
            [
                new CandidateDetailDto { MaDoiSanh = 10, MaHoSoThiThe = 3, MaHoSoMatTich = 1, HoTenNguoiMatTich = "Thấp", DiemDoiSanh = 49.9m, TrangThai = Identification.StatusChoXuLy },
                new CandidateDetailDto { MaDoiSanh = 11, MaHoSoThiThe = 3, MaHoSoMatTich = 2, HoTenNguoiMatTich = "Đạt 1", DiemDoiSanh = 55.0m, TrangThai = Identification.StatusChoXuLy },
                new CandidateDetailDto { MaDoiSanh = 12, MaHoSoThiThe = 3, MaHoSoMatTich = 3, HoTenNguoiMatTich = "Loại", DiemDoiSanh = 99.0m, TrangThai = Identification.StatusLoaiBo },
                new CandidateDetailDto { MaDoiSanh = 13, MaHoSoThiThe = 3, MaHoSoMatTich = 4, HoTenNguoiMatTich = "Đạt 2", DiemDoiSanh = 82.0m, TrangThai = Identification.StatusChoXuLy }
            ]
        };
        var service = new IdentificationService(repo);

        var result = await service.GetCandidatesByBodyIdAsync(3, 50m);

        Assert.Equal(2, result.Count);
        Assert.Equal(13L, result[0].MaDoiSanh);
        Assert.Equal(11L, result[1].MaDoiSanh);
    }

    [Theory]
    [InlineData(AuthorizationPolicies.RoleCitizen)]
    [InlineData(AuthorizationPolicies.RoleMorgue)]
    [InlineData(AuthorizationPolicies.RoleAdmin)]
    public async Task CandidateOperations_RolesWithoutPermissions_ThrowForbidden(string role)
    {
        SetRole(role);
        var service = new IdentificationService(new FakeIdentificationRepository());

        await Assert.ThrowsAsync<ForbiddenException>(() => service.GenerateCandidatesAsync(1, 50));
        await Assert.ThrowsAsync<ForbiddenException>(() => service.GetCandidatesByBodyIdAsync(1, 50));
    }

    [Fact]
    public async Task IdentificationController_CandidateEndpoints_ReturnExpectedHttpResults()
    {
        SetRole(AuthorizationPolicies.RoleOfficer, userId: 2);
        var repo = new FakeIdentificationRepository
        {
            BodyStatuses = { [2] = Body.StatusMoiTiepNhan },
            ProcedureRows =
            [
                new MatchProcedureRow { MaDoiSanh = 5, MaHoSoMatTich = 2, HoTen = "Trần Văn Cường", DiemDoiSanh = 70.00m, TrangThai = Identification.StatusChoXuLy }
            ],
            CandidateDetails =
            [
                new CandidateDetailDto
                {
                    MaDoiSanh = 5,
                    MaHoSoThiThe = 2,
                    MaHoSoMatTich = 2,
                    HoTenNguoiMatTich = "Trần Văn Cường",
                    DiemDoiSanh = 70.00m,
                    MucDoPhuHop = Identification.LevelCoKhaNang,
                    TrangThai = Identification.StatusChoXuLy,
                    TieuChi = "CoBan=100.00; DiaDiem=0.00; ThoiGian=100.00",
                    ThoiGianYeuCau = new DateTime(2026, 12, 9, 17, 0, 0),
                    NguoiYeuCau = "Nguyễn Văn An"
                }
            ]
        };
        var controller = new IdentificationController(new IdentificationService(repo));

        var postResult = await controller.GenerateCandidates(2, 50.01m);
        var postOk = Assert.IsType<OkObjectResult>(postResult.Result);
        var generated = Assert.IsType<List<CandidateDetailDto>>(postOk.Value);
        Assert.Single(generated);
        Assert.Equal("Trần Văn Cường", generated[0].HoTenNguoiMatTich);

        var getResult = await controller.GetCandidatesByBodyId(2, 50.01m);
        var getOk = Assert.IsType<OkObjectResult>(getResult.Result);
        var fetched = Assert.IsType<List<CandidateDetailDto>>(getOk.Value);
        Assert.Single(fetched);
        Assert.Equal(70.00m, fetched[0].DiemDoiSanh);

        var missingBodyResult = await controller.GetCandidatesByBodyId(999);
        Assert.IsType<NotFoundObjectResult>(missingBodyResult.Result);
    }
}
