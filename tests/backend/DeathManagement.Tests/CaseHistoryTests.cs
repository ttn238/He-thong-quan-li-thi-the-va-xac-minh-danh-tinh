using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[CollectionDefinition("CaseHistory tests", DisableParallelization = true)]
public class CaseHistoryCollection { }

[Collection("CaseHistory tests")]
public class CaseHistoryTests
{
    private sealed class FakeAuditRepo : IAuditLogRepository
    {
        public CaseTimelineResponseDto NextTimeline { get; set; } = new();

        public Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterRequest filter)
            => Task.FromResult(new PagedResult<AuditLogDto>());

        public Task<PagedResult<LoginHistoryDto>> GetLoginHistoryAsync(LoginHistoryFilterRequest filter)
            => Task.FromResult(new PagedResult<LoginHistoryDto>());

        public Task<AuditLogFilterOptionsDto> GetFilterOptionsAsync()
            => Task.FromResult(new AuditLogFilterOptionsDto());

        public Task<CaseTimelineResponseDto> GetCaseHistoryTimelineAsync(long? maHoSoThiThe, long? maTinBao)
            => Task.FromResult(NextTimeline);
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

    [Fact]
    public async Task GetCaseHistoryTimeline_MissingBothIds_ThrowsArgumentException()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "BODY:VIEW:ALL");
        try
        {
            var svc = new AuditLogService(new FakeAuditRepo());
            await Assert.ThrowsAsync<ArgumentException>(() => svc.GetCaseHistoryTimelineAsync(null, null));
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task GetCaseHistoryTimeline_NonPositiveId_ThrowsArgumentException()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "BODY:VIEW:ALL");
        try
        {
            var svc = new AuditLogService(new FakeAuditRepo());
            await Assert.ThrowsAsync<ArgumentException>(() => svc.GetCaseHistoryTimelineAsync(0, null));
            await Assert.ThrowsAsync<ArgumentException>(() => svc.GetCaseHistoryTimelineAsync(null, -5));
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task GetCaseHistoryTimeline_WithoutPermission_ThrowsForbidden()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("99", "NGUOI_DAN", "MISSING_PERSON:VIEW:OWN");
        try
        {
            var svc = new AuditLogService(new FakeAuditRepo());
            await Assert.ThrowsAsync<ForbiddenException>(() => svc.GetCaseHistoryTimelineAsync(1, null));
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task GetCaseHistoryTimeline_ValidBodyId_ReturnsOrderedTimeline()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("2", "CONG_AN", "BODY:VIEW:ALL");
        try
        {
            var repo = new FakeAuditRepo
            {
                NextTimeline = new CaseTimelineResponseDto
                {
                    MaHoSoThiThe = 5,
                    MaTinBao = 2,
                    MaTin = "TB000002",
                    TrangThaiHienTai = "DaBanGiao",
                    SuKien =
                    [
                        new CaseTimelineEventDto { GiaiDoan = "TinBao", TieuDe = "Tiếp nhận tin báo TB000002", ThoiGian = new DateTime(2026, 10, 1) },
                        new CaseTimelineEventDto { GiaiDoan = "HoSoThiThe", TieuDe = "Lập hồ sơ #5", ThoiGian = new DateTime(2026, 10, 2) },
                        new CaseTimelineEventDto { GiaiDoan = "BanGiao", TieuDe = "Hoàn tất bàn giao", ThoiGian = new DateTime(2026, 10, 5) },
                    ]
                }
            };

            var ctrl = new CaseHistoryController(new AuditLogService(repo));
            var actionRes = await ctrl.GetTimeline(maHoSoThiThe: 5);
            var ok = Assert.IsType<OkObjectResult>(actionRes.Result);
            var dto = Assert.IsType<CaseTimelineResponseDto>(ok.Value);
            Assert.Equal(5, dto.MaHoSoThiThe);
            Assert.Equal(3, dto.TongSuKien);
            Assert.Equal("BanGiao", dto.SuKien[^1].GiaiDoan);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }
}
