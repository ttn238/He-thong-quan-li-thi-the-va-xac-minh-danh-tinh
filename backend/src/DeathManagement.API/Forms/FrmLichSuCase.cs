using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình truy vết Dòng thời gian xử lý vụ việc (Case Timeline - Task 11.2 / QLTT-112).
/// Gom sự kiện từ TinBao, HoSoThiThe, LichSuLuuTru, DoiSanh, XacMinh, PheDuyet, BanGiao và NhatKyHeThong.
/// </summary>
public sealed class FrmLichSuCase : Form
{
    private readonly IAuditLogService _service;
    private readonly NumericUpDown nudBodyId = new() { Minimum = 0, Maximum = 99999999, Width = 120, Value = 0 };
    private readonly NumericUpDown nudIncidentId = new() { Minimum = 0, Maximum = 99999999, Width = 120, Value = 0 };
    private readonly ComboBox cboStageFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly Button btnLoad = new() { Text = "🔍 TRUY VẾT TIMELINE", AutoSize = true, Padding = new Padding(12, 6, 12, 6), BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
    private readonly Label lblSummary = new() { AutoSize = true, ForeColor = UITheme.Navy, Font = UITheme.FontBold(9), Padding = new Padding(8, 7, 0, 0) };

    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoGenerateColumns = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None
    };

    private CaseTimelineResponseDto? _lastResult;

    public FrmLichSuCase(long? initialBodyId = null, long? initialIncidentId = null, IAuditLogService? service = null)
    {
        _service = service ?? new AuditLogService();
        Text = "Lịch sử xử lý vụ việc (Case Timeline - Task 11.2)";
        Size = new Size(1180, 720);
        MinimumSize = new Size(920, 560);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        if (initialBodyId.HasValue && initialBodyId.Value > 0) nudBodyId.Value = initialBodyId.Value;
        if (initialIncidentId.HasValue && initialIncidentId.Value > 0) nudIncidentId.Value = initialIncidentId.Value;

        BuildUi();
        btnLoad.Click += async (_, _) => await LoadTimelineAsync();
        cboStageFilter.SelectedIndexChanged += (_, _) => RenderEvents();

        if (nudBodyId.Value > 0 || nudIncidentId.Value > 0)
            Shown += async (_, _) => await LoadTimelineAsync();
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = UITheme.Navy, Padding = new Padding(18, 10, 18, 8) };
        header.Controls.Add(new Label { Text = "TRUY VẾT LỊCH SỬ VỤ VIỆC (CASE TIMELINE)", Font = UITheme.FontHeading(12.5f), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 10) });
        header.Controls.Add(new Label { Text = "Tổng hợp dòng thời gian khép kín: Tin báo -> Hồ sơ thi thể -> Lưu trữ -> Đối sánh -> Xác minh -> Phê duyệt -> Bàn giao -> Nhật ký.", Font = UITheme.FontRegular(8.8f), ForeColor = UITheme.Gold, AutoSize = true, Location = new Point(20, 38) });

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(14, 12, 14, 8), BackColor = Color.White, WrapContents = true };
        toolbar.Controls.Add(new Label { Text = "Mã HS Thi thể:", AutoSize = true, Margin = new Padding(2, 6, 4, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(nudBodyId);
        toolbar.Controls.Add(new Label { Text = "hoặc Mã Tin báo:", AutoSize = true, Margin = new Padding(10, 6, 4, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(nudIncidentId);

        cboStageFilter.Items.AddRange(["-- Tất cả giai đoạn --", "TinBao", "HoSoThiThe", "LuuTru", "DoiSanh", "XacMinh", "PheDuyet", "BanGiao", "NhatKy"]);
        cboStageFilter.SelectedIndex = 0;
        toolbar.Controls.Add(new Label { Text = "Lọc giai đoạn:", AutoSize = true, Margin = new Padding(10, 6, 4, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(cboStageFilter);

        btnLoad.FlatAppearance.BorderSize = 0;
        toolbar.Controls.Add(btnLoad);
        toolbar.Controls.Add(lblSummary);

        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        grid.RowTemplate.Height = 32;

        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThoiGian", HeaderText = "Thời gian", FillWeight = 62 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "GiaiDoan", HeaderText = "Giai đoạn", FillWeight = 45 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "TieuDe", HeaderText = "Sự kiện", FillWeight = 115 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "MoTa", HeaderText = "Chi tiết", FillWeight = 140 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 55 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "NguoiThucHien", HeaderText = "Người thực hiện", FillWeight = 65 });

        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || grid.Rows[e.RowIndex].Tag is not CaseTimelineEventDto ev) return;
            if (grid.Columns[e.ColumnIndex].Name == "GiaiDoan")
            {
                try { e.CellStyle!.ForeColor = ColorTranslator.FromHtml(ev.MauSac); } catch { }
                e.CellStyle!.Font = UITheme.FontBold(8.8f);
            }
        };

        var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12), BackColor = UITheme.Bg };
        gridWrap.Controls.Add(grid);

        Controls.Add(gridWrap);
        Controls.Add(toolbar);
        Controls.Add(header);
    }

    private async Task LoadTimelineAsync()
    {
        if (!AccessControl.Can(ResourceBody, ActionView) && !AccessControl.Can(ResourceIncident, ActionView) && !AccessControl.Can(ResourceAudit, ActionView))
        {
            MessageBox.Show(this, "Bạn không có quyền truy vết lịch sử vụ việc.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        long? bodyId = nudBodyId.Value > 0 ? (long)nudBodyId.Value : null;
        long? incidentId = nudIncidentId.Value > 0 ? (long)nudIncidentId.Value : null;
        if (!bodyId.HasValue && !incidentId.HasValue)
        {
            lblSummary.Text = "Nhập Mã HS Thi thể hoặc Mã Tin báo (> 0).";
            return;
        }

        btnLoad.Enabled = false;
        lblSummary.Text = "Đang tổng hợp dòng thời gian…";
        try
        {
            _lastResult = await _service.GetCaseHistoryTimelineAsync(bodyId, incidentId);
            RenderEvents();
        }
        catch (Exception ex)
        {
            lblSummary.Text = "Lỗi: " + ex.Message;
        }
        finally
        {
            btnLoad.Enabled = true;
        }
    }

    private void RenderEvents()
    {
        grid.Rows.Clear();
        if (_lastResult == null) return;

        var stage = cboStageFilter.SelectedIndex > 0 ? cboStageFilter.SelectedItem?.ToString() : null;
        var list = string.IsNullOrEmpty(stage)
            ? _lastResult.SuKien
            : _lastResult.SuKien.Where(x => x.GiaiDoan.Equals(stage, StringComparison.OrdinalIgnoreCase)).ToList();

        foreach (var ev in list)
        {
            var idx = grid.Rows.Add(
                ev.ThoiGian.ToString("dd/MM/yyyy HH:mm:ss"),
                ev.GiaiDoan,
                ev.TieuDe,
                ev.MoTa,
                ev.TrangThai ?? "—",
                ev.NguoiThucHien ?? "Hệ thống");
            grid.Rows[idx].Tag = ev;
        }

        var parts = new List<string>();
        if (_lastResult.MaHoSoThiThe.HasValue) parts.Add($"HS Thi thể #{_lastResult.MaHoSoThiThe}");
        if (_lastResult.MaTinBao.HasValue) parts.Add($"Tin báo {_lastResult.MaTin ?? $"#{_lastResult.MaTinBao}"}");
        if (!string.IsNullOrEmpty(_lastResult.TrangThaiHienTai)) parts.Add($"Trạng thái: {_lastResult.TrangThaiHienTai}");
        parts.Add($"{list.Count}/{_lastResult.TongSuKien} sự kiện");
        lblSummary.Text = string.Join(" · ", parts);
    }
}
