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
public class FrmBanGiaoThiThe : Form
{
    private readonly HandoverService _handoverService = new();

    private TabControl _tabs = null!;
    private DataGridView _dgvEligible = null!;
    private DataGridView _dgvHandovers = null!;

    private Label _lblSelectedCase = null!;
    private ComboBox _cboRelative = null!;
    private TextBox _txtDiaDiem = null!;
    private Button _btnCreateHandover = null!;

    private TextBox _txtKeyword = null!;
    private ComboBox _cboStatusFilter = null!;
    private Label _lblSelectedHandover = null!;
    private Button _btnStepInspect = null!;
    private Button _btnStepDeliver = null!;
    private Button _btnStepConfirm = null!;
    private Button _btnCloseBody = null!;
    private Button _btnStepCancel = null!;

    private List<HandoverEligibleCaseDto> _eligibleCases = [];
    private List<HandoverDto> _handovers = [];

    public FrmBanGiaoThiThe()
    {
        Text = "Quản lý Bàn giao Thi thể — Hệ thống QLTT";
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);
        MinimumSize = new Size(1020, 640);

        BuildUi();
        Load += async (_, _) => await RefreshAllAsync();
    }

    private void BuildUi()
    {
        // Header Bureau Daylight
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = UITheme.Navy,
            Padding = new Padding(18, 12, 18, 10)
        };
        header.Controls.Add(new Label
        {
            Text = "QUẢN LÝ BÀN GIAO THI THỂ & ĐÓNG HỒ SƠ",
            ForeColor = Color.White,
            Font = UITheme.FontMono(12f, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 26,
            UseMnemonic = false
        });
        header.Controls.Add(new Label
        {
            Text = "Quy trình chuẩn: Cặp đã duyệt (v_CapDaXacDinh) -> Lập biên bản -> Kiểm tra -> Giao thi thể -> Xác nhận hoàn tất -> Đóng hồ sơ",
            ForeColor = UITheme.DeusGold,
            Font = UITheme.FontRegular(8.75f),
            Dock = DockStyle.Bottom,
            Height = 22,
            UseMnemonic = false
        });

        _tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = UITheme.FontBold(9.5f),
            Padding = new Point(14, 6)
        };

        var tabEligible = new TabPage("1. Cặp đã duyệt xác minh (Lập biên bản)") { BackColor = UITheme.Bg, Padding = new Padding(12) };
        var tabHandovers = new TabPage("2. Danh sách bàn giao & Chuyển bước") { BackColor = UITheme.Bg, Padding = new Padding(12) };

        BuildEligibleTab(tabEligible);
        BuildHandoversTab(tabHandovers);

        _tabs.TabPages.Add(tabEligible);
        _tabs.TabPages.Add(tabHandovers);

        Controls.Add(_tabs);
        Controls.Add(header);
    }

    private void BuildEligibleTab(TabPage page)
    {
        var toolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 44,
            BackColor = UITheme.PaperCard,
            Padding = new Padding(10, 8, 10, 8)
        };
        toolbar.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, toolbar.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);

        var lblHint = new Label
        {
            Text = "DANH SÁCH CẶP ĐÃ PHÊ DUYỆT XÁC MINH SẴN SÀNG BÀN GIAO (v_CapDaXacDinh)",
            Font = UITheme.FontMono(9f, FontStyle.Bold),
            ForeColor = UITheme.Navy,
            Dock = DockStyle.Left,
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };
        var btnReload = CreateActionButton("↻ Làm mới", UITheme.Soft, UITheme.Navy, 110);
        btnReload.Dock = DockStyle.Right;
        btnReload.Click += async (_, _) => await LoadEligibleAsync();

        toolbar.Controls.Add(lblHint);
        toolbar.Controls.Add(btnReload);

        _dgvEligible = CreateStyledGrid();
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

        var actionCard = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 145,
            BackColor = UITheme.PaperCard,
            Padding = new Padding(14, 12, 14, 12)
        };
        actionCard.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, actionCard.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);

        _lblSelectedCase = new Label
        {
            Text = "Chưa chọn cặp xác minh nào.",
            Font = UITheme.FontBold(9.5f),
            ForeColor = UITheme.Navy,
            Location = new Point(14, 10),
            Size = new Size(920, 22),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            UseMnemonic = false
        };

        var lblRel = new Label
        {
            Text = "Thân nhân nhận thi thể:",
            Font = UITheme.FontRegular(9f),
            ForeColor = UITheme.DarkText,
            Location = new Point(14, 42),
            Size = new Size(165, 22),
            UseMnemonic = false
        };
        _cboRelative = new ComboBox
        {
            Location = new Point(182, 39),
            Width = 380,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = UITheme.FontRegular(9f)
        };
        _cboRelative.SelectedIndexChanged += (_, _) => UpdateCreateButtonState();

        var lblLoc = new Label
        {
            Text = "Địa điểm bàn giao:",
            Font = UITheme.FontRegular(9f),
            ForeColor = UITheme.DarkText,
            Location = new Point(14, 76),
            Size = new Size(165, 22),
            UseMnemonic = false
        };
        _txtDiaDiem = new TextBox
        {
            Location = new Point(182, 73),
            Width = 380,
            Text = "Nhà xác Trung tâm",
            Font = UITheme.FontRegular(9f)
        };

        _btnCreateHandover = CreateActionButton("📋 Lập biên bản bàn giao", UITheme.Navy, Color.White, 220);
        _btnCreateHandover.Height = 36;
        _btnCreateHandover.Location = new Point(580, 56);
        _btnCreateHandover.Click += async (_, _) => await CreateHandoverAsync();

        actionCard.Controls.AddRange([_lblSelectedCase, lblRel, _cboRelative, lblLoc, _txtDiaDiem, _btnCreateHandover]);

        page.Controls.Add(_dgvEligible);
        page.Controls.Add(actionCard);
        page.Controls.Add(toolbar);
    }

    private void BuildHandoversTab(TabPage page)
    {
        var filterBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = UITheme.PaperCard,
            Padding = new Padding(10, 9, 10, 9)
        };
        filterBar.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, filterBar.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);

        var lblSearch = new Label
        {
            Text = "Tìm kiếm:",
            Location = new Point(10, 14),
            AutoSize = true,
            Font = UITheme.FontRegular(9f),
            UseMnemonic = false
        };
        _txtKeyword = new TextBox
        {
            Location = new Point(78, 11),
            Width = 240,
            PlaceholderText = "Mã bàn giao, tên người mất tích, thân nhân...",
            Font = UITheme.FontRegular(9f)
        };

        var lblStatus = new Label
        {
            Text = "Trạng thái:",
            Location = new Point(332, 14),
            AutoSize = true,
            Font = UITheme.FontRegular(9f),
            UseMnemonic = false
        };
        _cboStatusFilter = new ComboBox
        {
            Location = new Point(406, 11),
            Width = 175,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = UITheme.FontRegular(9f)
        };
        _cboStatusFilter.Items.AddRange([
            "-- Tất cả trạng thái --",
            "ChoKiemTra",
            "DaKiemTra",
            "DaBanGiao",
            "HoanTat",
            "DaHuy"
        ]);
        _cboStatusFilter.SelectedIndex = 0;

        var btnFilter = CreateActionButton("🔍 Lọc", UITheme.Navy, Color.White, 90);
        btnFilter.Location = new Point(592, 9);
        btnFilter.Click += async (_, _) => await LoadHandoversAsync();

        var btnRefresh = CreateActionButton("↻ Làm mới", UITheme.Soft, UITheme.Navy, 105);
        btnRefresh.Location = new Point(690, 9);
        btnRefresh.Click += async (_, _) =>
        {
            _txtKeyword.Clear();
            _cboStatusFilter.SelectedIndex = 0;
            await LoadHandoversAsync();
        };

        filterBar.Controls.AddRange([lblSearch, _txtKeyword, lblStatus, _cboStatusFilter, btnFilter, btnRefresh]);

        _dgvHandovers = CreateStyledGrid();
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

        var workflowPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 122,
            BackColor = UITheme.PaperCard,
            Padding = new Padding(12, 8, 12, 8)
        };
        workflowPanel.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, workflowPanel.ClientRectangle, UITheme.Line, ButtonBorderStyle.Solid);

        _lblSelectedHandover = new Label
        {
            Text = "Chọn một biên bản bàn giao để thực hiện chuyển bước.",
            Font = UITheme.FontBold(9f),
            ForeColor = UITheme.Navy,
            Dock = DockStyle.Top,
            Height = 24,
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        };

        var flowSteps = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true,
            Padding = new Padding(0, 4, 0, 0),
            BackColor = Color.Transparent
        };

        _btnStepInspect = CreateActionButton("1. Kiểm tra (KIEMTRA)", UITheme.Navy, Color.White, 175);
        _btnStepDeliver = CreateActionButton("2. Giao thi thể (GIAO)", UITheme.Navy, Color.White, 175);
        _btnStepConfirm = CreateActionButton("3. Xác nhận hoàn tất", UITheme.MagnusGreen, Color.White, 175);
        _btnCloseBody = CreateActionButton("4. Đóng hồ sơ thi thể", UITheme.DeusGold, UITheme.Navy, 175);
        _btnStepCancel = CreateActionButton("Hủy bàn giao", UITheme.ControlRed, Color.White, 130);

        _btnStepInspect.Click += async (_, _) => await ExecuteStepAsync("KIEMTRA", "Xác nhận kiểm tra hồ sơ & nhân thân trước khi giao?");
        _btnStepDeliver.Click += async (_, _) => await ExecuteStepAsync("GIAO", "Xác nhận bàn giao thi thể cho thân nhân tại hiện trường/nhà xác?");
        _btnStepConfirm.Click += async (_, _) => await ExecuteStepAsync("XACNHAN", "Xác nhận hoàn tất biên bản bàn giao thi thể?");
        _btnCloseBody.Click += async (_, _) => await CloseSelectedBodyAsync();
        _btnStepCancel.Click += async (_, _) => await ExecuteStepAsync("HUY", "Bạn có chắc chắn muốn hủy biên bản bàn giao này?");

        flowSteps.Controls.AddRange([_btnStepInspect, _btnStepDeliver, _btnStepConfirm, _btnCloseBody, _btnStepCancel]);
        workflowPanel.Controls.Add(flowSteps);
        workflowPanel.Controls.Add(_lblSelectedHandover);

        page.Controls.Add(_dgvHandovers);
        page.Controls.Add(workflowPanel);
        page.Controls.Add(filterBar);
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
