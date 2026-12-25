using Microsoft.EntityFrameworkCore;
using DeathManagement.API.DTOs.Handover;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Quản lý Bàn giao Thi thể (QLTT-108 / 10.13):
/// - Tab 1: Danh sách cặp đã duyệt xác minh (v_CapDaXacDinh) và lập biên bản bàn giao cho thân nhân.
/// - Tab 2: Theo dõi danh sách bàn giao và chuyển bước quy trình (KIEMTRA -> GIAO -> XACNHAN -> Đóng hồ sơ / HUY).
/// </summary>
public partial class FrmBanGiaoThiThe : Form
{
    private readonly HandoverService _handoverService = new();




    public FrmBanGiaoThiThe()
    {
        InitializeComponent();
        FormUi.Configure(this);
        BuildUi();
        Load += async (_, _) => await RefreshAllAsync();
    }

    private void BuildUi()
    {
        BuildEligibleTab();
        BuildHandoversTab();
        UpdateCreateButtonState();
        UpdateHandoverStepButtons();
    }

    private static void StyleGrid(DataGridView g)
    {
        g.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 40;
        g.RowTemplate.Height = 32;
        g.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
    }

    private void BuildEligibleTab()
    {
        toolbarEligible.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, toolbarEligible.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);
        btnReloadEligible.Click += async (_, _) => await LoadEligibleAsync();

        StyleGrid(_dgvEligible);
        _dgvEligible.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaXacMinh", HeaderText = "Mã XM", Width = 80 },
            new DataGridViewTextBoxColumn { Name = "MaHoSoThiThe", HeaderText = "Mã Thi thể", Width = 110 },
            new DataGridViewTextBoxColumn { Name = "MaHoSoMatTich", HeaderText = "Mã Mất tích", Width = 115 },
            new DataGridViewTextBoxColumn { Name = "HoTenNguoiMatTich", HeaderText = "Họ tên người mất tích", Width = 210 },
            new DataGridViewTextBoxColumn { Name = "TrangThaiThiThe", HeaderText = "Trạng thái thi thể", Width = 155 },
            new DataGridViewTextBoxColumn { Name = "ViTriLuuTruHienThi", HeaderText = "Vị trí lưu trữ", Width = 170 },
            new DataGridViewTextBoxColumn { Name = "ThoiGianDuyet", HeaderText = "Thời gian duyệt", Width = 150 }
        );
        _dgvEligible.SelectionChanged += (_, _) => OnEligibleSelectionChanged();

        actionCard.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, actionCard.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);
        _cboRelative.SelectedIndexChanged += (_, _) => UpdateCreateButtonState();
        _btnCreateHandover.Click += async (_, _) => await CreateHandoverAsync();
    }

    private void BuildHandoversTab()
    {
        filterBar.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, filterBar.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);

        _cboStatusFilter.Items.Add("Tất cả trạng thái");
        foreach (var status in Handover.ValidStatuses)
            _cboStatusFilter.Items.Add(Handover.GetStatusLabel(status));
        _cboStatusFilter.SelectedIndex = 0;

        btnFilterHandover.Click += async (_, _) => await LoadHandoversAsync();
        btnRefreshHandover.Click += async (_, _) =>
        {
            _txtKeyword.Clear();
            _cboStatusFilter.SelectedIndex = 0;
            await LoadHandoversAsync();
        };

        StyleGrid(_dgvHandovers);
        _dgvHandovers.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaBanGiao", HeaderText = "Mã BG", Width = 78 },
            new DataGridViewTextBoxColumn { Name = "MaHoSoThiThe", HeaderText = "Mã Thi thể", Width = 105 },
            new DataGridViewTextBoxColumn { Name = "HoTenNguoiMatTich", HeaderText = "Họ tên người mất tích", Width = 190 },
            new DataGridViewTextBoxColumn { Name = "HoTenNguoiThan", HeaderText = "Thân nhân nhận", Width = 160 },
            new DataGridViewTextBoxColumn { Name = "QuanHeNguoiThan", HeaderText = "Quan hệ", Width = 95 },
            new DataGridViewTextBoxColumn { Name = "ViTriLuuTruHienThi", HeaderText = "Vị trí lưu trữ", Width = 135 },
            new DataGridViewTextBoxColumn { Name = "DiaDiem", HeaderText = "Địa điểm", Width = 145 },
            new DataGridViewTextBoxColumn { Name = "NhanTrangThai", HeaderText = "Trạng thái bàn giao", Width = 165 },
            new DataGridViewTextBoxColumn { Name = "TrangThaiThiThe", HeaderText = "TT Hồ sơ thi thể", Width = 150 }
        );
        _dgvHandovers.SelectionChanged += (_, _) => UpdateHandoverStepButtons();

        workflowPanel.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, workflowPanel.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);

        _btnStepInspect.Click += async (_, _) => await ExecuteStepAsync("KIEMTRA", "Xác nhận kiểm tra hồ sơ & nhân thân trước khi giao?");
        _btnStepDeliver.Click += async (_, _) => await ExecuteStepAsync("GIAO", "Xác nhận bàn giao thi thể cho thân nhân tại hiện trường/nhà xác?");
        _btnStepConfirm.Click += async (_, _) => await ExecuteStepAsync("XACNHAN", "Xác nhận hoàn tất biên bản bàn giao thi thể?");
        _btnCloseBody.Click += async (_, _) => await CloseSelectedBodyAsync();
        _btnStepCancel.Click += async (_, _) => await ExecuteStepAsync("HUY", "Bạn có chắc chắn muốn hủy biên bản bàn giao này?");
    }

    private async Task RefreshAllAsync()
    {
        UseWaitCursor = true;
        try
        {
            await LoadEligibleAsync();
            await LoadHandoversAsync();
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private async Task LoadEligibleAsync()
    {
        try
        {
            var eligibleCases = await _handoverService.GetEligibleCasesAsync();
            _dgvEligible.Rows.Clear();
            foreach (var item in eligibleCases)
            {
                var index = _dgvEligible.Rows.Add(
                    item.MaXacMinh,
                    item.MaHoSoThiThe,
                    item.MaHoSoMatTich,
                    item.HoTenNguoiMatTich,
                    Body.GetStatusLabel(item.TrangThaiThiThe),
                    item.ViTriLuuTruHienThi ?? "Chưa xếp ngăn",
                    item.ThoiGianDuyet?.ToString("dd/MM/yyyy HH:mm") ?? "—"
                );
                _dgvEligible.Rows[index].Tag = item;
            }
            OnEligibleSelectionChanged();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách cặp đã duyệt: {ex.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task LoadHandoversAsync()
    {
        try
        {
            var status = _cboStatusFilter.SelectedIndex > 0 ? Handover.ValidStatuses[_cboStatusFilter.SelectedIndex - 1] : null;
            var result = await _handoverService.GetPagedListAsync(new HandoverFilterRequest
            {
                Keyword = string.IsNullOrWhiteSpace(_txtKeyword.Text) ? null : _txtKeyword.Text.Trim(),
                TrangThai = status,
                PageIndex = 1,
                PageSize = 50
            });

            _dgvHandovers.Rows.Clear();
            foreach (var h in result.Items)
            {
                var index = _dgvHandovers.Rows.Add(
                    h.MaBanGiao,
                    (object?)h.MaHoSoThiThe ?? "—",
                    h.HoTenNguoiMatTich ?? "—",
                    h.HoTenNguoiThan ?? "—",
                    h.QuanHeNguoiThan ?? "—",
                    h.ViTriLuuTruHienThi ?? "Chưa rõ",
                    h.DiaDiem ?? "—",
                    h.NhanTrangThai,
                    h.NhanTrangThaiThiThe ?? "—"
                );
                _dgvHandovers.Rows[index].Tag = h;
            }
            UpdateHandoverStepButtons();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách bàn giao: {ex.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private HandoverEligibleCaseDto? SelectedEligibleCase =>
        _dgvEligible.CurrentRow?.Tag as HandoverEligibleCaseDto;

    private HandoverDto? SelectedHandover => _dgvHandovers.CurrentRow?.Tag as HandoverDto;

    private void OnEligibleSelectionChanged()
    {
        var selected = SelectedEligibleCase;
        _cboRelative.Items.Clear();

        if (selected is null)
        {
            _lblSelectedCase.Text = "Chưa chọn cặp xác minh nào.";
            UpdateCreateButtonState();
            return;
        }

        _lblSelectedCase.Text = $"Cặp đã duyệt: XM #{selected.MaXacMinh} — Thi thể #{selected.MaHoSoThiThe} — Người mất tích: {selected.HoTenNguoiMatTich}";
        foreach (var rel in selected.DanhSachNguoiThan)
        {
            _cboRelative.Items.Add(new RelativeChoice(rel));
        }
        if (_cboRelative.Items.Count > 0)
            _cboRelative.SelectedIndex = 0;

        UpdateCreateButtonState();
    }

    private void UpdateCreateButtonState()
    {
        var canCreate = AccessControl.Can(ResourceHandover, ActionCreate)
            && SelectedEligibleCase is not null
            && _cboRelative.SelectedItem is RelativeChoice;

        _btnCreateHandover.AccessibleDescription = !AccessControl.Can(ResourceHandover, ActionCreate)
            ? "Bạn không có quyền lập biên bản." : "Chọn cặp đã duyệt và thân nhân nhận bàn giao.";
        SetButtonState(_btnCreateHandover, canCreate, UITheme.Navy, Color.White);
    }

    private void UpdateHandoverStepButtons()
    {
        var h = SelectedHandover;
        _lblSelectedHandover.Text = h == null ? "Chọn một biên bản để thực hiện chuyển bước."
            : $"Biên bản #{h.MaBanGiao} · Hồ sơ #{h.MaHoSoThiThe} · {h.NhanTrangThai} · {h.NhanTrangThaiThiThe}";

        void Step(Button button, string step, string permission, string hint, Color color)
        {
            var allowed = AccessControl.Can(ResourceHandover, permission);
            button.AccessibleDescription = !allowed ? "Tài khoản không có quyền thực hiện bước này."
                : h == null ? "Chọn biên bản bàn giao." : hint;
            SetButtonState(button, allowed && h != null && Handover.CanExecuteStep(h.TrangThai, step), color, Color.White);
        }

        Step(_btnStepInspect, Handover.StepKiemTra, ActionUpdate, "Chọn biên bản chờ bàn giao.", UITheme.Navy);
        Step(_btnStepDeliver, Handover.StepGiao, ActionHandover, "Chọn biên bản đang kiểm tra.", UITheme.Navy);
        Step(_btnStepConfirm, Handover.StepXacNhan, ActionConfirm, "Chỉ xác nhận sau khi đã giao thi thể.", UITheme.MagnusGreen);
        Step(_btnStepCancel, Handover.StepHuy, ActionCreate, "Chỉ hủy được trước khi giao thi thể.", UITheme.ControlRed);
        var canClose = AccessControl.Can(ResourceBody, ActionUpdate)
            && AccessControl.RoleCode != RoleMorgue
            && AccessControl.ScopeOf(ResourceBody, ActionUpdate) != ScopePartial;
        _btnCloseBody.AccessibleDescription = !canClose ? "Chỉ cán bộ xác minh / quản trị mới có quyền đóng hồ sơ." : "Chọn phiếu đã xác nhận có hồ sơ ở trạng thái đã bàn giao.";
        SetButtonState(_btnCloseBody, canClose && h?.TrangThai == Handover.StatusDaXacNhan &&
            h.TrangThaiThiThe == Body.StatusDaBanGiao, UITheme.Navy, Color.White);
    }

    private async Task CreateHandoverAsync()
    {
        if (SelectedEligibleCase is not { } pair || _cboRelative.SelectedItem is not RelativeChoice choice)
            return;

        var diaDiem = string.IsNullOrWhiteSpace(_txtDiaDiem.Text) ? "Nhà xác Trung tâm" : _txtDiaDiem.Text.Trim();
        var (maNguoiGiao, tenNguoiGiao) = await ResolveDelivererAsync();
        if (maNguoiGiao <= 0)
        {
            MessageBox.Show(
                "Không tìm thấy tài khoản Nhân viên nhà xác đang hoạt động để phân công giao thi thể.",
                "Thiếu người giao",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }
        var delivererNote = string.IsNullOrWhiteSpace(tenNguoiGiao) ? "" : $", người giao {tenNguoiGiao}";
        if (!FormUi.Confirm(this, $"Lập biên bản cho phiên xác minh #{pair.MaXacMinh}, người nhận {choice}{delivererNote}, tại {diaDiem}?")) return;

        try
        {
            var created = await _handoverService.CreateAsync(new CreateHandoverRequest
            {
                MaXacMinh = pair.MaXacMinh,
                MaNguoiThan = choice.Relative.MaNguoiThan,
                MaNguoiGiao = maNguoiGiao,
                DiaDiem = diaDiem
            });

            MessageBox.Show(
                $"Đã lập biên bản bàn giao #{created.MaBanGiao} cho thân nhân {choice.Relative.HoTen}.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            await RefreshAllAsync();
            _tabs.SelectedIndex = 1;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể lập biên bản bàn giao: {ex.Message}", "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task ExecuteStepAsync(string buoc, string confirmMessage)
    {
        if (SelectedHandover is not { } h) return;

        if (!FormUi.Confirm(this, $"Biên bản #{h.MaBanGiao} · Hồ sơ #{h.MaHoSoThiThe}\n{confirmMessage}"))
            return;

        try
        {
            await _handoverService.ExecuteStepAsync(h.MaBanGiao, new HandoverStepRequest
            {
                Buoc = buoc,
                DiaDiem = h.DiaDiem
            });
            await RefreshAllAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi thực hiện bước {buoc}: {ex.Message}", "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CloseSelectedBodyAsync()
    {
        if (SelectedHandover is not { MaHoSoThiThe: long bodyId } h) return;

        if (MessageBox.Show(
                $"Đóng hồ sơ thi thể #{bodyId} sau khi hoàn tất bàn giao cho thân nhân?",
                "Xác nhận đóng hồ sơ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            using var db = Program.NewDb();
            var bodyService = new BodyService(new BodyRepository(db));
            await bodyService.ChuyenTrangThaiAsync(bodyId, Body.StatusDongHoSo, "Hoàn tất bàn giao thi thể cho thân nhân");

            MessageBox.Show($"Đã đóng hồ sơ thi thể #{bodyId}.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await RefreshAllAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể đóng hồ sơ thi thể: {ex.Message}", "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static DataGridView CreateStyledGrid()
    {
        var dgv = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = UITheme.PaperCard,
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Font = UITheme.FontRegular(9f)
        };
        dgv.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        dgv.EnableHeadersVisualStyles = false;
        return dgv;
    }

    private static Button CreateActionButton(string text, Color back, Color fore, int width)
    {
        var btn = new Button
        {
            Text = text,
            UseMnemonic = false,
            Width = width,
            Height = 32,
            FlatStyle = FlatStyle.Flat,
            BackColor = back,
            ForeColor = fore,
            Font = UITheme.FontBold(8.75f),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 4, 8, 4)
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private static void SetButtonState(Button btn, bool enabled, Color activeBack, Color activeFore)
    {
        btn.Enabled = enabled;
        btn.BackColor = enabled ? activeBack : UITheme.Soft;
        btn.ForeColor = enabled ? activeFore : UITheme.Muted;
        btn.Cursor = enabled ? Cursors.Hand : Cursors.Default;
    }

    private static async Task<(long Id, string? Name)> ResolveDelivererAsync()
    {
        if (AccessControl.Can(ResourceHandover, ActionHandover) && AccessControl.UserId is long selfId && selfId > 0)
            return (selfId, null);

        await using var db = Program.NewDb();
        var conn = db.Database.GetDbConnection();
        if (conn.State != System.Data.ConnectionState.Open)
            await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT TOP 1 tk.MaTaiKhoan, tk.HoTen
            FROM dbo.TaiKhoanNguoiDung tk
            JOIN dbo.VaiTro vt ON vt.MaVaiTro = tk.MaVaiTro
            WHERE tk.TrangThai = N'HoatDong'
              AND vt.MaCode IN (N'NHA_XAC', N'ADMIN')
            ORDER BY CASE WHEN vt.MaCode = N'NHA_XAC' THEN 0 ELSE 1 END, tk.MaTaiKhoan ASC
            """;
        await using var r = await cmd.ExecuteReaderAsync();
        if (await r.ReadAsync())
            return (Convert.ToInt64(r.GetValue(0)), r.IsDBNull(1) ? null : r.GetString(1));

        return (0, null);
    }

    private sealed class RelativeChoice(HandoverRelativeDto relative)
    {
        public HandoverRelativeDto Relative { get; } = relative;
        public override string ToString()
        {
            var phone = string.IsNullOrWhiteSpace(Relative.SoDienThoai) ? "Chưa có SĐT" : Relative.SoDienThoai;
            return $"{Relative.HoTen} — {Relative.QuanHe} ({phone})";
        }
    }
}
