using System.Text.RegularExpressions;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Forms;

public partial class FrmThongBao : Form
{
    private List<NotificationItemDto> _items = [];
    public int UnreadCount { get; private set; }
    public event Action? NotificationsChanged;

    public FrmThongBao()
    {
        InitializeComponent();

        chkChuaDoc.CheckedChanged += async (_, _) => await LoadDataAsync();
        btnLamMoi.Click += async (_, _) => await LoadDataAsync();
        btnDanhDauDoc.Click += async (_, _) => await MarkSelectedReadAsync();
        btnDocTatCa.Click += async (_, _) => await MarkAllReadAsync();
        btnXuLyKhanCap.Click += async (_, _) => await OpenSelectedIncidentAsync();
        dgvThongBao.CellDoubleClick += async (_, _) => await OpenSelectedIncidentAsync();
        btnDong.Click += (_, _) => Close();

        Load += async (_, _) => await LoadDataAsync();
    }

    public async Task LoadDataAsync()
    {
        try
        {
            lblStatus.Text = "Đang tải thông báo...";
            NotificationFeedDto feed;

            if (WinFormsApiClient.HasApiConfigured && WinFormsApiClient.HasToken)
            {
                feed = await WinFormsApiClient.GetNotificationsAsync(chkChuaDoc.Checked, 50);
            }
            else if (Session.TaiKhoan != null)
            {
                await using var db = Program.NewDb();
                feed = await new NotificationService(db).GetMyNotificationsAsync(
                    Session.TaiKhoan.MaTaiKhoan, chkChuaDoc.Checked, 50);
            }
            else
            {
                feed = new NotificationFeedDto([], 0);
            }

            _items = feed.Items.ToList();
            UnreadCount = feed.UnreadCount;

            dgvThongBao.DataSource = _items.Select(x => new
            {
                x.MaThongBao,
                TrangThai = x.TrangThaiDoc ? "Đã đọc" : (IsEmergency(x.NoiDung) ? "🚨 KHẨN CẤP" : "● Chưa đọc"),
                NoiDung = x.NoiDung,
                ThoiGian = x.ThoiGian.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss")
            }).ToList();

            if (dgvThongBao.Columns["MaThongBao"] is { } colId)
            {
                colId.Width = 75;
                colId.FillWeight = 12;
                colId.HeaderText = "Mã";
            }
            if (dgvThongBao.Columns["TrangThai"] is { } colStatus)
            {
                colStatus.FillWeight = 20;
                colStatus.HeaderText = "Trạng thái";
            }
            if (dgvThongBao.Columns["NoiDung"] is { } colContent)
            {
                colContent.FillWeight = 48;
                colContent.HeaderText = "Nội dung thông báo";
            }
            if (dgvThongBao.Columns["ThoiGian"] is { } colTime)
            {
                colTime.FillWeight = 20;
                colTime.HeaderText = "Thời gian";
            }

            foreach (DataGridViewRow row in dgvThongBao.Rows)
            {
                var content = row.Cells["NoiDung"].Value?.ToString() ?? "";
                var status = row.Cells["TrangThai"].Value?.ToString() ?? "";
                if (IsEmergency(content))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (status.Contains("Chưa đọc"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }

            lblStatus.Text = $"Tổng {_items.Count} thông báo | Chưa đọc: {UnreadCount}";
            NotificationsChanged?.Invoke();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Lỗi tải thông báo: " + ex.Message;
        }
    }

    private NotificationItemDto? GetSelectedItem()
    {
        if (dgvThongBao.CurrentRow?.DataBoundItem == null) return null;
        if (!long.TryParse(dgvThongBao.CurrentRow.Cells["MaThongBao"].Value?.ToString(), out var id))
            return null;
        return _items.FirstOrDefault(x => x.MaThongBao == id);
    }

    private async Task MarkSelectedReadAsync()
    {
        var item = GetSelectedItem();
        if (item == null)
        {
            MessageBox.Show(this, "Vui lòng chọn một thông báo.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (WinFormsApiClient.HasApiConfigured && WinFormsApiClient.HasToken)
        {
            await WinFormsApiClient.MarkNotificationReadAsync(item.MaThongBao);
        }
        else if (Session.TaiKhoan != null)
        {
            await using var db = Program.NewDb();
            await new NotificationService(db).MarkAsReadAsync(Session.TaiKhoan.MaTaiKhoan, item.MaThongBao);
        }

        await LoadDataAsync();
    }

    private async Task MarkAllReadAsync()
    {
        if (WinFormsApiClient.HasApiConfigured && WinFormsApiClient.HasToken)
        {
            await WinFormsApiClient.MarkAllNotificationsReadAsync();
        }
        else if (Session.TaiKhoan != null)
        {
            await using var db = Program.NewDb();
            await new NotificationService(db).MarkAllAsReadAsync(Session.TaiKhoan.MaTaiKhoan);
        }

        await LoadDataAsync();
    }

    private async Task OpenSelectedIncidentAsync()
    {
        var item = GetSelectedItem();
        if (item == null)
        {
            MessageBox.Show(this, "Vui lòng chọn thông báo cần xử lý.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!item.TrangThaiDoc)
        {
            try
            {
                if (WinFormsApiClient.HasApiConfigured && WinFormsApiClient.HasToken)
                    await WinFormsApiClient.MarkNotificationReadAsync(item.MaThongBao);
            }
            catch { }
        }

        if (!AccessControl.Can(AuthorizationPolicies.ResourceIncident, AuthorizationPolicies.ActionView))
        {
            await LoadDataAsync();
            return;
        }

        var match = Regex.Match(item.NoiDung, @"\bTB[-_]?(\d+)\b", RegexOptions.IgnoreCase);
        if (match.Success && int.TryParse(match.Groups[1].Value, out var incidentId))
        {
            try
            {
                using var frm = new FrmChiTietTinBao(incidentId);
                frm.ShowDialog(this);
                await LoadDataAsync();
                return;
            }
            catch { }
        }

        using var listFrm = new FrmDanhSachTinBao();
        listFrm.ShowDialog(this);
        await LoadDataAsync();
    }

    public static bool IsEmergency(string? content)
    {
        if (string.IsNullOrWhiteSpace(content)) return false;
        return content.Contains("[KHẨN CẤP]", StringComparison.OrdinalIgnoreCase)
            || content.Contains("KHẨN CẤP", StringComparison.OrdinalIgnoreCase);
    }
}
