using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Quản lý hồ sơ người mất tích tích hợp Filter Bar / Panel lọc đa tiêu chí (Task 8.8)
/// </summary>
public partial class FrmQuanLyNguoiMatTich : Form
{
    private readonly IMissingPersonService _service;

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

        InitializeComponent();
        FormUi.Configure(this);
        btnPrevious.AccessibleDescription = "Bạn đang ở trang đầu hoặc đang tải dữ liệu.";
        btnNext.AccessibleDescription = "Không còn trang tiếp theo hoặc đang tải dữ liệu.";
        InitFilterOptions();
        BuildLayout();
        BindEvents();
        Load += async (_, _) => await LoadDataAsync();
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
        grid.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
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

        btnCreate.Visible = AccessControl.Can(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionCreate);
        btnEdit.Visible = AccessControl.Can(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionUpdate);
        btnDoiSanhNguoiLa.Click += async (_, _) => await CompareStrangerPhotoAsync();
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

    private async Task CompareStrangerPhotoAsync()
    {
        if (grid.CurrentRow == null)
        {
            MessageBox.Show(this, "Vui lòng chọn một hồ sơ người mất tích cần đối sánh.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var cellValue = grid.CurrentRow.Cells["MaHoSoMatTich"]?.Value;
        if (cellValue == null || !long.TryParse(cellValue.ToString(), out var maHoSoMatTich) || maHoSoMatTich <= 0)
            return;

        using var ofd = new OpenFileDialog
        {
            Title = "Chọn ảnh người lạ cần đối sánh",
            Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp"
        };
        if (ofd.ShowDialog(this) != DialogResult.OK)
            return;

        btnDoiSanhNguoiLa.Enabled = false;
        try
        {
            using var db = Program.NewDb();
            var portrait = await db.Images.AsNoTracking()
                .Where(x => x.MaHoSoMatTich == maHoSoMatTich)
                .OrderByDescending(x => x.ThoiGianTaiLen)
                .FirstOrDefaultAsync();

            if (portrait == null)
            {
                MessageBox.Show(this, "Hồ sơ người mất tích này chưa có ảnh chân dung để đối sánh.", "Thiếu ảnh hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var imgSvc = new ImageService(db);
            var targetPath = imgSvc.LayDuongDanVatLy(portrait.DuongDan);
            if (!File.Exists(targetPath))
            {
                MessageBox.Show(this, "Không tìm thấy tệp ảnh chân dung của hồ sơ trên hệ thống lưu trữ.", "Lỗi tệp ảnh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var strangerBytes = await File.ReadAllBytesAsync(ofd.FileName);
            var targetBytes = await File.ReadAllBytesAsync(targetPath);
            var result = await AiResultClient.CompareFacesAsync(
                strangerBytes, Path.GetFileName(ofd.FileName),
                targetBytes, Path.GetFileName(targetPath));

            var icon = result.IsMatch ? MessageBoxIcon.Information : MessageBoxIcon.None;
            var status = result.IsMatch ? "CÓ KHẢ NĂNG TRÙNG KHỚP" : "CHƯA KHỚP";
            MessageBox.Show(this,
                $"Kết quả đối sánh AI ({result.AdvisoryLabel}):\n" +
                $"• Đánh giá: {status}\n" +
                $"• Độ tương đồng: {result.SimilarityScore:0.0}%\n" +
                $"• Độ tin cậy: {result.Confidence:0.0}%\n\n" +
                $"{result.Disclaimer}",
                "Kết quả đối sánh ảnh người lạ", MessageBoxButtons.OK, icon);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Không thể đối sánh ảnh: {ex.Message}", "Lỗi đối sánh AI", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnDoiSanhNguoiLa.Enabled = true;
        }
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
}
