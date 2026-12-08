using DeathManagement.API.DTOs.TinBao;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Danh sách tin báo cho cán bộ (Task 10.6):
/// Lọc theo Loại tin báo, Nguồn tin, Mức độ ưu tiên, Trạng thái xử lý; tìm kiếm theo MaTin hoặc Tiêu đề.
/// </summary>
public class FrmDanhSachTinBao : Form
{
    private readonly ImeSearchTextBox txtKeyword = new() { Width = 220, PlaceholderText = "Mã tin (TB...) hoặc tiêu đề...", MaxLength = 200 };
    private readonly ComboBox cboLoaiTinBao = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 175 };
    private readonly ComboBox cboNguonTin = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly ComboBox cboUuTien = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 145 };
    private readonly ComboBox cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 165 };

    private readonly Button btnSearch = new() { Text = "🔍 Tìm kiếm", AutoSize = true, BackColor = UITheme.Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Padding = new Padding(8, 2, 8, 2), Cursor = Cursors.Hand };
    private readonly Button btnReset = new() { Text = "🔄 Đặt lại", AutoSize = true, BackColor = UITheme.Soft, ForeColor = UITheme.Navy, FlatStyle = FlatStyle.Flat, Padding = new Padding(8, 2, 8, 2), Cursor = Cursors.Hand };
    private readonly Button btnCreate = new() { Text = "+ Thêm tin báo", AutoSize = true, BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Padding = new Padding(8, 2, 8, 2), Cursor = Cursors.Hand };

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

    private readonly Button btnPrevious = new() { Text = "◀ Trang trước", AutoSize = true, Padding = new Padding(6, 2, 6, 2) };
    private readonly Button btnNext = new() { Text = "Trang sau ▶", AutoSize = true, Padding = new Padding(6, 2, 6, 2) };
    private readonly Label lblPaging = new() { AutoSize = true, Padding = new Padding(8, 8, 8, 0), Font = UITheme.FontBold(9), ForeColor = UITheme.Navy };

    private readonly System.Windows.Forms.Timer _debounceTimer = new() { Interval = 300 };
    private int _currentPage = 1;
    private const int PageSize = 20;
    private int _totalRecords;
    private bool _loading;
    private bool _reloadPending;
    private bool _suppressEvents;
    private string _lastSearchedKeyword = string.Empty;

    private sealed record FilterOption(string? Code, string Label)
    {
        public override string ToString() => Label;
    }

    private sealed record TypeOption(int? Id, string Label)
    {
        public override string ToString() => Label;
    }

    public FrmDanhSachTinBao()
    {
        Text = "Danh sách tin báo sự việc";
        Size = new Size(1360, 780);
        MinimumSize = new Size(1000, 580);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        InitFilterOptions();
        BuildLayout();
        BindEvents();
        _ = InitAsync();
    }

    private void InitFilterOptions()
    {
        _suppressEvents = true;
        try
        {
            cboLoaiTinBao.Items.Add(new TypeOption(null, "-- Tất cả loại tin --"));
            cboLoaiTinBao.SelectedIndex = 0;

            cboNguonTin.Items.AddRange(
            [
                new FilterOption(null, "-- Tất cả nguồn --"),
                new FilterOption("NguoiDan", "Người dân"),
                new FilterOption("CanBo", "Cán bộ")
            ]);
            cboNguonTin.SelectedIndex = 0;

            cboUuTien.Items.AddRange(
            [
                new FilterOption(null, "-- Tất cả ưu tiên --"),
                new FilterOption("KhanCap", "Khẩn cấp"),
                new FilterOption("Cao", "Cao"),
                new FilterOption("BinhThuong", "Bình thường"),
                new FilterOption("Thap", "Thấp")
            ]);
            cboUuTien.SelectedIndex = 0;

            cboTrangThai.Items.AddRange(
            [
                new FilterOption(null, "-- Tất cả trạng thái --"),
                new FilterOption("MoiTiepNhan", "Mới tiếp nhận"),
                new FilterOption("DaTiepNhan", "Đã tiếp nhận"),
                new FilterOption("YeuCauBoSung", "Yêu cầu bổ sung"),
                new FilterOption("TuChoi", "Từ chối"),
                new FilterOption("DangXacMinh", "Đang xác minh"),
                new FilterOption("DaXuLy", "Đã xử lý")
            ]);
            cboTrangThai.SelectedIndex = 0;
        }
        finally
        {
            _suppressEvents = false;
        }
    }

    private void BuildLayout()
    {
        var isOwnOnly = AccessControl.ScopeOf(ResourceIncident, ActionView) == ScopeOwn;

        var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = UITheme.Navy };
        pnlHeader.Controls.Add(new Label
        {
            Text = isOwnOnly ? "DANH SÁCH TIN BÁO CỦA TÔI" : "DANH SÁCH & TRA CỨU TIN BÁO SỰ VIỆC",
            UseMnemonic = false,
            Font = UITheme.FontBold(11),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(18, 10)
        });
        pnlHeader.Controls.Add(new Label
        {
            Text = "Lọc theo Loại tin báo, Nguồn tin, Mức độ ưu tiên, Trạng thái xử lý và tìm kiếm theo Mã tin / Tiêu đề",
            UseMnemonic = false,
            Font = UITheme.FontRegular(8.5f),
            ForeColor = UITheme.Gold,
            AutoSize = true,
            Location = new Point(18, 36)
        });

        var pnlFilterContainer = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White,
            Padding = new Padding(12, 8, 12, 8)
        };

        var row1 = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 2, 0, 4),
            Margin = new Padding(0)
        };
        row1.Controls.AddRange(
        [
            new Label { Text = "Tìm kiếm:", AutoSize = true, Margin = new Padding(0, 6, 2, 0) },
            txtKeyword,
            new Label { Text = "Loại tin:", AutoSize = true, Margin = new Padding(8, 6, 2, 0) },
            cboLoaiTinBao,
            new Label { Text = "Nguồn tin:", AutoSize = true, Margin = new Padding(8, 6, 2, 0) },
            cboNguonTin,
            new Label { Text = "Ưu tiên:", AutoSize = true, Margin = new Padding(8, 6, 2, 0) },
            cboUuTien,
            new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(8, 6, 2, 0) },
            cboTrangThai
        ]);

        var row2 = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 2, 0, 2),
            Margin = new Padding(0)
        };
        btnCreate.Visible = AccessControl.Can(ResourceIncident, ActionCreate);
        row2.Controls.AddRange([btnSearch, btnReset, btnCreate]);

        pnlFilterContainer.Controls.AddRange([row2, row1]);

        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            Padding = new Padding(12, 8, 12, 8),
            BackColor = Color.White
        };
        footer.Controls.AddRange([btnPrevious, btnNext, lblPaging]);

        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.RowTemplate.Height = 32;

        AddColumn("MaTin", "Mã tin", 80);
        AddColumn("TenLoaiTinBao", "Loại tin báo", 125);
        AddColumn("TieuDe", "Tiêu đề", 180);
        AddColumn("NhanNguonTin", "Nguồn tin", 85);
        AddColumn("HoTenNguoiBao", "Người báo", 110);
        AddColumn("DiaDiem", "Địa điểm", 150);
        AddColumn("ThoiGianXayRaHienThi", "Thời gian xảy ra", 115);
        AddColumn("NhanMucDoUuTien", "Ưu tiên", 90);
        AddColumn("NhanTrangThai", "Trạng thái", 115);

        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            var colName = grid.Columns[e.ColumnIndex].Name;
            var val = e.Value?.ToString() ?? string.Empty;

            if (colName == "NhanMucDoUuTien")
            {
                e.CellStyle!.Font = UITheme.FontBold(8.5f);
                e.CellStyle.ForeColor = val switch
                {
                    "Khẩn cấp" => ColorTranslator.FromHtml("#b91c1c"),
                    "Cao"      => ColorTranslator.FromHtml("#b45309"),
                    "Thấp"     => ColorTranslator.FromHtml("#64748b"),
                    _          => ColorTranslator.FromHtml("#1d4ed8")
                };
            }
            else if (colName == "NhanTrangThai")
            {
                e.CellStyle!.Font = UITheme.FontBold(8.5f);
                e.CellStyle.ForeColor = val switch
                {
                    "Đã xử lý"        => ColorTranslator.FromHtml("#15803d"),
                    "Đang xác minh"   => ColorTranslator.FromHtml("#b45309"),
                    "Yêu cầu bổ sung" => ColorTranslator.FromHtml("#c2410c"),
                    "Từ chối"         => ColorTranslator.FromHtml("#b91c1c"),
                    _                 => ColorTranslator.FromHtml("#1d4ed8")
                };
            }
        };

        Controls.Add(grid);
        Controls.Add(pnlFilterContainer);
        Controls.Add(footer);
        Controls.Add(pnlHeader);
    }

    private void AddColumn(string propName, string header, int minWidth)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = propName,
            DataPropertyName = propName,
            HeaderText = header,
            MinimumWidth = minWidth,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    private void BindEvents()
    {
        _debounceTimer.Tick += async (_, _) =>
        {
            _debounceTimer.Stop();
            _currentPage = 1;
            await LoadDataAsync();
        };

        txtKeyword.SearchInputChanged += (_, _) =>
        {
            if (_suppressEvents) return;
            var liveKw = txtKeyword.EffectiveText.Trim();
            if (liveKw == _lastSearchedKeyword && !_debounceTimer.Enabled)
                return;
            _debounceTimer.Stop();
            _debounceTimer.Start();
        };

        txtKeyword.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _debounceTimer.Stop();
                _currentPage = 1;
                await LoadDataAsync();
            }
        };

        EventHandler onFilterChanged = async (_, _) =>
        {
            if (_suppressEvents) return;
            _currentPage = 1;
            await LoadDataAsync();
        };

        cboLoaiTinBao.SelectedIndexChanged += onFilterChanged;
        cboNguonTin.SelectedIndexChanged += onFilterChanged;
        cboUuTien.SelectedIndexChanged += onFilterChanged;
        cboTrangThai.SelectedIndexChanged += onFilterChanged;

        btnSearch.Click += async (_, _) =>
        {
            _debounceTimer.Stop();
            _currentPage = 1;
            await LoadDataAsync();
        };

        btnReset.Click += async (_, _) =>
        {
            _debounceTimer.Stop();
            ResetFilters();
            _currentPage = 1;
            await LoadDataAsync();
        };

        btnCreate.Click += async (_, _) =>
        {
            if (!PermissionUi.Check(this, ResourceIncident, ActionCreate)) return;
            using var frm = new FrmTiepNhanTinBao();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                _currentPage = 1;
                await LoadDataAsync();
            }
        };

        btnPrevious.Click += async (_, _) =>
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                await LoadDataAsync();
            }
        };

        btnNext.Click += async (_, _) =>
        {
            var maxPage = Math.Max(1, (int)Math.Ceiling((double)_totalRecords / PageSize));
            if (_currentPage < maxPage)
            {
                _currentPage++;
                await LoadDataAsync();
            }
        };

        grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex < 0) return;
            if (grid.Rows[e.RowIndex].DataBoundItem is IncidentListItemDto item)
            {
                using var frm = new FrmChiTietTinBao(item.MaTinBao);
                frm.ShowDialog(this);
                if (frm.HasChanges) await LoadDataAsync();
            }
        };

        FormClosed += (_, _) => _debounceTimer.Dispose();
    }

    private void ResetFilters()
    {
        _suppressEvents = true;
        try
        {
            txtKeyword.ClearImeComposition();
            txtKeyword.Text = string.Empty;
            _lastSearchedKeyword = string.Empty;
            cboLoaiTinBao.SelectedIndex = 0;
            cboNguonTin.SelectedIndex = 0;
            cboUuTien.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
        }
        finally
        {
            _suppressEvents = false;
        }
    }

    private async Task InitAsync()
    {
        try
        {
            await using var db = Program.NewDb();
            var types = await new TinBaoService(db).LayLoaiTinBaoAsync();
            if (IsDisposed) return;

            _suppressEvents = true;
            try
            {
                foreach (var t in types)
                    cboLoaiTinBao.Items.Add(new TypeOption(t.MaLoaiTinBao, t.TenLoaiTinBao));
            }
            finally
            {
                _suppressEvents = false;
            }
        }
        catch
        {
            // Giữ tùy chọn mặc định nếu chưa tải được danh mục loại tin
        }

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (_loading)
        {
            _reloadPending = true;
            return;
        }

        _loading = true;
        btnSearch.Enabled = btnReset.Enabled = false;

        try
        {
            var typeOpt = cboLoaiTinBao.SelectedItem as TypeOption;
            var sourceOpt = cboNguonTin.SelectedItem as FilterOption;
            var prioOpt = cboUuTien.SelectedItem as FilterOption;
            var statusOpt = cboTrangThai.SelectedItem as FilterOption;

            var liveKeyword = txtKeyword.EffectiveText.Trim();
            _lastSearchedKeyword = liveKeyword;

            var filter = new IncidentFilterRequest
            {
                Keyword = string.IsNullOrWhiteSpace(liveKeyword) ? null : liveKeyword,
                MaLoaiTinBao = typeOpt?.Id,
                NguonTin = sourceOpt?.Code,
                MucDoUuTien = prioOpt?.Code,
                TrangThai = statusOpt?.Code,
                Page = _currentPage,
                PageSize = PageSize
            };

            await using var db = Program.NewDb();
            var result = await new TinBaoService(db).LayDanhSachTinBaoAsync(filter);
            if (IsDisposed) return;

            _totalRecords = result.TotalCount;

            grid.DataSource = result.Items.Select(x => new
            {
                x.MaTin,
                x.TenLoaiTinBao,
                x.TieuDe,
                x.NhanNguonTin,
                HoTenNguoiBao = string.IsNullOrWhiteSpace(x.HoTenNguoiBao) ? "Ẩn danh" : x.HoTenNguoiBao,
                x.DiaDiem,
                ThoiGianXayRaHienThi = x.ThoiGianXayRa.ToString("dd/MM/yyyy HH:mm"),
                x.NhanMucDoUuTien,
                x.NhanTrangThai
            }).ToList();

            var totalPages = Math.Max(1, result.TotalPages);
            lblPaging.Text = $"Trang {_currentPage} / {totalPages} (Tổng số: {_totalRecords} tin báo)";
            btnPrevious.Enabled = _currentPage > 1;
            btnNext.Enabled = _currentPage < totalPages;
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show(this, $"Lỗi tải danh sách tin báo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _loading = false;
            if (!IsDisposed)
                btnSearch.Enabled = btnReset.Enabled = true;

            if (_reloadPending && !IsDisposed)
            {
                _reloadPending = false;
                await LoadDataAsync();
            }
        }
    }
}
