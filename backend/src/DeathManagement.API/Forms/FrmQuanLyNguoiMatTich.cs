using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Quản lý hồ sơ người mất tích tích hợp Filter Bar / Panel lọc đa tiêu chí (Task 8.8)
/// </summary>
public class FrmQuanLyNguoiMatTich : Form
{
    private readonly IMissingPersonService _service;

    // Controls của Filter Bar / Drawer
    private readonly SearchTextBox txtKeyword = new() { Width = 210, PlaceholderText = "Họ tên, nơi mất tích, thân nhân/SĐT...", MaxLength = 255 };
    private readonly TextBox txtNoiMatTich = new() { Width = 155, PlaceholderText = "Tỉnh/TP, Quận/Huyện...", MaxLength = 255 };
    private readonly ComboBox cboStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
    private readonly ComboBox cboGender = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 125 };
    private readonly DateTimePicker dtpFrom = new() { ShowCheckBox = true, Checked = false, Format = DateTimePickerFormat.Short, Width = 132 };
    private readonly DateTimePicker dtpTo = new() { ShowCheckBox = true, Checked = false, Format = DateTimePickerFormat.Short, Width = 132 };

    // Bộ lọc tuổi (Range Slider / Numeric inputs)
    private readonly CheckBox chkFilterAge = new() { Text = "Lọc tuổi:", AutoSize = true, Margin = new Padding(8, 6, 2, 0) };
    private readonly NumericUpDown numAgeMin = new() { Minimum = 0, Maximum = 120, Value = 0, Width = 55, Enabled = false };
    private readonly NumericUpDown numAgeMax = new() { Minimum = 0, Maximum = 120, Value = 100, Width = 55, Enabled = false };
    private readonly Label lblAgeDash = new() { Text = "-", AutoSize = true, Margin = new Padding(2, 6, 2, 0), Enabled = false };

    // Action Buttons
    private readonly Button btnFilter = new() { Text = "🔍 Tìm kiếm", AutoSize = true, BackColor = UITheme.Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Padding = new Padding(8, 2, 8, 2), Cursor = Cursors.Hand };
    private readonly Button btnReset = new() { Text = "🔄 Đặt lại bộ lọc", AutoSize = true, BackColor = UITheme.Soft, ForeColor = UITheme.Navy, FlatStyle = FlatStyle.Flat, Padding = new Padding(8, 2, 8, 2), Cursor = Cursors.Hand };
    private readonly Button btnViewDetail = new() { Text = "👁 Xem chi tiết", AutoSize = true, BackColor = ColorTranslator.FromHtml("#0f766e"), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Padding = new Padding(8, 2, 8, 2), Cursor = Cursors.Hand };
    private readonly Button btnCreate = new() { Text = "+ Lập hồ sơ", AutoSize = true, BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Padding = new Padding(8, 2, 8, 2), Cursor = Cursors.Hand };
    private readonly Button btnEdit = new() { Text = "✏️ Sửa / Đặc điểm", AutoSize = true, BackColor = ColorTranslator.FromHtml("#b45309"), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Padding = new Padding(8, 2, 8, 2), Cursor = Cursors.Hand };

    // Grid hiển thị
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

    // Phân trang
    private readonly Button btnPrevious = new() { Text = "◀ Trang trước", AutoSize = true, Padding = new Padding(6, 2, 6, 2) };
    private readonly Button btnNext = new() { Text = "Trang sau ▶", AutoSize = true, Padding = new Padding(6, 2, 6, 2) };
    private readonly Label lblPaging = new() { AutoSize = true, Padding = new Padding(8, 8, 8, 0), Font = UITheme.FontBold(9), ForeColor = UITheme.Navy };

    private int _currentPage = 1;
    private const int PageSize = 20;
    private int _totalRecords = 0;
    private bool _loading = false;
    private bool _reloadPending = false;
    private bool _suppressKeywordDebounce = false;
    private string _lastSearchedKeyword = string.Empty;
    private readonly System.Windows.Forms.Timer _searchDebounceTimer = new() { Interval = 300 };

    private sealed record FilterOption(string? Code, string Label)
    {
        public override string ToString() => Label;
    }

    public FrmQuanLyNguoiMatTich(IMissingPersonService? service = null)
    {
        _service = service ?? new MissingPersonService();

        Text = "Quản lý Hồ sơ Người mất tích & Bộ lọc dữ liệu";
        Size = new Size(1400, 820);
        MinimumSize = new Size(1060, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        InitFilterOptions();
        BuildLayout();
        BindEvents();
        _ = LoadDataAsync();
    }

    private void InitFilterOptions()
    {
        // 1. Trạng thái
        cboStatus.Items.Add(new FilterOption(null, "-- Tất cả trạng thái --"));
        cboStatus.Items.Add(new FilterOption(MissingPerson.StatusDangTimKiem, $"{MissingPerson.GetStatusLabel(MissingPerson.StatusDangTimKiem)} (Đang tìm)"));
        cboStatus.Items.Add(new FilterOption(MissingPerson.StatusCoHoSoNghiVan, $"{MissingPerson.GetStatusLabel(MissingPerson.StatusCoHoSoNghiVan)} (Nghi vấn)"));
        cboStatus.Items.Add(new FilterOption(MissingPerson.StatusDaTimThay, $"{MissingPerson.GetStatusLabel(MissingPerson.StatusDaTimThay)} (Đã tìm thấy)"));
        cboStatus.Items.Add(new FilterOption(MissingPerson.StatusDaDong, $"{MissingPerson.GetStatusLabel(MissingPerson.StatusDaDong)} (Đã đóng)"));
        cboStatus.SelectedIndex = 0;

        // 2. Giới tính
        cboGender.Items.AddRange(
        [
            new FilterOption(null, "-- Tất cả giới tính --"),
            new FilterOption("Nam", "Nam"),
            new FilterOption("Nu", "Nữ"),
            new FilterOption("Khac", "Khác")
        ]);
        cboGender.SelectedIndex = 0;
    }

    private void BuildLayout()
    {
        // Header Banner
        var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = UITheme.Navy };
        pnlHeader.Controls.Add(new Label
        {
            Text = "QUẢN LÝ HỒ SƠ NGƯỜI MẤT TÍCH & BỘ LỌC ĐA TIÊU CHÍ",
            UseMnemonic = false,
            Font = UITheme.FontBold(11),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(18, 10)
        });
        pnlHeader.Controls.Add(new Label
        {
            Text = "Lọc kết hợp theo Giới tính, Trạng thái, Khoảng độ tuổi, Khoảng thời gian mất tích và Địa bàn xảy ra",
            UseMnemonic = false,
            Font = UITheme.FontRegular(8.5f),
            ForeColor = UITheme.Gold,
            AutoSize = true,
            Location = new Point(18, 36)
        });

        // Filter Bar Panel (tự co giãn chiều cao & xuống dòng gọn gàng, không bị thanh cuộn ngang che chữ)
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
            new Label { Text = "Nơi mất tích:", AutoSize = true, Margin = new Padding(8, 6, 2, 0) },
            txtNoiMatTich,
            new Label { Text = "Giới tính:", AutoSize = true, Margin = new Padding(8, 6, 2, 0) },
            cboGender,
            new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(8, 6, 2, 0) },
            cboStatus
        ]);

        var row2 = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 2, 0, 4),
            Margin = new Padding(0)
        };
        row2.Controls.AddRange(
        [
            new Label { Text = "Mất tích từ:", AutoSize = true, Margin = new Padding(0, 6, 2, 0) },
            dtpFrom,
            new Label { Text = "Đến:", AutoSize = true, Margin = new Padding(6, 6, 2, 0) },
            dtpTo,
            chkFilterAge,
            numAgeMin,
            lblAgeDash,
            numAgeMax,
            new Label { Text = "tuổi", AutoSize = true, Margin = new Padding(2, 6, 12, 0) },
            btnFilter,
            btnReset
        ]);

        var row3 = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, 2, 0, 2),
            Margin = new Padding(0)
        };
        row3.Controls.AddRange(
        [
            btnViewDetail,
            btnCreate,
            btnEdit
        ]);

        pnlFilterContainer.Controls.AddRange([row3, row2, row1]);

        // Footer Pagination
        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            Padding = new Padding(12, 8, 12, 8),
            BackColor = Color.White
        };
        footer.Controls.AddRange([btnPrevious, btnNext, lblPaging]);

        // DataGridView Columns
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.RowTemplate.Height = 32;

        AddGridColumn("MaHoSoMatTich", "Mã HS", 60);
        AddGridColumn("HoTen", "Họ và tên", 140);
        AddGridColumn("GioiTinhHienThi", "Giới tính", 70);
        AddGridColumn("NgaySinhHienThi", "Ngày sinh", 90);
        AddGridColumn("TuoiHienThi", "Độ tuổi", 65);
        AddGridColumn("ThoiGianMatTichHienThi", "Thời gian mất tích", 125);
        AddGridColumn("NoiMatTich", "Nơi mất tích", 150);
        AddGridColumn("TrangThaiHienThi", "Trạng thái", 120);
        AddGridColumn("SoNguoiThan", "Thân nhân", 75);

        // Đổi màu cột Trạng thái theo nhãn nghiệp vụ
        grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            var colName = grid.Columns[e.ColumnIndex].Name;
            if (colName == "TrangThaiHienThi")
            {
                var val = e.Value?.ToString() ?? "";
                if (val.Contains("Đang tìm"))
                {
                    e.CellStyle.ForeColor = ColorTranslator.FromHtml("#1d4ed8");
                    e.CellStyle.Font = UITheme.FontBold(9f);
                }
                else if (val.Contains("nghi vấn"))
                {
                    e.CellStyle.ForeColor = ColorTranslator.FromHtml("#b45309");
                    e.CellStyle.Font = UITheme.FontBold(9f);
                }
                else if (val.Contains("tìm thấy"))
                {
                    e.CellStyle.ForeColor = ColorTranslator.FromHtml("#15803d");
                    e.CellStyle.Font = UITheme.FontBold(9f);
                }
                else if (val.Contains("đóng"))
                {
                    e.CellStyle.ForeColor = ColorTranslator.FromHtml("#6b7280");
                }
            }
        };

        Controls.Add(grid);
        Controls.Add(pnlFilterContainer);
        Controls.Add(footer);
        Controls.Add(pnlHeader);

        btnCreate.Visible = AccessControl.Can(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionCreate);
        btnEdit.Visible = AccessControl.Can(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionUpdate);
    }

    private void AddGridColumn(string propertyName, string headerText, int minWidth)
    {
        var col = new DataGridViewTextBoxColumn
        {
            Name = propertyName,
            DataPropertyName = propertyName,
            HeaderText = headerText,
            MinimumWidth = minWidth,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        grid.Columns.Add(col);
    }

    private void BindEvents()
    {
        _searchDebounceTimer.Tick += async (_, _) =>
        {
            _searchDebounceTimer.Stop();
            _currentPage = 1;
            await LoadDataAsync();
        };

        txtKeyword.SearchInputChanged += (_, _) =>
        {
            if (_suppressKeywordDebounce) return;
            var liveKw = txtKeyword.EffectiveText.Trim();
            if (liveKw == _lastSearchedKeyword && !_searchDebounceTimer.Enabled)
                return;
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Start();
        };

        txtKeyword.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _searchDebounceTimer.Stop();
                _currentPage = 1;
                await LoadDataAsync();
            }
        };

        chkFilterAge.CheckedChanged += (_, _) =>
        {
            var en = chkFilterAge.Checked;
            numAgeMin.Enabled = en;
            numAgeMax.Enabled = en;
            lblAgeDash.Enabled = en;
        };

        btnFilter.Click += async (_, _) =>
        {
            _searchDebounceTimer.Stop();
            _currentPage = 1;
            await LoadDataAsync();
        };

        btnReset.Click += async (_, _) =>
        {
            _searchDebounceTimer.Stop();
            ResetFilters();
            _currentPage = 1;
            await LoadDataAsync();
        };

        FormClosed += (_, _) => _searchDebounceTimer.Dispose();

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
            var maxPage = (int)Math.Ceiling((double)_totalRecords / PageSize);
            if (_currentPage < maxPage)
            {
                _currentPage++;
                await LoadDataAsync();
            }
        };

        btnViewDetail.Click += (_, _) => OpenSelectedDetail();
        btnCreate.Click += async (_, _) => await OpenCreateOrEditAsync(null);
        btnEdit.Click += async (_, _) => await OpenSelectedEditAsync();
        grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) OpenSelectedDetail();
        };
    }

    private async Task OpenSelectedEditAsync()
    {
        if (grid.CurrentRow == null)
        {
            MessageBox.Show("Vui lòng chọn một hồ sơ người mất tích để chỉnh sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var cellValue = grid.CurrentRow.Cells["MaHoSoMatTich"]?.Value;
        if (cellValue == null || !long.TryParse(cellValue.ToString(), out var maHoSoMatTich) || maHoSoMatTich <= 0)
            return;

        await OpenCreateOrEditAsync(maHoSoMatTich);
    }

    private async Task OpenCreateOrEditAsync(long? maHoSoMatTich)
    {
        using var frm = new FrmThemSuaNguoiMatTich(maHoSoMatTich, _service);
        if (frm.ShowDialog(this) == DialogResult.OK)
        {
            await LoadDataAsync();
        }
    }

    private void OpenSelectedDetail()
    {
        if (grid.CurrentRow == null)
        {
            MessageBox.Show("Vui lòng chọn một hồ sơ người mất tích để xem chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var cellValue = grid.CurrentRow.Cells["MaHoSoMatTich"]?.Value;
        if (cellValue == null || !long.TryParse(cellValue.ToString(), out var maHoSoMatTich) || maHoSoMatTich <= 0)
            return;

        using var frm = new FrmChiTietNguoiMatTich(maHoSoMatTich);
        frm.ShowDialog(this);
    }

    private void ResetFilters()
    {
        _suppressKeywordDebounce = true;
        try
        {
            txtKeyword.ClearImeComposition();
            txtKeyword.Text = string.Empty;
            _lastSearchedKeyword = string.Empty;
        }
        finally
        {
            _suppressKeywordDebounce = false;
        }
        txtNoiMatTich.Text = string.Empty;
        cboGender.SelectedIndex = 0;
        cboStatus.SelectedIndex = 0;
        dtpFrom.Checked = false;
        dtpTo.Checked = false;
        chkFilterAge.Checked = false;
        numAgeMin.Value = 0;
        numAgeMax.Value = 100;
    }

    private async Task LoadDataAsync()
    {
        if (_loading)
        {
            _reloadPending = true;
            return;
        }
        _loading = true;
        btnFilter.Enabled = btnReset.Enabled = false;

        try
        {
            var genderOpt = cboGender.SelectedItem as FilterOption;
            var statusOpt = cboStatus.SelectedItem as FilterOption;

            var liveKeyword = txtKeyword.EffectiveText.Trim();
            _lastSearchedKeyword = liveKeyword;

            var filter = new MissingPersonFilterRequest
            {
                Keyword = string.IsNullOrWhiteSpace(liveKeyword) ? null : liveKeyword,
                NoiMatTich = string.IsNullOrWhiteSpace(txtNoiMatTich.Text) ? null : txtNoiMatTich.Text.Trim(),
                GioiTinh = genderOpt?.Code,
                TrangThai = statusOpt?.Code,
                TuNgay = dtpFrom.Checked ? dtpFrom.Value.Date : null,
                DenNgay = dtpTo.Checked ? dtpTo.Value.Date.AddDays(1).AddTicks(-1) : null,
                TuTuoi = chkFilterAge.Checked ? (int)numAgeMin.Value : null,
                DenTuoi = chkFilterAge.Checked ? (int)numAgeMax.Value : null,
                Page = _currentPage,
                PageSize = PageSize
            };

            var (items, total) = await _service.FilterAsync(filter);
            if (IsDisposed) return;

            _totalRecords = total;

            var displayList = items.Select(x =>
            {
                var age = x.NgaySinh.HasValue
                    ? (int?)((DateTime.UtcNow - x.NgaySinh.Value).TotalDays / 365.25)
                    : null;

                return new
                {
                    x.MaHoSoMatTich,
                    x.HoTen,
                    GioiTinhHienThi = x.GioiTinh switch { "Nam" => "Nam", "Nu" => "Nữ", "Khac" => "Khác", _ => x.GioiTinh ?? "-" },
                    NgaySinhHienThi = x.NgaySinh.HasValue ? x.NgaySinh.Value.ToString("dd/MM/yyyy") : "-",
                    TuoiHienThi = age.HasValue ? $"{age.Value} tuổi" : "-",
                    ThoiGianMatTichHienThi = x.ThoiGianMatTich.HasValue ? x.ThoiGianMatTich.Value.ToString("dd/MM/yyyy HH:mm") : "-",
                    NoiMatTich = x.NoiMatTich ?? "-",
                    TrangThaiHienThi = x.NhanTrangThai,
                    SoNguoiThan = $"{x.NguoiThans.Count} người"
                };
            }).ToList();

            grid.DataSource = displayList;

            var totalPages = (int)Math.Ceiling((double)_totalRecords / PageSize);
            if (totalPages == 0) totalPages = 1;

            lblPaging.Text = $"Trang {_currentPage} / {totalPages} (Tổng số: {_totalRecords} hồ sơ)";
            btnPrevious.Enabled = _currentPage > 1;
            btnNext.Enabled = _currentPage < totalPages;
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show($"Lỗi tải dữ liệu người mất tích: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _loading = false;
            if (!IsDisposed)
                btnFilter.Enabled = btnReset.Enabled = true;

            if (_reloadPending && !IsDisposed)
            {
                _reloadPending = false;
                await LoadDataAsync();
            }
        }
    }

    /// <summary>
    /// TextBox hỗ trợ đọc chuỗi đang gõ trong IME tiếng Việt (Windows Telex/VNI)
    /// để debounce tìm kiếm chạy ngay mà không cần đợi bấm dấu cách hoặc click ra ngoài.
    /// </summary>
    private sealed class SearchTextBox : TextBox
    {
        private const int WM_IME_COMPOSITION = 0x010F;
        private const int WM_IME_ENDCOMPOSITION = 0x010E;
        private const int GCS_COMPSTR = 0x0008;
        private const int GCS_RESULTSTR = 0x0800;

        [System.Runtime.InteropServices.DllImport("imm32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr ImmGetContext(IntPtr hWnd);

        [System.Runtime.InteropServices.DllImport("imm32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern int ImmGetCompositionString(IntPtr hIMC, int dwIndex, byte[]? lpBuf, int dwBufLen);

        [System.Runtime.InteropServices.DllImport("imm32.dll")]
        private static extern bool ImmReleaseContext(IntPtr hWnd, IntPtr hIMC);

        private string _imeComposition = string.Empty;
        private int _imeInsertPos;

        public event EventHandler? SearchInputChanged;

        public string EffectiveText
        {
            get
            {
                var committed = base.Text ?? string.Empty;
                if (string.IsNullOrEmpty(_imeComposition))
                    return committed;

                var pos = Math.Clamp(_imeInsertPos, 0, committed.Length);
                return committed.Insert(pos, _imeComposition);
            }
        }

        public void ClearImeComposition()
        {
            _imeComposition = string.Empty;
            _imeInsertPos = 0;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            _imeComposition = string.Empty;
            base.OnTextChanged(e);
            SearchInputChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_IME_COMPOSITION)
            {
                var prevText = base.Text;
                base.WndProc(ref m);

                var flags = m.LParam.ToInt64();
                if ((flags & GCS_COMPSTR) != 0 && base.Text == prevText)
                {
                    var comp = ReadCompositionString();
                    if (_imeComposition != comp)
                    {
                        _imeComposition = comp;
                        _imeInsertPos = Math.Clamp(SelectionStart, 0, base.Text.Length);
                        SearchInputChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
                else if ((flags & GCS_RESULTSTR) != 0)
                {
                    _imeComposition = string.Empty;
                }
                return;
            }

            if (m.Msg == WM_IME_ENDCOMPOSITION)
            {
                var hadComposition = !string.IsNullOrEmpty(_imeComposition);
                _imeComposition = string.Empty;
                base.WndProc(ref m);
                if (hadComposition)
                    SearchInputChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            base.WndProc(ref m);
        }

        private string ReadCompositionString()
        {
            if (!IsHandleCreated) return string.Empty;
            var hImc = IntPtr.Zero;
            try
            {
                hImc = ImmGetContext(Handle);
                if (hImc == IntPtr.Zero) return string.Empty;

                var byteLen = ImmGetCompositionString(hImc, GCS_COMPSTR, null, 0);
                if (byteLen <= 0) return string.Empty;

                var buffer = new byte[byteLen];
                var read = ImmGetCompositionString(hImc, GCS_COMPSTR, buffer, byteLen);
                if (read <= 0) return string.Empty;

                return System.Text.Encoding.Unicode.GetString(buffer, 0, Math.Min(read, buffer.Length));
            }
            catch
            {
                return string.Empty;
            }
            finally
            {
                if (hImc != IntPtr.Zero)
                    ImmReleaseContext(Handle, hImc);
            }
        }
    }
}
