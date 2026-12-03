using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.Handover;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[Collection("Storage access")]
public class HandoverTests
{
    private sealed class FakeHandoverRepository : IHandoverRepository
    {
        private long _nextId = 1;

        public Dictionary<long, (string Status, long BodyId, long MissingId)> Verifications { get; } = new();
        public Dictionary<long, string> BodyStatuses { get; } = new();
        public Dictionary<long, long> RelativeToMissing { get; } = new();
        public HashSet<long> HandoverEligibleOfficers { get; } = new();
        public Dictionary<long, HandoverDto> Store { get; } = new();
        public List<(long HandoverId, string Step, long UserId, string? DiaDiem)> StepCalls { get; } = new();

        public Task<PagedResult<HandoverDto>> GetPagedListAsync(HandoverFilterRequest filter)
        {
            var q = Store.Values.AsQueryable();
            if (!string.IsNullOrWhiteSpace(filter.TrangThai))
                q = q.Where(x => x.TrangThai == filter.TrangThai.Trim());
            if (filter.MaXacMinh.HasValue)
                q = q.Where(x => x.MaXacMinh == filter.MaXacMinh.Value);
            if (filter.MaHoSoThiThe.HasValue)
                q = q.Where(x => x.MaHoSoThiThe == filter.MaHoSoThiThe.Value);

            var list = q.OrderByDescending(x => x.MaBanGiao).ToList();
            return Task.FromResult(new PagedResult<HandoverDto>
            {
                Items = list,
                TotalCount = list.Count,
                PageIndex = filter.PageIndex,
                PageSize = filter.PageSize
            });
        }

        public Task<HandoverDto?> GetByIdAsync(long maBanGiao) =>
            Task.FromResult(Store.TryGetValue(maBanGiao, out var dto) ? dto : null);

        public Task<List<HandoverDto>> GetByBodyIdAsync(long maHoSoThiThe) =>
            Task.FromResult(Store.Values.Where(x => x.MaHoSoThiThe == maHoSoThiThe).ToList());

        public Task<List<HandoverEligibleCaseDto>> GetEligibleCasesAsync()
        {
            var items = Verifications
                .Where(kv => kv.Value.Status == "DaDuyet"
                             && BodyStatuses.TryGetValue(kv.Value.BodyId, out var bst)
                             && bst == Body.StatusDaXacDinh)
                .Select(kv => new HandoverEligibleCaseDto
                {
                    MaXacMinh = kv.Key,
                    MaHoSoThiThe = kv.Value.BodyId,
                    MaHoSoMatTich = kv.Value.MissingId,
                    HoTenNguoiMatTich = $"Người mất tích #{kv.Value.MissingId}",
                    TrangThaiThiThe = Body.StatusDaXacDinh,
                    DanhSachNguoiThan = RelativeToMissing
                        .Where(r => r.Value == kv.Value.MissingId)
                        .Select(r => new HandoverRelativeDto
                        {
                            MaNguoiThan = r.Key,
                            HoTen = $"Thân nhân #{r.Key}",
                            MaHoSoMatTich = r.Value
                        })
                        .ToList()
                })
                .ToList();
            return Task.FromResult(items);
        }

        public Task<long> CreateAsync(CreateHandoverRequest request, long maTaiKhoan)
        {
            // Mô phỏng trigger trg_BanGiao_Chen
            if (!Verifications.TryGetValue(request.MaXacMinh, out var xm))
                throw new KeyNotFoundException($"Không tìm thấy phiên xác minh #{request.MaXacMinh}.");

            if (xm.Status != "DaDuyet")
                throw new InvalidOperationException("Chỉ lập bàn giao khi kết luận xác minh đã được duyệt.");

            if (!BodyStatuses.TryGetValue(xm.BodyId, out var bodyStatus) || bodyStatus != Body.StatusDaXacDinh)
                throw new InvalidOperationException("Hồ sơ thi thể phải ở trạng thái DaXacDinh mới được bàn giao.");

            if (!RelativeToMissing.TryGetValue(request.MaNguoiThan, out var relMissingId) || relMissingId != xm.MissingId)
                throw new InvalidOperationException("Người nhận không phải người thân của hồ sơ mất tích này.");

            if (!HandoverEligibleOfficers.Contains(request.MaNguoiGiao))
                throw new InvalidOperationException("Người giao không có quyền giao thi thể.");

            var id = _nextId++;
            Store[id] = new HandoverDto
            {
                MaBanGiao = id,
                ThoiGian = DateTime.Now,
                DiaDiem = string.IsNullOrWhiteSpace(request.DiaDiem) ? null : request.DiaDiem.Trim(),
                TrangThai = Handover.StatusChoBanGiao,
                MaXacMinh = request.MaXacMinh,
                TrangThaiXacMinh = xm.Status,
                MaHoSoThiThe = xm.BodyId,
                TrangThaiThiThe = bodyStatus,
                MaHoSoMatTich = xm.MissingId,
                MaNguoiThan = request.MaNguoiThan,
                MaNguoiGiao = request.MaNguoiGiao
            };
            return Task.FromResult(id);
        }

        public Task ExecuteStepAsync(long maBanGiao, string buoc, string? diaDiem, long maTaiKhoan)
        {
            if (!Store.TryGetValue(maBanGiao, out var dto))
                throw new KeyNotFoundException($"Không tìm thấy phiếu bàn giao #{maBanGiao}.");

            var target = Handover.GetTargetStatusForStep(buoc)
                ?? throw new InvalidOperationException("Bước bàn giao không hợp lệ.");

            if (!Handover.CanTransition(dto.TrangThai, target))
                throw new InvalidOperationException("Không cho phép chuyển trạng thái bàn giao như vậy.");

            dto.TrangThai = target;
            if (buoc == Handover.StepGiao)
            {
                dto.ThoiGian = DateTime.Now;
                if (!string.IsNullOrWhiteSpace(diaDiem))
                    dto.DiaDiem = diaDiem.Trim();
            }

            // Mô phỏng trigger trg_BanGiao_CapNhat: DaXacNhan -> HoSoThiThe = DaBanGiao
            if (buoc == Handover.StepXacNhan && dto.MaHoSoThiThe.HasValue)
            {
                BodyStatuses[dto.MaHoSoThiThe.Value] = Body.StatusDaBanGiao;
                dto.TrangThaiThiThe = Body.StatusDaBanGiao;
            }

            StepCalls.Add((maBanGiao, buoc, maTaiKhoan, diaDiem));
            return Task.CompletedTask;
        }
    }

    private static void SetUser(long userId, string role, params string[] perms)
    {
        var claims = new List<Claim>
        {
            new("sub", userId.ToString()),
            new("role", role)
        };
        foreach (var p in perms)
            claims.Add(new Claim("perm", p));

        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    private static FakeHandoverRepository CreateSeededRepo()
    {
        var repo = new FakeHandoverRepository();
        repo.Verifications[100] = ("DaDuyet", 10, 20);
        repo.Verifications[101] = ("ChoDuyet", 11, 21); // Chưa duyệt
        repo.Verifications[102] = ("DaDuyet", 12, 22);  // Thi thể chưa ở DaXacDinh

        repo.BodyStatuses[10] = Body.StatusDaXacDinh;
        repo.BodyStatuses[11] = Body.StatusDangXacMinh;
        repo.BodyStatuses[12] = Body.StatusDangLuuGiu;

        repo.RelativeToMissing[30] = 20; // Đúng thân nhân của hồ sơ mất tích 20
        repo.RelativeToMissing[31] = 21; // Khác hồ sơ mất tích

        repo.HandoverEligibleOfficers.Add(4); // nhaxac01 có quyền HANDOVER:HANDOVER
        return repo;
    }

    // ──────────────────────────────────────────
    // 1. State Machine Tests
    // ──────────────────────────────────────────

    [Theory]
    [InlineData(Handover.StatusChoBanGiao, Handover.StepKiemTra, true)]
    [InlineData(Handover.StatusChoBanGiao, Handover.StepHuy, true)]
    [InlineData(Handover.StatusChoBanGiao, Handover.StepGiao, false)]
    [InlineData(Handover.StatusChoBanGiao, Handover.StepXacNhan, false)]
    [InlineData(Handover.StatusDangKiemTra, Handover.StepGiao, true)]
    [InlineData(Handover.StatusDangKiemTra, Handover.StepHuy, true)]
    [InlineData(Handover.StatusDangKiemTra, Handover.StepXacNhan, false)]
    [InlineData(Handover.StatusDaGiao, Handover.StepXacNhan, true)]
    [InlineData(Handover.StatusDaGiao, Handover.StepHuy, false)]
    [InlineData(Handover.StatusDaXacNhan, Handover.StepHuy, false)]
    [InlineData(Handover.StatusHuy, Handover.StepKiemTra, false)]
    public void HandoverStateMachine_ValidatesSequentialSteps(string currentStatus, string step, bool expected)
    {
        Assert.Equal(expected, Handover.CanExecuteStep(currentStatus, step));
    }

    // ──────────────────────────────────────────
    // 2. Full Lifecycle: Create -> KIEMTRA -> GIAO -> XACNHAN
    // ──────────────────────────────────────────

    [Fact]
    public async Task FullHandoverLifecycle_CreateInspectDeliverConfirm_UpdatesBodyToDaBanGiao()
    {
        var previous = AccessControl.PrincipalProvider;
        try
        {
            var repo = CreateSeededRepo();
            var service = new HandoverService(repo);

            // Bước 0: Công an lập phiếu bàn giao (HANDOVER:CREATE)
            SetUser(2, "CONG_AN", "HANDOVER:VIEW:ALL", "HANDOVER:CREATE:ALL", "HANDOVER:UPDATE:ALL", "HANDOVER:CONFIRM:ALL");
            var created = await service.CreateAsync(new CreateHandoverRequest
            {
                MaXacMinh = 100,
                MaNguoiThan = 30,
                MaNguoiGiao = 4,
                DiaDiem = "Nhà xác Trung tâm"
            });
            Assert.Equal(Handover.StatusChoBanGiao, created.TrangThai);
            Assert.Equal(Body.StatusDaXacDinh, created.TrangThaiThiThe);

            // Bước 1: Nhà xác kiểm tra hồ sơ (KIEMTRA -> DangKiemTra)
            SetUser(4, "NHA_XAC", "HANDOVER:VIEW:ALL", "HANDOVER:UPDATE:ALL", "HANDOVER:HANDOVER:ALL", "HANDOVER:CONFIRM:ALL");
            var inspected = await service.InspectAsync(created.MaBanGiao);
            Assert.Equal(Handover.StatusDangKiemTra, inspected.TrangThai);

            // Bước 2: Nhà xác giao thi thể (GIAO -> DaGiao)
            var delivered = await service.DeliverAsync(created.MaBanGiao, "Phòng bàn giao số 1 - Nhà xác Trung tâm");
            Assert.Equal(Handover.StatusDaGiao, delivered.TrangThai);
            Assert.Equal("Phòng bàn giao số 1 - Nhà xác Trung tâm", delivered.DiaDiem);

            // Bước 3: Xác nhận hoàn tất (XACNHAN -> DaXacNhan + HoSoThiThe = DaBanGiao)
            var confirmed = await service.ConfirmAsync(created.MaBanGiao);
            Assert.Equal(Handover.StatusDaXacNhan, confirmed.TrangThai);
            Assert.Equal(Body.StatusDaBanGiao, confirmed.TrangThaiThiThe);
            Assert.Equal(Body.StatusDaBanGiao, repo.BodyStatuses[10]);
            Assert.Empty(confirmed.BuocTiepTheoHopLe);
            Assert.Equal(3, repo.StepCalls.Count);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task CancelFlow_AllowedFromChoBanGiaoAndDangKiemTra_BlockedFromDaGiao()
    {
        var previous = AccessControl.PrincipalProvider;
        try
        {
            var repo = CreateSeededRepo();
            var service = new HandoverService(repo);

            SetUser(2, "CONG_AN", "HANDOVER:VIEW:ALL", "HANDOVER:CREATE:ALL", "HANDOVER:UPDATE:ALL");
            var h1 = await service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 100, MaNguoiThan = 30, MaNguoiGiao = 4 });
            var cancelled1 = await service.CancelAsync(h1.MaBanGiao);
            Assert.Equal(Handover.StatusHuy, cancelled1.TrangThai);

            var h2 = await service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 100, MaNguoiThan = 30, MaNguoiGiao = 4 });
            await service.InspectAsync(h2.MaBanGiao);
            var cancelled2 = await service.CancelAsync(h2.MaBanGiao);
            Assert.Equal(Handover.StatusHuy, cancelled2.TrangThai);

            // Tạo phiếu thứ 3 đi tới DaGiao -> không được hủy
            var h3 = await service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 100, MaNguoiThan = 30, MaNguoiGiao = 4 });
            await service.InspectAsync(h3.MaBanGiao);
            SetUser(4, "NHA_XAC", "HANDOVER:HANDOVER:ALL", "HANDOVER:VIEW:ALL");
            await service.DeliverAsync(h3.MaBanGiao);

            SetUser(2, "CONG_AN", "HANDOVER:CREATE:ALL", "HANDOVER:VIEW:ALL");
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelAsync(h3.MaBanGiao));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    // ──────────────────────────────────────────
    // 3. RBAC & Precondition Validation Tests
    // ──────────────────────────────────────────

    [Fact]
    public async Task Rbac_EnforcesStepPermissionsStrictly()
    {
        var previous = AccessControl.PrincipalProvider;
        try
        {
            var repo = CreateSeededRepo();
            var service = new HandoverService(repo);

            // Chưa đăng nhập -> 401
            AccessControl.PrincipalProvider = () => null;
            await Assert.ThrowsAsync<UnauthenticatedException>(() => service.GetEligibleCasesAsync());

            // NGUOI_DAN -> 403
            SetUser(5, "NGUOI_DAN", "INCIDENT:VIEW:OWN");
            await Assert.ThrowsAsync<ForbiddenException>(() => service.GetPagedListAsync(new HandoverFilterRequest()));

            // NHA_XAC không có HANDOVER:CREATE -> không được lập phiếu
            SetUser(4, "NHA_XAC", "HANDOVER:VIEW:ALL", "HANDOVER:UPDATE:ALL", "HANDOVER:HANDOVER:ALL", "HANDOVER:CONFIRM:ALL");
            await Assert.ThrowsAsync<ForbiddenException>(() =>
                service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 100, MaNguoiThan = 30, MaNguoiGiao = 4 }));

            // CONG_AN lập phiếu và kiểm tra OK, nhưng không có HANDOVER:HANDOVER -> không được gọi GIAO
            SetUser(2, "CONG_AN", "HANDOVER:VIEW:ALL", "HANDOVER:CREATE:ALL", "HANDOVER:UPDATE:ALL", "HANDOVER:CONFIRM:ALL");
            var created = await service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 100, MaNguoiThan = 30, MaNguoiGiao = 4 });
            await service.InspectAsync(created.MaBanGiao);
            await Assert.ThrowsAsync<ForbiddenException>(() => service.DeliverAsync(created.MaBanGiao));

            // NHA_XAC không có HANDOVER:CREATE -> không được gọi HUY
            SetUser(4, "NHA_XAC", "HANDOVER:VIEW:ALL", "HANDOVER:UPDATE:ALL", "HANDOVER:HANDOVER:ALL", "HANDOVER:CONFIRM:ALL");
            await Assert.ThrowsAsync<ForbiddenException>(() => service.CancelAsync(created.MaBanGiao));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task CreateAsync_ViolatingPreconditions_ThrowsInvalidOperationException()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(2, "CONG_AN", "HANDOVER:CREATE:ALL", "HANDOVER:VIEW:ALL");
        try
        {
            var repo = CreateSeededRepo();
            var service = new HandoverService(repo);

            // XacMinh chưa ở trạng thái DaDuyet
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 101, MaNguoiThan = 31, MaNguoiGiao = 4 }));

            // HoSoThiThe không ở trạng thái DaXacDinh
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 102, MaNguoiThan = 30, MaNguoiGiao = 4 }));

            // NguoiThan không thuộc hồ sơ mất tích của phiên xác minh 100
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 100, MaNguoiThan = 31, MaNguoiGiao = 4 }));

            // NguoiGiao không có quyền HANDOVER:HANDOVER
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 100, MaNguoiThan = 30, MaNguoiGiao = 2 }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task ExecuteStepAsync_InvalidStepOrSkippedStep_ThrowsExpectedExceptions()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(2, "CONG_AN", "HANDOVER:CREATE:ALL", "HANDOVER:VIEW:ALL", "HANDOVER:UPDATE:ALL", "HANDOVER:CONFIRM:ALL");
        try
        {
            var repo = CreateSeededRepo();
            var service = new HandoverService(repo);

            var created = await service.CreateAsync(new CreateHandoverRequest { MaXacMinh = 100, MaNguoiThan = 30, MaNguoiGiao = 4 });

            // Tên bước không hợp lệ -> ArgumentException
            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.ExecuteStepAsync(created.MaBanGiao, new HandoverStepRequest { Buoc = "INVALID" }));

            // Bỏ qua KIEMTRA và GIAO để nhảy thẳng sang XACNHAN -> InvalidOperationException
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.ConfirmAsync(created.MaBanGiao));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    // ──────────────────────────────────────────
    // 4. Controller Tests
    // ──────────────────────────────────────────

    [Fact]
    public async Task HandoverController_Endpoints_ReturnExpectedStatusCodes()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(2, "CONG_AN", "HANDOVER:VIEW:ALL", "HANDOVER:CREATE:ALL", "HANDOVER:UPDATE:ALL", "HANDOVER:CONFIRM:ALL");
        try
        {
            var repo = CreateSeededRepo();
            var controller = new HandoverController(new HandoverService(repo));

            // Eligible cases
            var eligibleRes = await controller.GetEligibleCases();
            var eligibleOk = Assert.IsType<OkObjectResult>(eligibleRes.Result);
            var eligibleList = Assert.IsType<List<HandoverEligibleCaseDto>>(eligibleOk.Value);
            Assert.Single(eligibleList);
            Assert.Equal(100, eligibleList[0].MaXacMinh);

            // Create -> 201 Created
            var createRes = await controller.Create(new CreateHandoverRequest
            {
                MaXacMinh = 100,
                MaNguoiThan = 30,
                MaNguoiGiao = 4,
                DiaDiem = "Nhà xác Trung tâm"
            });
            var createdAt = Assert.IsType<CreatedAtActionResult>(createRes.Result);
            var createdDto = Assert.IsType<HandoverDto>(createdAt.Value);

            // GetById -> 200 OK & 404 NotFound
            Assert.IsType<OkObjectResult>((await controller.GetById(createdDto.MaBanGiao)).Result);
            Assert.IsType<NotFoundObjectResult>((await controller.GetById(9999)).Result);

            // Inspect -> 200 OK
            var inspectRes = await controller.Inspect(createdDto.MaBanGiao);
            var inspectOk = Assert.IsType<OkObjectResult>(inspectRes.Result);
            Assert.Equal(Handover.StatusDangKiemTra, Assert.IsType<HandoverDto>(inspectOk.Value).TrangThai);

            // Skip step -> 400 BadRequest
            Assert.IsType<BadRequestObjectResult>((await controller.Confirm(createdDto.MaBanGiao)).Result);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }
}
