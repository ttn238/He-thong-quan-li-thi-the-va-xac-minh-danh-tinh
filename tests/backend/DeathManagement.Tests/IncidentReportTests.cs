using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.TinBao;
using DeathManagement.API.Security;
using Microsoft.AspNetCore.Mvc;

namespace DeathManagement.Tests;

[Collection("Body access")]
public class IncidentReportTests
{
    private static IDisposable WithPrincipal(string? role, params string[] perms)
    {
        var previous = AccessControl.PrincipalProvider;
        if (role == null)
        {
            AccessControl.PrincipalProvider = () => null;
        }
        else
        {
            var claims = new List<Claim> { new("sub", "5"), new("role", role) };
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
    public async Task ValidSubmissionGeneratesTbCodeAndCombinesAddress()
    {
        using var _ = WithPrincipal("NGUOI_DAN", "INCIDENT:CREATE:ALL");
        GuiTinBaoRequest? captured = null;
        var controller = new IncidentController(req =>
        {
            captured = req;
            return Task.FromResult(1);
        });

        var res = await controller.Submit(new GuiTinBaoRequest
        {
            MaLoaiTinBao = 1,
            TieuDe = "Phát hiện thi thể gần cầu",
            ThoiGianXayRa = DateTime.Now.AddMinutes(-15),
            DiaDiem = "Số 12 Nguyễn Huệ",
            XaPhuong = "Phường Bến Nghé",
            QuanHuyen = "Quận 1",
            TinhThanh = "TP. Hồ Chí Minh",
            NoiDung = "Phát hiện nạn nhân nam giới khoảng 40 tuổi.",
            MucDoUuTien = "KhanCap",
            AnDanh = true,
            HoTenNguoiBao = "Không nên lưu khi ẩn danh",
            SoDienThoaiNguoiBao = "0912345678"
        });

        var created = Assert.IsType<ObjectResult>(res.Result);
        Assert.Equal(201, created.StatusCode);
        var dto = Assert.IsType<GuiTinBaoResultDto>(created.Value);

        Assert.Equal(1, dto.MaTinBao);
        Assert.Equal("TB000001", dto.MaTin);
        Assert.Contains("TB000001", dto.ThongBao);
        Assert.NotNull(captured);
        Assert.Equal("Số 12 Nguyễn Huệ, Phường Bến Nghé, Quận 1, TP. Hồ Chí Minh", captured!.DiaDiem);
        Assert.Null(captured.HoTenNguoiBao);
        Assert.Null(captured.SoDienThoaiNguoiBao);
    }

    [Fact]
    public async Task MissingRequiredFieldsReturnBadRequest()
    {
        using var _ = WithPrincipal("CONG_AN", "INCIDENT:CREATE:ALL");
        var controller = new IncidentController(_ => Task.FromResult(10));

        // Thiếu Tiêu đề, Địa điểm, Thời gian, Nội dung
        var emptyRes = await controller.Submit(new GuiTinBaoRequest { MaLoaiTinBao = 1 });
        Assert.IsType<BadRequestObjectResult>(emptyRes.Result);

        var errors = new GuiTinBaoRequest
        {
            MaLoaiTinBao = 0,
            TieuDe = "",
            DiaDiem = "",
            NoiDung = "",
            ThoiGianXayRa = DateTime.Now.AddHours(2),
            SoDienThoaiNguoiBao = "abc"
        }.Validate();

        Assert.Contains(errors, e => e.Contains("loại tin báo", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(errors, e => e.Contains("Tiêu đề", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(errors, e => e.Contains("tương lai", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(errors, e => e.Contains("Địa điểm", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(errors, e => e.Contains("Nội dung", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(errors, e => e.Contains("Số điện thoại", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task UnauthorizedAndForbiddenRolesAreRejected()
    {
        var controller = new IncidentController(_ => Task.FromResult(2));
        var validReq = new GuiTinBaoRequest
        {
            MaLoaiTinBao = 1,
            TieuDe = "Tin báo kiểm thử",
            ThoiGianXayRa = DateTime.Now.AddMinutes(-5),
            DiaDiem = "Quận 1, TP.HCM",
            NoiDung = "Mô tả chi tiết hiện trường."
        };

        using (WithPrincipal(null))
        {
            Assert.IsType<UnauthorizedObjectResult>((await controller.Submit(validReq)).Result);
        }

        using (WithPrincipal("NHA_XAC", "STORAGE:VIEW:ALL"))
        {
            var res = await controller.Submit(validReq);
            var forbidden = Assert.IsType<ObjectResult>(res.Result);
            Assert.Equal(403, forbidden.StatusCode);
        }
    }
}
