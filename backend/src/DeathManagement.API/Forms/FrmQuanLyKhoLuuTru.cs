using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Quản lý kho lưu trữ và điều phối ngăn lạnh (Task 10.12).
/// Tích hợp Sơ đồ lưới (Grid Map), Bảng danh sách vị trí kèm lọc Khu / Tủ / Trạng thái,
/// Hộp thoại Xếp thi thể vào ngăn, Điều chuyển vị trí thi thể, và Xem lịch sử di chuyển ngăn.
/// </summary>
public sealed class FrmQuanLyKhoLuuTru : Form
{
    private readonly IStorageService _storageService;
    private readonly IMortuaryService _mortuaryService;
    private readonly MortuaryKpiStrip _kpiStrip = new() { Dock = DockStyle.Fill };

    private readonly TabControl tabMain = new() { Dock = DockStyle.Fill };

    // Tab 1: Sơ đồ lưới (Grid Map)
    private readonly ComboBox cboMapKhu = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly ComboBox cboMapTu = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly FlowLayoutPanel flpGridCells = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        BackColor = UITheme.Bg,
        Padding = new Padding(10)
    };
    private readonly Panel pnlCellDetail = new()
    {
        Dock = DockStyle.Right,
        Width = 340,
        BackColor = Color.White,
        Padding = new Padding(14)
    };
    private readonly Label lblCellTitle = new() { AutoSize = true, Font = UITheme.FontBold(10.5f), ForeColor = UITheme.Navy };
    private readonly Label lblCellStatus = new() { AutoSize = true, Font = UITheme.FontBold(9f) };
    private readonly Label lblFullWarning = new()
    {
        AutoSize = false,
        Height = 46,
        Dock = DockStyle.Top,
        BackColor = Color.FromArgb(254, 226, 226),
        ForeColor = Color.FromArgb(185, 28, 28),
        Font = UITheme.FontBold(8.5f),
        Padding = new Padding(8, 6, 8, 6),
        Visible = false
    };
    private readonly ListBox lstOccupants = new() { Dock = DockStyle.Fill, Font = UITheme.FontRegular(9f) };
    private readonly Button btnCellAssign = new()
    {
        Text = "📥 Xếp thi thể vào ngăn này",
        Dock = DockStyle.Bottom,
        Height = 34,
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Navy,
        ForeColor = Color.White,
        Font = UITheme.FontBold(9f),
        Cursor = Cursors.Hand
    };
    private readonly Button btnCellMove = new()
    {
        Text = "🔄 Điều chuyển hồ sơ đang chọn",
        Dock = DockStyle.Bottom,
        Height = 34,
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Blue,
        ForeColor = Color.White,
        Font = UITheme.FontBold(9f),
        Cursor = Cursors.Hand
    };
    private readonly Button btnCellHistory = new()
    {
        Text = "📜 Lịch sử di chuyển ngăn",
        Dock = DockStyle.Bottom,
        Height = 34,
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Soft,
        ForeColor = UITheme.Navy,
        Font = UITheme.FontBold(9f),
        Cursor = Cursors.Hand
    };

    // Tab 2: Danh sách chi tiết vị trí & bộ lọc
    private readonly ComboBox cboListKhu = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly ComboBox cboListTu = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly ComboBox cboListTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly TextBox txtListKeyword = new() { Width = 180, PlaceholderText = "Tìm Khu, Tủ, Ngăn..." };
    private readonly DataGridView dgvLocations = new()
    {
        Dock = DockStyle.Fill,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle,
        RowHeadersVisible = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoGenerateColumns = false,
        ReadOnly = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private List<StorageMapCompartmentDto> _allCompartments = new();
    private StorageMapCompartmentDto? _selectedCell;
    private bool _suppressFilterEvents;

    public FrmQuanLyKhoLuuTru(IStorageService? storageService = null, IMortuaryService? mortuaryService = null)
    {
        AccessControl.Require(ResourceStorage, ActionView);
        _storageService = storageService ?? new StorageService();
        _mortuaryService = mortuaryService ?? new MortuaryService();

        Text = "Quản lý Kho lưu trữ & Điều phối Ngăn lạnh";
        ClientSize = new Size(1180, 740);
        MinimumSize = new Size(960, 620);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUI();
        _ = LoadAllAsync();
    }

    private void BuildUI()
    {
        // Header + Quick action buttons
        var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = UITheme.Navy, Padding = new Padding(16, 10, 16, 10) };
        var lblTitle = new Label
        {
            Text = "QUẢN LÝ KHO LƯU TRỮ & ĐIỀU PHỐI NGĂN LẠNH",
            UseMnemonic = false,
            ForeColor = Color.White,
            Font = UITheme.FontBold(11.5f),
            AutoSize = true,
            Location = new Point(16, 10)
        };
        var lblSub = new Label
        {
            Text = "Sơ đồ lưới ngăn lạnh thời gian thực, xếp/điều chuyển thi thể và theo dõi lịch sử di chuyển",
            ForeColor = UITheme.Gold,
            Font = UITheme.FontRegular(8.5f),
            AutoSize = true,
            Location = new Point(16, 35)
        };
        pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblSub });

        var pnlActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = Color.White,
            Padding = new Padding(14, 8, 14, 6),
            WrapContents = false
        };

        var canUpdate = AccessControl.Can(ResourceStorage, ActionUpdate);
        var btnQuickAssign = CreateActionButton("📥 Xếp thi thể vào ngăn", UITheme.Navy, Color.White);
        btnQuickAssign.Visible = canUpdate;
        btnQuickAssign.Click += async (_, _) => await OpenAssignDialogAsync(_selectedCell);

        var btnQuickMove = CreateActionButton("🔄 Điều chuyển vị trí", UITheme.Blue, Color.White);
        btnQuickMove.Visible = canUpdate;
        btnQuickMove.Click += async (_, _) => await OpenMoveDialogAsync(null, _selectedCell?.MaViTri);

        var btnCrudLocations = CreateActionButton("⚙️ Danh mục Khu - Tủ - Ngăn", UITheme.Soft, UITheme.Navy);
        btnCrudLocations.Click += async (_, _) =>
        {
            using var f = new FrmQuanLyViTriLuuTru(_storageService, _mortuaryService);
            f.ShowDialog(this);
            await LoadAllAsync();
        };

        var btnRefresh = CreateActionButton("↻ Làm mới", UITheme.Soft, UITheme.Navy);
        btnRefresh.Click += async (_, _) => await LoadAllAsync();

        pnlActions.Controls.AddRange(new Control[] { btnQuickAssign, btnQuickMove, btnCrudLocations, btnRefresh });

        // KPI Panel
        var pnlKpi = new Panel { Dock = DockStyle.Top, Height = 108, Padding = new Padding(12, 8, 12, 4), BackColor = UITheme.Bg };
        pnlKpi.Controls.Add(_kpiStrip);

        // Tabs
        var tabGrid = new TabPage("Sơ đồ lưới ngăn lạnh (Grid Map)") { BackColor = UITheme.Bg, Padding = new Padding(8) };
        BuildGridTab(tabGrid);

        var tabList = new TabPage("Danh sách vị trí & Lọc chi tiết") { BackColor = UITheme.Bg, Padding = new Padding(8) };
        BuildListTab(tabList);

        tabMain.TabPages.Add(tabGrid);
        tabMain.TabPages.Add(tabList);

        var pnlBody = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 4, 12, 12), BackColor = UITheme.Bg };
        pnlBody.Controls.Add(tabMain);

        Controls.Add(pnlBody);
        Controls.Add(pnlKpi);
        Controls.Add(pnlActions);
        Controls.Add(pnlHeader);
    }

    private void BuildGridTab(TabPage tab)
    {
        var pnlTop = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 44,
            BackColor = Color.White,
            Padding = new Padding(10, 8, 10, 6),
            WrapContents = false
        };

        cboMapKhu.SelectedIndexChanged += (_, _) =>
        {
            if (_suppressFilterEvents) return;
            _suppressFilterEvents = true;
            SyncMapCabinets();
            _suppressFilterEvents = false;
            RenderGridCells();
        };
        cboMapTu.SelectedIndexChanged += (_, _) => { if (!_suppressFilterEvents) RenderGridCells(); };

        var lblLegend = new Label
        {
            Text = "  🟢 Trống   🟠 Đang chứa một phần   🔴 Đã đầy",
            AutoSize = true,
            Margin = new Padding(16, 5, 0, 0),
            Font = UITheme.FontBold(8.5f),
            ForeColor = UITheme.DarkText
        };

        pnlTop.Controls.AddRange(new Control[]
        {
            new Label { Text = "Khu:", AutoSize = true, Margin = new Padding(0, 5, 6, 0), Font = UITheme.FontBold(9f) },
            cboMapKhu,
            new Label { Text = "Tủ:", AutoSize = true, Margin = new Padding(12, 5, 6, 0), Font = UITheme.FontBold(9f) },
            cboMapTu,
            lblLegend
        });

        // Right detail panel
        pnlCellDetail.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawLine(pen, 0, 0, 0, pnlCellDetail.Height);
        };

        var pnlCellHeader = new Panel { Dock = DockStyle.Top, Height = 52 };
        lblCellTitle.Location = new Point(0, 2);
        lblCellStatus.Location = new Point(0, 26);
        pnlCellHeader.Controls.AddRange(new Control[] { lblCellTitle, lblCellStatus });

        var pnlOccupantWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 8) };
        var lblOcc = new Label { Text = "Thi thể đang lưu giữ trong ngăn:", Dock = DockStyle.Top, Height = 22, Font = UITheme.FontBold(9f), ForeColor = UITheme.Navy };
        pnlOccupantWrap.Controls.Add(lstOccupants);
        pnlOccupantWrap.Controls.Add(lblOcc);

        btnCellAssign.FlatAppearance.BorderSize = 0;
        btnCellMove.FlatAppearance.BorderSize = 0;
        btnCellHistory.FlatAppearance.BorderSize = 0;

        btnCellAssign.Click += async (_, _) => await OpenAssignDialogAsync(_selectedCell);
        btnCellMove.Click += async (_, _) =>
        {
            var bodyId = GetSelectedOccupantBodyId();
            if (bodyId == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một hồ sơ thi thể trong ngăn để điều chuyển.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            await OpenMoveDialogAsync(bodyId, _selectedCell?.MaViTri);
        };
        btnCellHistory.Click += async (_, _) =>
        {
            var bodyId = GetSelectedOccupantBodyId();
            if (bodyId == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một hồ sơ thi thể trong ngăn để xem lịch sử di chuyển.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            await OpenHistoryDialogAsync(bodyId.Value);
        };

        pnlCellDetail.Controls.Add(pnlOccupantWrap);
        pnlCellDetail.Controls.Add(lblFullWarning);
        pnlCellDetail.Controls.Add(pnlCellHeader);
        pnlCellDetail.Controls.Add(btnCellHistory);
        pnlCellDetail.Controls.Add(btnCellMove);
        pnlCellDetail.Controls.Add(btnCellAssign);

        UpdateCellDetail(null);

        tab.Controls.Add(flpGridCells);
        tab.Controls.Add(pnlCellDetail);
        tab.Controls.Add(pnlTop);
    }

    private void BuildListTab(TabPage tab)
    {
        var pnlFilter = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.White,
            Padding = new Padding(10, 9, 10, 6),
            WrapContents = false
        };

        cboListTrangThai.Items.AddRange(new object[] { "-- Tất cả trạng thái --", "Trống", "Đang lưu giữ", "Đã đầy" });
        cboListTrangThai.SelectedIndex = 0;

        cboListKhu.SelectedIndexChanged += (_, _) => { if (!_suppressFilterEvents) { SyncListCabinets(); RenderListTable(); } };
        cboListTu.SelectedIndexChanged += (_, _) => { if (!_suppressFilterEvents) RenderListTable(); };
        cboListTrangThai.SelectedIndexChanged += (_, _) => { if (!_suppressFilterEvents) RenderListTable(); };
        txtListKeyword.TextChanged += (_, _) => RenderListTable();

        var btnListHistory = CreateActionButton("📜 Xem lịch sử hồ sơ", UITheme.Soft, UITheme.Navy);
        btnListHistory.Click += async (_, _) =>
        {
            var cell = GetSelectedRowCompartment();
            var occ = cell?.ThiTheDangLuuGiu.FirstOrDefault();
            if (occ == null)
            {
                MessageBox.Show(this, "Ngăn đang chọn hiện chưa chứa thi thể nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            await OpenHistoryDialogAsync(occ.MaHoSoThiThe);
        };

        pnlFilter.Controls.AddRange(new Control[]
        {
            new Label { Text = "Khu:", AutoSize = true, Margin = new Padding(0, 5, 4, 0), Font = UITheme.FontBold(9f) },
            cboListKhu,
            new Label { Text = "Tủ:", AutoSize = true, Margin = new Padding(10, 5, 4, 0), Font = UITheme.FontBold(9f) },
            cboListTu,
            new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(10, 5, 4, 0), Font = UITheme.FontBold(9f) },
            cboListTrangThai,
            txtListKeyword,
            btnListHistory
        });

        dgvLocations.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaViTri", HeaderText = "Mã VT", DataPropertyName = "MaViTri", FillWeight = 45 });
        dgvLocations.Columns.Add(new DataGridViewTextBoxColumn { Name = "Khu", HeaderText = "Khu", DataPropertyName = "Khu", FillWeight = 55 });
        dgvLocations.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tu", HeaderText = "Tủ", DataPropertyName = "Tu", FillWeight = 55 });
        dgvLocations.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ngan", HeaderText = "Ngăn", DataPropertyName = "Ngan", FillWeight = 60 });
        dgvLocations.Columns.Add(new DataGridViewTextBoxColumn { Name = "SucChua", HeaderText = "Đang chứa / Sức chứa", DataPropertyName = "SucChuaHienThi", FillWeight = 80 });
        dgvLocations.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", DataPropertyName = "TrangThaiHienThi", FillWeight = 85 });
        dgvLocations.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoSo", HeaderText = "Thi thể đang chứa", DataPropertyName = "HoSoHienThi", FillWeight = 120 });

        dgvLocations.CellDoubleClick += async (_, _) =>
        {
            var cell = GetSelectedRowCompartment();
            if (cell == null) return;
            if (cell.ConTrong <= 0)
            {
                MessageBox.Show(this, $"Ngăn [{cell.Khu} - {cell.Tu} - {cell.Ngan}] đã đầy sức chứa ({cell.DangChua}/{cell.SucChua}).", "Cảnh báo ngăn đầy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            var occ = cell.ThiTheDangLuuGiu.FirstOrDefault();
            if (occ != null) await OpenHistoryDialogAsync(occ.MaHoSoThiThe);
        };

        tab.Controls.Add(dgvLocations);
        tab.Controls.Add(pnlFilter);
    }

    private async Task LoadAllAsync()
    {
        try
        {
            var overviewTask = _mortuaryService.GetOverviewAsync();
            var rootMap = await _storageService.GetStorageMapAsync();
            var zoneTasks = rootMap.DanhSachKhu.Select(k => _storageService.GetStorageMapAsync(k)).ToList();

            await Task.WhenAll(zoneTasks);
            var summary = await overviewTask;

            if (IsDisposed) return;

            _kpiStrip.Bind(summary);
            _allCompartments = zoneTasks.SelectMany(t => t.Result.DanhSachNgan).ToList();

            PopulateZoneDropdowns(rootMap.DanhSachKhu);
            RenderGridCells();
            RenderListTable();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show(this, $"Không thể tải dữ liệu kho lưu trữ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PopulateZoneDropdowns(List<string> khuList)
    {
        _suppressFilterEvents = true;
        try
        {
            var prevMapKhu = cboMapKhu.SelectedItem?.ToString();
            cboMapKhu.Items.Clear();
            cboMapKhu.Items.Add("-- Tất cả Khu --");
            foreach (var k in khuList) cboMapKhu.Items.Add(k);
            cboMapKhu.SelectedIndex = prevMapKhu != null && cboMapKhu.Items.Contains(prevMapKhu)
                ? cboMapKhu.Items.IndexOf(prevMapKhu)
                : (khuList.Count > 0 ? 1 : 0);

            var prevListKhu = cboListKhu.SelectedItem?.ToString();
            cboListKhu.Items.Clear();
            cboListKhu.Items.Add("-- Tất cả Khu --");
            foreach (var k in khuList) cboListKhu.Items.Add(k);
            cboListKhu.SelectedIndex = prevListKhu != null && cboListKhu.Items.Contains(prevListKhu)
                ? cboListKhu.Items.IndexOf(prevListKhu)
                : 0;

            SyncMapCabinets();
            SyncListCabinets();
        }
        finally
        {
            _suppressFilterEvents = false;
        }
    }

    private void SyncMapCabinets()
    {
        var selectedKhu = cboMapKhu.SelectedIndex > 0 ? cboMapKhu.SelectedItem?.ToString() : null;
        var prev = cboMapTu.SelectedItem?.ToString();
        cboMapTu.Items.Clear();
        cboMapTu.Items.Add("-- Tất cả Tủ --");
        var tus = _allCompartments
            .Where(c => selectedKhu == null || string.Equals(c.Khu, selectedKhu, StringComparison.OrdinalIgnoreCase))
            .Select(c => c.Tu)
            .Distinct()
            .OrderBy(t => t);
        foreach (var t in tus) cboMapTu.Items.Add(t);
        cboMapTu.SelectedIndex = prev != null && cboMapTu.Items.Contains(prev) ? cboMapTu.Items.IndexOf(prev) : 0;
    }

    private void SyncListCabinets()
    {
        var selectedKhu = cboListKhu.SelectedIndex > 0 ? cboListKhu.SelectedItem?.ToString() : null;
        cboListTu.Items.Clear();
        cboListTu.Items.Add("-- Tất cả Tủ --");
        var tus = _allCompartments
            .Where(c => selectedKhu == null || string.Equals(c.Khu, selectedKhu, StringComparison.OrdinalIgnoreCase))
            .Select(c => c.Tu)
            .Distinct()
            .OrderBy(t => t);
        foreach (var t in tus) cboListTu.Items.Add(t);
        cboListTu.SelectedIndex = 0;
    }

    private void RenderGridCells()
    {
        var selectedKhu = cboMapKhu.SelectedIndex > 0 ? cboMapKhu.SelectedItem?.ToString() : null;
        var selectedTu = cboMapTu.SelectedIndex > 0 ? cboMapTu.SelectedItem?.ToString() : null;

        var cells = _allCompartments
            .Where(c => selectedKhu == null || string.Equals(c.Khu, selectedKhu, StringComparison.OrdinalIgnoreCase))
            .Where(c => selectedTu == null || string.Equals(c.Tu, selectedTu, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Khu).ThenBy(c => c.Tu).ThenBy(c => c.Ngan)
            .ToList();

        flpGridCells.SuspendLayout();
        flpGridCells.Controls.Clear();

        foreach (var cell in cells)
        {
            var (bg, fg) = cell.MucDo switch
            {
                "DaDay" => (Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
                "MotPhan" => (Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9)),
                _ => (Color.FromArgb(220, 252, 231), Color.FromArgb(21, 128, 61))
            };

            var btn = new Button
            {
                Size = new Size(138, 72),
                Margin = new Padding(6),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = fg,
                Font = UITheme.FontBold(9f),
                Text = $"{cell.Khu} - {cell.Tu}\nNgăn {cell.Ngan} ({cell.DangChua}/{cell.SucChua})",
                Cursor = Cursors.Hand,
                Tag = cell
            };
            btn.FlatAppearance.BorderColor = fg;
            btn.FlatAppearance.BorderSize = _selectedCell?.MaViTri == cell.MaViTri ? 3 : 1;
            btn.Click += (_, _) => UpdateCellDetail(cell);
            flpGridCells.Controls.Add(btn);
        }

        flpGridCells.ResumeLayout();

        if (_selectedCell != null)
        {
            var refreshed = _allCompartments.FirstOrDefault(c => c.MaViTri == _selectedCell.MaViTri);
            UpdateCellDetail(refreshed);
        }
    }

    private void UpdateCellDetail(StorageMapCompartmentDto? cell)
    {
        _selectedCell = cell;
        lstOccupants.Items.Clear();

        if (cell == null)
        {
            lblCellTitle.Text = "Chưa chọn ngăn lạnh";
            lblCellStatus.Text = "Bấm vào một ô trên sơ đồ lưới";
            lblCellStatus.ForeColor = UITheme.Muted;
            lblFullWarning.Visible = false;
            btnCellAssign.Enabled = false;
            btnCellMove.Enabled = false;
            btnCellHistory.Enabled = false;
            ApplyDisabledStyle(btnCellAssign, UITheme.Navy, Color.White);
            ApplyDisabledStyle(btnCellMove, UITheme.Blue, Color.White);
            ApplyDisabledStyle(btnCellHistory, UITheme.Soft, UITheme.Navy);
            return;
        }

        lblCellTitle.Text = $"Ngăn {cell.Ngan} ({cell.Khu} - {cell.Tu})";
        lblCellStatus.Text = cell.ConTrong <= 0
            ? $"ĐÃ ĐẦY ({cell.DangChua}/{cell.SucChua})"
            : cell.DangChua > 0
                ? $"Đang lưu giữ ({cell.DangChua}/{cell.SucChua}, trống {cell.ConTrong})"
                : $"Trống (0/{cell.SucChua})";
        lblCellStatus.ForeColor = cell.ConTrong <= 0 ? UITheme.Red : cell.DangChua > 0 ? UITheme.Gold : UITheme.Green;

        if (cell.ConTrong <= 0)
        {
            lblFullWarning.Text = $"⛔ Ngăn đã đầy sức chứa ({cell.DangChua}/{cell.SucChua}). Không thể xếp thêm thi thể!";
            lblFullWarning.Visible = true;
        }
        else
        {
            lblFullWarning.Visible = false;
        }

        foreach (var o in cell.ThiTheDangLuuGiu)
        {
            lstOccupants.Items.Add(new OccupantItem(o.MaHoSoThiThe, $"Hồ sơ #{o.MaHoSoThiThe} (Vào: {o.ThoiGianTiepNhan:dd/MM/yyyy HH:mm})"));
        }
        if (lstOccupants.Items.Count > 0) lstOccupants.SelectedIndex = 0;

        var canUpdate = AccessControl.Can(ResourceStorage, ActionUpdate);
        btnCellAssign.Enabled = canUpdate;
        btnCellMove.Enabled = canUpdate && cell.ThiTheDangLuuGiu.Count > 0;
        btnCellHistory.Enabled = cell.ThiTheDangLuuGiu.Count > 0;
        ApplyDisabledStyle(btnCellAssign, UITheme.Navy, Color.White);
        ApplyDisabledStyle(btnCellMove, UITheme.Blue, Color.White);
        ApplyDisabledStyle(btnCellHistory, UITheme.Soft, UITheme.Navy);
    }

    private static void ApplyDisabledStyle(Button btn, Color enabledBg, Color enabledFg)
    {
        btn.BackColor = btn.Enabled ? enabledBg : UITheme.Soft;
        btn.ForeColor = btn.Enabled ? enabledFg : UITheme.Muted;
        btn.Cursor = btn.Enabled ? Cursors.Hand : Cursors.Default;
    }

    private void RenderListTable()
    {
        var khu = cboListKhu.SelectedIndex > 0 ? cboListKhu.SelectedItem?.ToString() : null;
        var tu = cboListTu.SelectedIndex > 0 ? cboListTu.SelectedItem?.ToString() : null;
        var trangThai = cboListTrangThai.SelectedIndex > 0 ? cboListTrangThai.SelectedItem?.ToString() : null;
        var kw = txtListKeyword.Text.Trim();

        var rows = _allCompartments
            .Where(c => khu == null || string.Equals(c.Khu, khu, StringComparison.OrdinalIgnoreCase))
            .Where(c => tu == null || string.Equals(c.Tu, tu, StringComparison.OrdinalIgnoreCase))
            .Where(c => trangThai switch
            {
                "Trống" => c.DangChua == 0,
                "Đang lưu giữ" => c.DangChua > 0,
                "Đã đầy" => c.ConTrong <= 0,
                _ => true
            })
            .Where(c => string.IsNullOrEmpty(kw) || $"{c.Khu} {c.Tu} {c.Ngan}".Contains(kw, StringComparison.OrdinalIgnoreCase))
            .Select(c => new StorageRowView
            {
                MaViTri = c.MaViTri,
                Khu = c.Khu,
                Tu = c.Tu,
                Ngan = c.Ngan,
                SucChuaHienThi = $"{c.DangChua}/{c.SucChua}",
                TrangThaiHienThi = c.ConTrong <= 0 ? "Đã đầy" : c.DangChua > 0 ? "Đang lưu giữ" : "Trống",
                HoSoHienThi = c.ThiTheDangLuuGiu.Count == 0
                    ? "Trống"
                    : string.Join(", ", c.ThiTheDangLuuGiu.Select(o => $"#{o.MaHoSoThiThe}")),
                Source = c
            })
            .ToList();

        dgvLocations.DataSource = rows;
    }

    private long? GetSelectedOccupantBodyId() =>
        (lstOccupants.SelectedItem as OccupantItem)?.MaHoSoThiThe;

    private StorageMapCompartmentDto? GetSelectedRowCompartment() =>
        dgvLocations.CurrentRow?.DataBoundItem is StorageRowView r ? r.Source : null;

    private async Task OpenAssignDialogAsync(StorageMapCompartmentDto? preselectedCell)
    {
        if (preselectedCell != null && preselectedCell.ConTrong <= 0)
        {
            MessageBox.Show(
                this,
                $"Ngăn [{preselectedCell.Khu} - {preselectedCell.Tu} - {preselectedCell.Ngan}] đã đầy sức chứa ({preselectedCell.DangChua}/{preselectedCell.SucChua}). Vui lòng chọn ngăn khác!",
                "Cảnh báo ngăn đầy",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        using var dlg = new Form
        {
            Text = "Xếp thi thể vào ngăn lưu trữ",
            ClientSize = new Size(440, 230),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.White
        };

        var txtBodyId = new TextBox { Left = 150, Top = 24, Width = 250 };
        var cboSlot = new ComboBox { Left = 150, Top = 64, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
        var freeSlots = _allCompartments.Where(c => c.ConTrong > 0).ToList();
        foreach (var s in freeSlots) cboSlot.Items.Add(new SlotComboItem(s));
        if (preselectedCell != null)
        {
            var idx = freeSlots.FindIndex(s => s.MaViTri == preselectedCell.MaViTri);
            if (idx >= 0) cboSlot.SelectedIndex = idx;
        }
        else if (cboSlot.Items.Count > 0) cboSlot.SelectedIndex = 0;

        var lblWarn = new Label { Left = 20, Top = 104, Width = 380, Height = 36, ForeColor = UITheme.Red, Font = UITheme.FontRegular(8.5f) };
        if (freeSlots.Count == 0) lblWarn.Text = "⚠️ Hiện không còn ngăn nào trống trong kho!";

        var btnOk = new Button { Text = "Xác nhận xếp ngăn", Left = 180, Top = 160, Width = 140, Height = 34, BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        var btnCancel = new Button { Text = "Hủy", Left = 330, Top = 160, Width = 70, Height = 34 };
        btnCancel.Click += (_, _) => dlg.Close();
        btnOk.Click += async (_, _) =>
        {
            if (!long.TryParse(txtBodyId.Text.Trim(), out var maHoSo) || maHoSo <= 0)
            {
                lblWarn.Text = "Vui lòng nhập mã hồ sơ thi thể hợp lệ.";
                return;
            }
            if (cboSlot.SelectedItem is not SlotComboItem chosen)
            {
                lblWarn.Text = "Vui lòng chọn ngăn lưu trữ còn chỗ trống.";
                return;
            }

            try
            {
                btnOk.Enabled = false;
                await _storageService.AssignStorageLocationAsync(new AssignStorageLocationRequest
                {
                    MaHoSoThiThe = maHoSo,
                    MaViTri = chosen.Slot.MaViTri
                });
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            }
            catch (Exception ex)
            {
                lblWarn.Text = ex.Message;
                btnOk.Enabled = true;
            }
        };

        dlg.Controls.AddRange(new Control[]
        {
            new Label { Text = "Mã hồ sơ thi thể:", Left = 20, Top = 27, AutoSize = true },
            txtBodyId,
            new Label { Text = "Ngăn lưu trữ:", Left = 20, Top = 67, AutoSize = true },
            cboSlot,
            lblWarn,
            btnOk,
            btnCancel
        });

        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadAllAsync();
    }

    private async Task OpenMoveDialogAsync(long? prefilledBodyId, int? sourceLocationId)
    {
        using var dlg = new Form
        {
            Text = "Điều chuyển vị trí thi thể",
            ClientSize = new Size(460, 300),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.White
        };

        var txtBodyId = new TextBox
        {
            Left = 150,
            Top = 24,
            Width = 275,
            Text = prefilledBodyId?.ToString() ?? string.Empty,
            ReadOnly = prefilledBodyId.HasValue
        };

        var cboTarget = new ComboBox { Left = 150, Top = 64, Width = 275, DropDownStyle = ComboBoxStyle.DropDownList };
        var targets = _allCompartments.Where(c => c.MaViTri != sourceLocationId).ToList();
        foreach (var t in targets) cboTarget.Items.Add(new SlotComboItem(t));
        if (cboTarget.Items.Count > 0) cboTarget.SelectedIndex = 0;

        var txtReason = new TextBox { Left = 150, Top = 104, Width = 275, Height = 64, Multiline = true };
        var lblWarn = new Label { Left = 20, Top = 178, Width = 405, Height = 38, ForeColor = UITheme.Red, Font = UITheme.FontRegular(8.5f) };

        cboTarget.SelectedIndexChanged += (_, _) =>
        {
            if (cboTarget.SelectedItem is SlotComboItem s && s.Slot.ConTrong <= 0)
                lblWarn.Text = $"⚠️ CẢNH BÁO: Ngăn [{s.Slot.Khu}-{s.Slot.Tu}-{s.Slot.Ngan}] đã đầy ({s.Slot.DangChua}/{s.Slot.SucChua}).";
            else
                lblWarn.Text = string.Empty;
        };

        var btnOk = new Button { Text = "Xác nhận điều chuyển", Left = 185, Top = 232, Width = 155, Height = 34, BackColor = UITheme.Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        var btnCancel = new Button { Text = "Hủy", Left = 350, Top = 232, Width = 75, Height = 34 };
        btnCancel.Click += (_, _) => dlg.Close();

        btnOk.Click += async (_, _) =>
        {
            if (!long.TryParse(txtBodyId.Text.Trim(), out var maHoSo) || maHoSo <= 0)
            {
                lblWarn.Text = "Vui lòng nhập mã hồ sơ thi thể hợp lệ.";
                return;
            }
            if (cboTarget.SelectedItem is not SlotComboItem target)
            {
                lblWarn.Text = "Vui lòng chọn ngăn đích.";
                return;
            }
            if (target.Slot.ConTrong <= 0)
            {
                lblWarn.Text = $"Ngăn [{target.Slot.Khu}-{target.Slot.Tu}-{target.Slot.Ngan}] đã đầy sức chứa, không thể chuyển vào đây.";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                lblWarn.Text = "Vui lòng nhập lý do điều chuyển.";
                return;
            }

            try
            {
                btnOk.Enabled = false;
                await _storageService.MoveBodyAsync(new MoveStorageRequest
                {
                    MaHoSoThiThe = maHoSo,
                    MaViTriMoi = target.Slot.MaViTri,
                    LyDoDiChuyen = txtReason.Text.Trim()
                });
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            }
            catch (Exception ex)
            {
                lblWarn.Text = ex.Message;
                btnOk.Enabled = true;
            }
        };

        dlg.Controls.AddRange(new Control[]
        {
            new Label { Text = "Mã hồ sơ thi thể:", Left = 20, Top = 27, AutoSize = true },
            txtBodyId,
            new Label { Text = "Ngăn đích:", Left = 20, Top = 67, AutoSize = true },
            cboTarget,
            new Label { Text = "Lý do chuyển:", Left = 20, Top = 107, AutoSize = true },
            txtReason,
            lblWarn,
            btnOk,
            btnCancel
        });

        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadAllAsync();
    }

    private async Task OpenHistoryDialogAsync(long maHoSoThiThe)
    {
        try
        {
            var items = await _storageService.GetMovementHistoryAsync(maHoSoThiThe);

            using var dlg = new Form
            {
                Text = $"Lịch sử di chuyển ngăn — Hồ sơ #{maHoSoThiThe}",
                ClientSize = new Size(760, 400),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White
            };

            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                DataSource = items.Select(x => new
                {
                    ViTri = x.ViTriDayDu,
                    Vao = x.ThoiGianVao.ToString("dd/MM/yyyy HH:mm"),
                    Ra = x.ThoiGianRa?.ToString("dd/MM/yyyy HH:mm") ?? "Đang lưu giữ",
                    x.NguoiThaoTac,
                    x.LyDo,
                    TrangThai = x.LaViTriHienTai ? "Vị trí hiện tại" : "Đã chuyển đi"
                }).ToList()
            };

            dlg.Controls.Add(dgv);
            dlg.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Không thể tải lịch sử di chuyển: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static Button CreateActionButton(string text, Color bg, Color fg) => new()
    {
        Text = text,
        AutoSize = true,
        MinimumSize = new Size(120, 32),
        Padding = new Padding(10, 2, 10, 2),
        Margin = new Padding(0, 0, 8, 0),
        FlatStyle = FlatStyle.Flat,
        BackColor = bg,
        ForeColor = fg,
        Font = UITheme.FontBold(8.5f),
        Cursor = Cursors.Hand
    };

    private sealed record OccupantItem(long MaHoSoThiThe, string Display)
    {
        public override string ToString() => Display;
    }

    private sealed record SlotComboItem(StorageMapCompartmentDto Slot)
    {
        public override string ToString() => Slot.ConTrong <= 0
            ? $"Khu {Slot.Khu} - Tủ {Slot.Tu} - Ngăn {Slot.Ngan} (ĐÃ ĐẦY {Slot.DangChua}/{Slot.SucChua})"
            : $"Khu {Slot.Khu} - Tủ {Slot.Tu} - Ngăn {Slot.Ngan} (trống {Slot.ConTrong}/{Slot.SucChua})";
    }

    private sealed class StorageRowView
    {
        public int MaViTri { get; init; }
        public string Khu { get; init; } = string.Empty;
        public string Tu { get; init; } = string.Empty;
        public string Ngan { get; init; } = string.Empty;
        public string SucChuaHienThi { get; init; } = string.Empty;
        public string TrangThaiHienThi { get; init; } = string.Empty;
        public string HoSoHienThi { get; init; } = string.Empty;
        public StorageMapCompartmentDto Source { get; init; } = null!;
    }
}
