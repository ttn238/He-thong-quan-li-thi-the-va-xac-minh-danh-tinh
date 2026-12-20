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

    private List<HandoverEligibleCaseDto> _eligibleCases = [];
    private List<HandoverDto> _handovers = [];

    public FrmBanGiaoThiThe()
    {
        InitializeComponent();
        BuildUi();
        Load += async (_, _) => await RefreshAllAsync();
    }

    private void BuildUi()
    {
        BuildEligibleTab();
        BuildHandoversTab();
    }

    private static void StyleGrid(DataGridView g)
    {
        g.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        g.ColumnHeadersHeight = 36;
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
            new DataGridViewTextBoxColumn { Name = "MaHoSoThiThe", HeaderText = "Mã Thi thể", Width = 95 },
            new DataGridViewTextBoxColumn { Name = "MaHoSoMatTich", HeaderText = "Mã Mất tích", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "HoTenNguoiMatTich", HeaderText = "Họ tên người mất tích", Width = 210 },
            new DataGridViewTextBoxColumn { Name = "TrangThaiThiThe", HeaderText = "Trạng thái thi thể", Width = 140 },
            new DataGridViewTextBoxColumn { Name = "ViTriLuuTruHienThi", HeaderText = "Vị trí lưu trữ", Width = 170 },
            new DataGridViewTextBoxColumn { Name = "ThoiGianDuyet", HeaderText = "Thời gian duyệt", Width = 145 }
        );
        _dgvEligible.SelectionChanged += (_, _) => OnEligibleSelectionChanged();

        actionCard.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, actionCard.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);
        _cboRelative.SelectedIndexChanged += (_, _) => UpdateCreateButtonState();
        _btnCreateHandover.Click += async (_, _) => await CreateHandoverAsync();
    }

    private void BuildHandoversTab()
    {
        filterBar.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, filterBar.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);

        _cboStatusFilter.Items.AddRange([
            "-- Tất cả trạng thái --",
            "ChoKiemTra",
            "DaKiemTra",
            "DaBanGiao",
            "HoanTat",
            "DaHuy"
        ]);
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
            new DataGridViewTextBoxColumn { Name = "MaBanGiao", HeaderText = "Mã BG", Width = 70 },
            new DataGridViewTextBoxColumn { Name = "MaHoSoThiThe", HeaderText = "Mã Thi thể", Width = 85 },
            new DataGridViewTextBoxColumn { Name = "HoTenNguoiMatTich", HeaderText = "Họ tên người mất tích", Width = 175 },
            new DataGridViewTextBoxColumn { Name = "HoTenNguoiThan", HeaderText = "Thân nhân nhận", Width = 160 },
            new DataGridViewTextBoxColumn { Name = "QuanHeNguoiThan", HeaderText = "Quan hệ", Width = 95 },
            new DataGridViewTextBoxColumn { Name = "ViTriLuuTruHienThi", HeaderText = "Vị trí lưu trữ", Width = 135 },
            new DataGridViewTextBoxColumn { Name = "DiaDiem", HeaderText = "Địa điểm", Width = 145 },
            new DataGridViewTextBoxColumn { Name = "NhanTrangThai", HeaderText = "Trạng thái bàn giao", Width = 140 },
            new DataGridViewTextBoxColumn { Name = "TrangThaiThiThe", HeaderText = "TT Hồ sơ thi thể", Width = 125 }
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
            _eligibleCases = await _handoverService.GetEligibleCasesAsync();
            _dgvEligible.Rows.Clear();
            foreach (var item in _eligibleCases)
            {
                _dgvEligible.Rows.Add(
                    item.MaXacMinh,
                    item.MaHoSoThiThe,
                    item.MaHoSoMatTich,
                    item.HoTenNguoiMatTich,
                    item.TrangThaiThiThe,
                    item.ViTriLuuTruHienThi ?? "Chưa xếp ngăn",
                    item.ThoiGianDuyet?.ToString("dd/MM/yyyy HH:mm") ?? "—"
                );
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
            var status = _cboStatusFilter.SelectedIndex > 0 ? _cboStatusFilter.SelectedItem?.ToString() : null;
            var result = await _handoverService.GetPagedListAsync(new HandoverFilterRequest
            {
                Keyword = string.IsNullOrWhiteSpace(_txtKeyword.Text) ? null : _txtKeyword.Text.Trim(),
                TrangThai = status,
                PageIndex = 1,
                PageSize = 50
            });
            _handovers = result.Items.ToList();
            _dgvHandovers.Rows.Clear();
            foreach (var h in _handovers)
            {
                _dgvHandovers.Rows.Add(
                    h.MaBanGiao,
                    (object?)h.MaHoSoThiThe ?? "—",
                    h.HoTenNguoiMatTich ?? "—",
                    h.HoTenNguoiThan ?? "—",
                    h.QuanHeNguoiThan ?? "—",
                    h.ViTriLuuTruHienThi ?? "Chưa rõ",
                    h.DiaDiem ?? "—",
                    h.NhanTrangThai,
                    h.TrangThaiThiThe ?? "—"
                );
            }
            UpdateHandoverStepButtons();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách bàn giao: {ex.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private HandoverEligibleCaseDto? SelectedEligibleCase
        => _dgvEligible.CurrentRow?.Index is int idx && idx >= 0 && idx < _eligibleCases.Count
            ? _eligibleCases[idx]
            : null;

    private HandoverDto? SelectedHandover
        => _dgvHandovers.CurrentRow?.Index is int idx && idx >= 0 && idx < _handovers.Count
            ? _handovers[idx]
            : null;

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

        SetButtonState(_btnCreateHandover, canCreate, UITheme.Navy, Color.White);
    }

    private void UpdateHandoverStepButtons()
    {
        var h = SelectedHandover;
        var canStep = AccessControl.Can(ResourceHandover, ActionHandover) || AccessControl.Can(ResourceHandover, ActionUpdate);
        var canCloseBody = AccessControl.Can(ResourceBody, ActionUpdate);

        if (h is null)
        {
            _lblSelectedHandover.Text = "Chọn một biên bản bàn giao để thực hiện chuyển bước.";
            SetButtonState(_btnStepInspect, false, UITheme.Navy, Color.White);
            SetButtonState(_btnStepDeliver, false, UITheme.Navy, Color.White);
            SetButtonState(_btnStepConfirm, false, UITheme.MagnusGreen, Color.White);
            SetButtonState(_btnCloseBody, false, UITheme.DeusGold, UITheme.Navy);
            SetButtonState(_btnStepCancel, false, UITheme.ControlRed, Color.White);
            return;
        }

        _lblSelectedHandover.Text = $"Biên bản #{h.MaBanGiao} | Thi thể #{h.MaHoSoThiThe} ({h.HoTenNguoiMatTich ?? "N/A"}) | Trạng thái: {h.NhanTrangThai} | Hồ sơ thi thể: {h.TrangThaiThiThe ?? "N/A"}";

        SetButtonState(_btnStepInspect, canStep && h.TrangThai == "ChoKiemTra", UITheme.Navy, Color.White);
        SetButtonState(_btnStepDeliver, canStep && h.TrangThai == "DaKiemTra", UITheme.Navy, Color.White);
        SetButtonState(_btnStepConfirm, canStep && h.TrangThai == "DaBanGiao", UITheme.MagnusGreen, Color.White);
        SetButtonState(_btnCloseBody, canCloseBody && h.TrangThai == "HoanTat" && h.TrangThaiThiThe != Body.StatusDongHoSo, UITheme.DeusGold, UITheme.Navy);
        SetButtonState(_btnStepCancel, canStep && h.TrangThai is "ChoKiemTra" or "DaKiemTra", UITheme.ControlRed, Color.White);
    }

    private async Task CreateHandoverAsync()
    {
        if (SelectedEligibleCase is not { } pair || _cboRelative.SelectedItem is not RelativeChoice choice)
            return;

        var diaDiem = string.IsNullOrWhiteSpace(_txtDiaDiem.Text) ? "Nhà xác Trung tâm" : _txtDiaDiem.Text.Trim();
        var maNguoiGiao = AccessControl.UserId is long uid && uid > 0 ? uid : 1;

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

        if (MessageBox.Show(confirmMessage, $"Chuyển bước: {buoc}", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
