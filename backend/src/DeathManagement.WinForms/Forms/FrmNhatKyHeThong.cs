using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.Services;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình tra cứu Nhật ký hệ thống (Action Log) và Lịch sử đăng nhập cho Admin.
/// </summary>
public partial class FrmNhatKyHeThong : Form
{
    private readonly AuditLogService _service = new();

    public FrmNhatKyHeThong()
    {
        InitializeComponent();
        FormUi.Configure(this);
        SetupColumns();
        btnSearch.Click += async (_, _) => await TaiDuLieuAsync();
        btnReload.Click += async (_, _) => { _txtKeyword.Clear(); await TaiDuLieuAsync(); };
        Shown += async (_, _) => await TaiDuLieuAsync();
    }

    private void SetupColumns()
    {
        _dgvActions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thời gian", FillWeight = 18 });
        _dgvActions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tài khoản", FillWeight = 16 });
        _dgvActions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Vai trò", FillWeight = 14 });
        _dgvActions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Hành động", FillWeight = 22 });
        _dgvActions.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Đối tượng tác động", FillWeight = 30 });

        _dgvLogins.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thời gian", FillWeight = 18 });
        _dgvLogins.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tài khoản", FillWeight = 18 });
        _dgvLogins.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Họ tên", FillWeight = 20 });
        _dgvLogins.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Địa chỉ IP", FillWeight = 14 });
        _dgvLogins.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kết quả", FillWeight = 14 });
        _dgvLogins.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ghi chú", FillWeight = 16 });
    }

    private async Task TaiDuLieuAsync()
    {
        try
        {
            var kw = string.IsNullOrWhiteSpace(_txtKeyword.Text) ? null : _txtKeyword.Text.Trim();
            var actions = await _service.GetAuditLogsAsync(new AuditLogFilterRequest { Keyword = kw, PageSize = 100 });
            var logins = await _service.GetLoginHistoryAsync(new LoginHistoryFilterRequest { TenDangNhap = kw, PageSize = 100 });

            _dgvActions.Rows.Clear();
            foreach (var a in actions.Items)
            {
                _dgvActions.Rows.Add(
                    a.ThoiGian.ToString("dd/MM/yyyy HH:mm:ss"),
                    a.TenDangNhap ?? "Hệ thống",
                    a.VaiTro ?? "—",
                    a.NhanHanhDong,
                    a.DoiTuongTacDong ?? "—"
                );
            }

            _dgvLogins.Rows.Clear();
            foreach (var l in logins.Items)
            {
                _dgvLogins.Rows.Add(
                    l.ThoiGian.ToString("dd/MM/yyyy HH:mm:ss"),
                    l.TenDangNhap,
                    l.HoTen ?? "—",
                    l.DiaChiIP ?? "—",
                    l.ThanhCong ? "Thành công" : "Thất bại",
                    l.LyDoThatBai ?? "—"
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không tải được nhật ký: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
