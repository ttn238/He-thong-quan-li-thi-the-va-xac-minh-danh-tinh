using System.Reflection;
using System.Security.Claims;
using DeathManagement.API.DTOs.TinBao;
using DeathManagement.API.Forms;
using DeathManagement.API.Security;

namespace DeathManagement.Tests;

/// <summary>
/// Bộ kiểm thử cho Task 10.6 — Danh sách tin báo cho cán bộ:
/// - Kiểm tra nhãn hiển thị Nguồn tin, Mức độ ưu tiên, Trạng thái
/// - Kiểm tra FrmDanhSachTinBao khởi tạo đầy đủ bộ lọc và DataGridView
/// </summary>
public class IncidentListTests
{
    [Theory]
    [InlineData("NguoiDan", "Người dân")]
    [InlineData("CanBo", "Cán bộ")]
    public void IncidentListItemDto_FormatsSourceLabel(string code, string expected)
    {
        var dto = new IncidentListItemDto { NguonTin = code };
        Assert.Equal(expected, dto.NhanNguonTin);
    }

    [Theory]
    [InlineData("KhanCap", "Khẩn cấp")]
    [InlineData("Cao", "Cao")]
    [InlineData("BinhThuong", "Bình thường")]
    [InlineData("Thap", "Thấp")]
    public void IncidentListItemDto_FormatsPriorityLabel(string code, string expected)
    {
        var dto = new IncidentListItemDto { MucDoUuTien = code };
        Assert.Equal(expected, dto.NhanMucDoUuTien);
    }

    [Theory]
    [InlineData("MoiTiepNhan", "Mới tiếp nhận")]
    [InlineData("DaTiepNhan", "Đã tiếp nhận")]
    [InlineData("YeuCauBoSung", "Yêu cầu bổ sung")]
    [InlineData("TuChoi", "Từ chối")]
    [InlineData("DangXacMinh", "Đang xác minh")]
    [InlineData("DaXuLy", "Đã xử lý")]
    public void IncidentListItemDto_FormatsStatusLabel(string code, string expected)
    {
        var dto = new IncidentListItemDto { TrangThai = code };
        Assert.Equal(expected, dto.NhanTrangThai);
    }

    [Fact]
    public void FrmDanhSachTinBao_InitializesAllFilterControlsAndColumns()
    {
        var prev = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(
            new[]
            {
                new Claim("sub", "1"),
                new Claim("role", "CONG_AN"),
                new Claim("perm", "INCIDENT:VIEW:ALL"),
                new Claim("perm", "INCIDENT:CREATE:ALL")
            }, "test"));

        try
        {
            using var frm = new FrmDanhSachTinBao();
            var combos = FindControls<System.Windows.Forms.ComboBox>(frm).ToList();
            var textBoxes = FindControls<System.Windows.Forms.TextBox>(frm).ToList();
            var grid = Assert.Single(FindControls<System.Windows.Forms.DataGridView>(frm));

            Assert.Equal(4, combos.Count); // Loại tin, Nguồn tin, Mức độ ưu tiên, Trạng thái
            Assert.Single(textBoxes);      // Ô tìm kiếm MaTin / Tiêu đề
            Assert.True(grid.Columns.Contains("MaTin"));
            Assert.True(grid.Columns.Contains("TenLoaiTinBao"));
            Assert.True(grid.Columns.Contains("NhanNguonTin"));
            Assert.True(grid.Columns.Contains("NhanMucDoUuTien"));
            Assert.True(grid.Columns.Contains("NhanTrangThai"));

            var item = new IncidentListItemDto
            {
                MaTinBao = 16,
                MaTin = "TB000016",
                ThoiGianXayRa = new DateTime(2026, 12, 23, 17, 46, 0)
            };
            frm.BindingContext = new System.Windows.Forms.BindingContext();
            typeof(FrmDanhSachTinBao).GetMethod("BindResults", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(frm, [new IncidentPagedResultDto { Items = [item], TotalCount = 1, TotalPages = 1 }]);

            Assert.Equal(9, grid.Columns.Count);
            var row = Assert.Single(grid.Rows.Cast<System.Windows.Forms.DataGridViewRow>());
            Assert.Same(item, row.DataBoundItem);
            Assert.Equal("Ẩn danh", row.Cells["HoTenNguoiBao"].FormattedValue);
            Assert.Equal(item.ThoiGianXayRa.ToString("dd/MM/yyyy HH:mm"), row.Cells["ThoiGianXayRa"].FormattedValue);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    private static IEnumerable<T> FindControls<T>(System.Windows.Forms.Control root) where T : System.Windows.Forms.Control
    {
        foreach (System.Windows.Forms.Control c in root.Controls)
        {
            if (c is T match) yield return match;
            foreach (var nested in FindControls<T>(c)) yield return nested;
        }
    }
}
