using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.Tests;

/// <summary>
/// Bộ kiểm thử cho Task 9.9 — Công an xác nhận kết quả (QLTT-93):
/// - Entity Verification ánh xạ XacMinh &amp; máy trạng thái XAC_MINH
/// - Bước 1: Tạo phiên xác minh (sp_TaoXacMinh - VERIFICATION:CREATE)
/// - Bước 2: Cán bộ thực hiện ra kết luận Khop / KhongKhop (sp_KetLuanXacMinh - VERIFICATION:CONFIRM)
/// - Bước 3: Cấp chỉ huy KHÁC người thực hiện duyệt / từ chối (sp_DuyetKetLuan - VERIFICATION:APPROVE)
/// </summary>
[Collection("Body access")]
public sealed class VerificationWorkflowTests : IDisposable
{
    private readonly Func<ClaimsPrincipal?> _previousProvider;

    public VerificationWorkflowTests()
    {
        _previousProvider = AccessControl.PrincipalProvider;
    }

    public void Dispose()
    {
        AccessControl.PrincipalProvider = _previousProvider;
    }

    private static void SetRole(string roleCode, long userId)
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

    private sealed class FakeVerificationWorkflowRepository : IVerificationRepository
    {
        private long _nextId = 10;
        public Dictionary<long, (long BodyId, long MissingId, string Status)> MatchPairs { get; } = new();
        public Dictionary<long, VerificationDto> Store { get; } = new();

        public Task<VerificationHistoryDto> GetVerificationHistoryAsync(long? maHoSoThiThe = null, long? maHoSoMatTich = null) =>
            Task.FromResult(new VerificationHistoryDto());

        public Task<VerificationDto?> GetByIdAsync(long maXacMinh) =>
            Task.FromResult(Store.TryGetValue(maXacMinh, out var item) ? item : null);

        public Task<(long MaHoSoThiThe, long MaHoSoMatTich, string TrangThai)?> GetMatchPairAsync(long maDoiSanh) =>
            Task.FromResult(MatchPairs.TryGetValue(maDoiSanh, out var pair) ? ((long, long, string)?)pair : null);

        public Task<long> CreateVerificationAsync(long maDoiSanh, long maTaiKhoan, string? phuongPhap)
        {
            var id = ++_nextId;
            var pair = MatchPairs[maDoiSanh];
            MatchPairs[maDoiSanh] = (pair.BodyId, pair.MissingId, Identification.StatusChuyenXacMinh);
            Store[id] = new VerificationDto
            {
                MaXacMinh          = id,
                MaDoiSanh          = maDoiSanh,
                MaHoSoThiThe       = pair.BodyId,
                MaHoSoMatTich      = pair.MissingId,
                HoTenNguoiMatTich  = "Trần Văn Cường",
                PhuongPhap         = phuongPhap,
                ThoiGian           = DateTime.Now,
                TrangThai          = Verification.StatusDangXacMinh,
                MaTaiKhoanThucHien = maTaiKhoan,
                NguoiThucHien      = $"Cán bộ #{maTaiKhoan}"
            };
            return Task.FromResult(id);
        }

        public Task ConcludeVerificationAsync(
            long maXacMinh,
            long maTaiKhoan,
            string ketLuan,
            string? nhanXet,
            decimal? mucDoChacChan,
            string? bangChung)
        {
            var existing = Store[maXacMinh];
            existing.KetQua = ketLuan;
            existing.NhanXet = nhanXet;
            existing.MucDoChacChan = mucDoChacChan;
            existing.BangChung = bangChung;
            existing.TrangThai = ketLuan == Verification.ResultKhop
                ? Verification.StatusChoDuyet
                : Verification.StatusKhongPhuHop;
            return Task.CompletedTask;
        }

        public Task ApproveVerificationAsync(long maXacMinh, long maNguoiDuyet, string quyetDinh, string? yKien)
        {
            var existing = Store[maXacMinh];
            existing.MaPheDuyet = 99;
            existing.TrangThaiPheDuyet = quyetDinh;
            existing.YKienPheDuyet = yKien;
            existing.ThoiGianPheDuyet = DateTime.Now;
            existing.MaNguoiDuyet = maNguoiDuyet;
            existing.NguoiDuyet = $"Chỉ huy #{maNguoiDuyet}";
            existing.TrangThai = quyetDinh == Verification.DecisionDuyet
                ? Verification.StatusDaDuyet
                : Verification.StatusTuChoiDuyet;
            return Task.CompletedTask;
        }
    }

    [Fact]
    public void VerificationEntity_StateMachineAndDbContextMapping_AreValid()
    {
        Assert.True(Verification.CanTransition(Verification.StatusDangXacMinh, Verification.StatusChoDuyet));
        Assert.True(Verification.CanTransition(Verification.StatusDangXacMinh, Verification.StatusKhongPhuHop));
        Assert.True(Verification.CanTransition(Verification.StatusChoDuyet, Verification.StatusDaDuyet));
        Assert.True(Verification.CanTransition(Verification.StatusChoDuyet, Verification.StatusTuChoiDuyet));
        Assert.True(Verification.CanTransition(Verification.StatusTuChoiDuyet, Verification.StatusChoDuyet));
        Assert.False(Verification.CanTransition(Verification.StatusDaDuyet, Verification.StatusTuChoiDuyet));

        Assert.True(Verification.CanConclude(Verification.StatusDangXacMinh));
        Assert.True(Verification.CanConclude(Verification.StatusTuChoiDuyet));
        Assert.False(Verification.CanConclude(Verification.StatusChoDuyet));

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=.;Database=QL_XACMINHTHITHE;Trusted_Connection=True;")
            .Options;
        using var db = new ApplicationDbContext(options);
        var entity = db.Model.FindEntityType(typeof(Verification));

        Assert.NotNull(entity);
        Assert.Equal("XacMinh", entity!.GetTableName());
        Assert.Contains(entity.GetDeclaredTriggers(), t => t.ModelName == "trg_XacMinh_Chen");
        Assert.Contains(entity.GetDeclaredTriggers(), t => t.ModelName == "trg_XacMinh_CapNhat");
        Assert.Contains(entity.GetDeclaredTriggers(), t => t.ModelName == "trg_Audit_XacMinh");
    }

    [Fact]
    public async Task FullThreeStepWorkflow_CreateConcludeAndIndependentApprove_Succeeds()
    {
        var repo = new FakeVerificationWorkflowRepository
        {
            MatchPairs = { [1] = (BodyId: 2, MissingId: 2, Status: Identification.StatusChoXuLy) }
        };
        var service = new VerificationService(repo);

        // Bước 1: Cán bộ công an (user 2) tạo phiên xác minh
        SetRole(AuthorizationPolicies.RoleOfficer, userId: 2);
        var created = await service.CreateVerificationAsync(new CreateVerificationRequest
        {
            MaDoiSanh = 1,
            PhuongPhap = "Đối chiếu ADN và vân tay"
        });
        Assert.Equal(Verification.StatusDangXacMinh, created.TrangThai);
        Assert.Equal(2L, created.MaTaiKhoanThucHien);

        // Bước 2: Chính cán bộ thực hiện (user 2) ra kết luận Khop -> ChoDuyet
        var concluded = await service.ConcludeVerificationAsync(created.MaXacMinh, new ConcludeVerificationRequest
        {
            KetLuan = Verification.ResultKhop,
            NhanXet = "Khớp ADN 99.9%",
            MucDoChacChan = 99.9m,
            BangChung = "BienBan_ADN_01.pdf"
        });
        Assert.Equal(Verification.StatusChoDuyet, concluded.TrangThai);
        Assert.Equal(Verification.ResultKhop, concluded.KetQua);
        Assert.Equal(99.9m, concluded.MucDoChacChan);

        // Bước 3: Cấp chỉ huy KHÁC người thực hiện (user 3) duyệt -> DaDuyet
        SetRole(AuthorizationPolicies.RoleApprover, userId: 3);
        var approved = await service.ApproveVerificationAsync(created.MaXacMinh, new ApproveVerificationRequest
        {
            QuyetDinh = Verification.DecisionDuyet,
            YKien = "Đồng ý kết luận danh tính."
        });
        Assert.Equal(Verification.StatusDaDuyet, approved.TrangThai);
        Assert.Equal(Verification.DecisionDuyet, approved.TrangThaiPheDuyet);
        Assert.Equal(3L, approved.MaNguoiDuyet);
    }

    [Fact]
    public async Task ConcludeVerification_KhongKhopWithoutReason_ThrowsArgumentException()
    {
        SetRole(AuthorizationPolicies.RoleOfficer, userId: 2);
        var repo = new FakeVerificationWorkflowRepository
        {
            Store =
            {
                [5] = new VerificationDto
                {
                    MaXacMinh = 5,
                    TrangThai = Verification.StatusDangXacMinh,
                    MaTaiKhoanThucHien = 2
                }
            }
        };
        var service = new VerificationService(repo);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.ConcludeVerificationAsync(5, new ConcludeVerificationRequest
            {
                KetLuan = Verification.ResultKhongKhop,
                NhanXet = "   "
            }));

        var rejected = await service.ConcludeVerificationAsync(5, new ConcludeVerificationRequest
        {
            KetLuan = Verification.ResultKhongKhop,
            NhanXet = "Không trùng khớp đặc điểm răng và chiều cao."
        });
        Assert.Equal(Verification.StatusKhongPhuHop, rejected.TrangThai);
    }

    [Fact]
    public async Task ConcludeVerification_DifferentOfficer_ThrowsForbidden()
    {
        SetRole(AuthorizationPolicies.RoleOfficer, userId: 99);
        var repo = new FakeVerificationWorkflowRepository
        {
            Store =
            {
                [6] = new VerificationDto
                {
                    MaXacMinh = 6,
                    TrangThai = Verification.StatusDangXacMinh,
                    MaTaiKhoanThucHien = 2
                }
            }
        };
        var service = new VerificationService(repo);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.ConcludeVerificationAsync(6, new ConcludeVerificationRequest
            {
                KetLuan = Verification.ResultKhop,
                NhanXet = "Cố tình kết luận hộ"
            }));
    }

    [Fact]
    public async Task ApproveVerification_SelfApprovalOrMissingRejectReason_ThrowsExpectedError()
    {
        var repo = new FakeVerificationWorkflowRepository
        {
            Store =
            {
                [7] = new VerificationDto
                {
                    MaXacMinh = 7,
                    TrangThai = Verification.StatusChoDuyet,
                    MaTaiKhoanThucHien = 3
                }
            }
        };
        var service = new VerificationService(repo);

        // Chống tự phê duyệt: user 3 vừa thực hiện vừa tự duyệt
        SetRole(AuthorizationPolicies.RoleApprover, userId: 3);
        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.ApproveVerificationAsync(7, new ApproveVerificationRequest
            {
                QuyetDinh = Verification.DecisionDuyet
            }));

        // User khác (user 4) nhưng từ chối mà không nhập ý kiến
        SetRole(AuthorizationPolicies.RoleApprover, userId: 4);
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.ApproveVerificationAsync(7, new ApproveVerificationRequest
            {
                QuyetDinh = Verification.DecisionTuChoi,
                YKien = ""
            }));

        // Từ chối hợp lệ -> TuChoiDuyet
        var denied = await service.ApproveVerificationAsync(7, new ApproveVerificationRequest
        {
            QuyetDinh = Verification.DecisionTuChoi,
            YKien = "Cần bổ sung ảnh đối chiếu cận cảnh."
        });
        Assert.Equal(Verification.StatusTuChoiDuyet, denied.TrangThai);
    }

    [Fact]
    public async Task ApproveVerification_OfficerWithoutApprovePermission_ThrowsForbidden()
    {
        SetRole(AuthorizationPolicies.RoleOfficer, userId: 5);
        var repo = new FakeVerificationWorkflowRepository
        {
            Store =
            {
                [8] = new VerificationDto
                {
                    MaXacMinh = 8,
                    TrangThai = Verification.StatusChoDuyet,
                    MaTaiKhoanThucHien = 2
                }
            }
        };
        var service = new VerificationService(repo);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.ApproveVerificationAsync(8, new ApproveVerificationRequest
            {
                QuyetDinh = Verification.DecisionDuyet
            }));
    }

    [Fact]
    public async Task VerificationController_CreateConcludeApprove_ReturnExpectedHttpResults()
    {
        var repo = new FakeVerificationWorkflowRepository
        {
            MatchPairs = { [1] = (2, 2, Identification.StatusChoXuLy) }
        };
        var controller = new VerificationController(new VerificationService(repo));

        SetRole(AuthorizationPolicies.RoleOfficer, userId: 2);
        var createRes = await controller.Create(new CreateVerificationRequest { MaDoiSanh = 1 });
        var createdAt = Assert.IsType<CreatedAtActionResult>(createRes.Result);
        var createdDto = Assert.IsType<VerificationDto>(createdAt.Value);

        var concludeRes = await controller.Conclude(createdDto.MaXacMinh, new ConcludeVerificationRequest
        {
            KetLuan = Verification.ResultKhop,
            MucDoChacChan = 95m
        });
        var concludeOk = Assert.IsType<OkObjectResult>(concludeRes.Result);
        Assert.Equal(Verification.StatusChoDuyet, Assert.IsType<VerificationDto>(concludeOk.Value).TrangThai);

        SetRole(AuthorizationPolicies.RoleApprover, userId: 3);
        var approveRes = await controller.Approve(createdDto.MaXacMinh, new ApproveVerificationRequest
        {
            QuyetDinh = Verification.DecisionDuyet,
            YKien = "Phê duyệt"
        });
        var approveOk = Assert.IsType<OkObjectResult>(approveRes.Result);
        Assert.Equal(Verification.StatusDaDuyet, Assert.IsType<VerificationDto>(approveOk.Value).TrangThai);
    }
}
