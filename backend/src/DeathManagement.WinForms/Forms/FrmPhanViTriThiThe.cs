using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Hộp thoại Chọn ngăn lưu trữ và phân vị trí cho hồ sơ thi thể (Task 7.4 — QLTT-70).
/// Gọi StorageService.AssignStorageLocationAsync -> sp_XepViTri(@MaHoSoThiThe, @MaViTri, @MaTaiKhoan).
/// Khi thành công, trigger trg_LichSuLuuTru_KiemTra tự động đổi trạng thái MoiTiepNhan -> DangLuuGiu.
/// </summary>
public partial class FrmPhanViTriThiThe : Form
{
    private readonly long _maHoSoThiThe;
    private readonly string? _trangThaiHienTai;
    private readonly string? _viTriHienTai;
    private readonly IStorageService _storageService;

    private List<AvailableStorageLocationDto> _allAvailable = new();
    private bool _loading;

    public AssignStorageLocationResultDto? Result { get; private set; }

    public FrmPhanViTriThiThe(
        long maHoSoThiThe,
        string? trangThaiHienTai = null,
        string? viTriHienTai = null,
        IStorageService? storageService = null)
    {
        _maHoSoThiThe = maHoSoThiThe;
        _trangThaiHienTai = trangThaiHienTai;
        _viTriHienTai = viTriHienTai;
        _storageService = storageService ?? new StorageService();

        InitializeComponent();
        FormUi.Configure(this);
        btnXacNhan.AccessibleDescription = "Chọn ngăn còn chỗ. Cần quyền cập nhật kho và hồ sơ chưa bàn giao hoặc đóng.";
        InitializeLayout();
        BindHeaderInfo();

        cboKhu.SelectedIndexChanged += (_, _) =>
        {
            RefreshTuFilterOptions();
            ApplyLocalFilter();
        };
        cboTu.SelectedIndexChanged += (_, _) => ApplyLocalFilter();
        btnLamMoi.Click += async (_, _) => await LoadAvailableSlotsAsync();
        dgvSlots.SelectionChanged += (_, _) => UpdateSelectedSlotPreview();
        dgvSlots.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && btnXacNhan.Enabled)
                await ConfirmAssignmentAsync();
        };
        btnXacNhan.Click += async (_, _) => await ConfirmAssignmentAsync();
        btnHuy.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Shown += async (_, _) => await LoadAvailableSlotsAsync();
    }

    private void InitializeLayout()
    {
        Text = $"Phân vị trí ngăn lưu trữ — Hồ sơ #{_maHoSoThiThe}";

        dgvSlots.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        dgvSlots.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvSlots.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        dgvSlots.RowTemplate.Height = 32;

        dgvSlots.Columns.AddRange(
        [
            MakeCol(nameof(AvailableStorageLocationDto.MaViTri), "Mã vị trí", 60),
            MakeCol(nameof(AvailableStorageLocationDto.Khu), "Khu", 75),
            MakeCol(nameof(AvailableStorageLocationDto.Tu), "Tủ", 85),
            MakeCol(nameof(AvailableStorageLocationDto.Ngan), "Ngăn", 85),
            MakeCol(nameof(AvailableStorageLocationDto.SucChuaHienThi), "Đang chứa / Sức chứa", 105),
            MakeCol(nameof(AvailableStorageLocationDto.ConTrong), "Chỗ còn trống", 80),
            MakeCol(nameof(AvailableStorageLocationDto.NhanTrangThai), "Tình trạng", 95)
        ]);
        dgvSlots.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvSlots.Columns[e.ColumnIndex].Name == nameof(AvailableStorageLocationDto.NhanTrangThai) &&
                dgvSlots.Rows[e.RowIndex].DataBoundItem is AvailableStorageLocationDto item)
            {
                e.CellStyle!.BackColor = item.ConTrong > 0
                    ? ColorTranslator.FromHtml("#D4EFDF")
                    : ColorTranslator.FromHtml("#FADBD8");
                e.CellStyle.ForeColor = item.ConTrong > 0
                    ? ColorTranslator.FromHtml("#145A32")
                    : ColorTranslator.FromHtml("#922B21");
                e.CellStyle.Font = UITheme.FontBold(8.5f);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        };
    }

    private void BindHeaderInfo()
    {
        lblBodyTitle.Text = $"HỒ SƠ THI THỂ #{_maHoSoThiThe}";

        var statusCode = string.IsNullOrWhiteSpace(_trangThaiHienTai) ? Body.StatusMoiTiepNhan : _trangThaiHienTai;
        lblBodyStatus.Text = Body.GetStatusLabel(statusCode).ToUpperInvariant();
        lblBodyStatus.BackColor = ColorTranslator.FromHtml(Body.GetStatusColorHex(statusCode));
        lblBodyStatus.ForeColor = ColorTranslator.FromHtml(Body.GetStatusTextColorHex(statusCode));

        var slotText = string.IsNullOrWhiteSpace(_viTriHienTai) ? "Chưa xếp vào ngăn lưu trữ" : _viTriHienTai;
        lblCurrentSlot.Text = $"📍 Vị trí hiện tại: {slotText}";

        if (statusCode is Body.StatusDaBanGiao or Body.StatusDongHoSo)
        {
            lblHint.Text = $"⛔ Hồ sơ đang ở trạng thái '{Body.GetStatusLabel(statusCode)}', không thể phân vị trí lưu trữ.";
            lblHint.ForeColor = UITheme.Red;
            btnXacNhan.Enabled = false;
        }
        else if (statusCode == Body.StatusMoiTiepNhan)
        {
            lblHint.Text = "ℹ Khi xác nhận xếp ngăn, hệ thống sẽ tự động đổi trạng thái hồ sơ từ 'Mới tiếp nhận' sang 'Đang lưu giữ'.";
            lblHint.ForeColor = UITheme.Blue;
        }
        else
        {
            lblHint.Text = "ℹ Chọn ngăn trống khác để gán hoặc điều chuyển vị trí lưu trữ cho hồ sơ thi thể này.";
            lblHint.ForeColor = UITheme.Muted;
        }
    }

    private async Task LoadAvailableSlotsAsync()
    {
        if (_loading) return;
        _loading = true;
        btnLamMoi.Enabled = false;
        btnXacNhan.Enabled = false;
        lblMessage.Text = "⏳ Đang tải danh sách ngăn lưu trữ còn chỗ trống...";
        lblMessage.ForeColor = UITheme.Blue;

        try
        {
            _allAvailable = await _storageService.GetAvailableLocationsForAssignmentAsync();
            if (IsDisposed) return;

            var selectedKhu = cboKhu.SelectedItem?.ToString();
            cboKhu.Items.Clear();
            cboKhu.Items.Add("-- Tất cả Khu --");
            foreach (var k in _allAvailable.Select(x => x.Khu).Distinct().OrderBy(x => x))
                cboKhu.Items.Add(k);

            if (!string.IsNullOrEmpty(selectedKhu) && cboKhu.Items.Contains(selectedKhu))
                cboKhu.SelectedItem = selectedKhu;
            else
                cboKhu.SelectedIndex = 0;

            RefreshTuFilterOptions();
            ApplyLocalFilter();

            lblMessage.Text = _allAvailable.Count == 0
                ? "⚠ Hiện không còn ngăn lưu trữ nào trống trong kho lạnh."
                : $"✅ Tìm thấy {_allAvailable.Count} ngăn lưu trữ còn chỗ trống.";
            lblMessage.ForeColor = _allAvailable.Count == 0 ? UITheme.Red : UITheme.Green;
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            _allAvailable = new List<AvailableStorageLocationDto>();
            dgvSlots.DataSource = null;
            lblMessage.Text = "⛔ " + ex.Message;
            lblMessage.ForeColor = UITheme.Red;
        }
        finally
        {
            _loading = false;
            if (!IsDisposed)
            {
                btnLamMoi.Enabled = true;
                UpdateSelectedSlotPreview();
            }
        }
    }

    private void RefreshTuFilterOptions()
    {
        var selectedKhu = cboKhu.SelectedIndex > 0 ? cboKhu.SelectedItem?.ToString() : null;
        var currentTu = cboTu.SelectedItem?.ToString();

        var filtered = string.IsNullOrEmpty(selectedKhu)
            ? _allAvailable
            : _allAvailable.Where(x => x.Khu == selectedKhu).ToList();

        cboTu.Items.Clear();
        cboTu.Items.Add("-- Tất cả Tủ --");
        foreach (var t in filtered.Select(x => x.Tu).Distinct().OrderBy(x => x))
            cboTu.Items.Add(t);

        if (!string.IsNullOrEmpty(currentTu) && cboTu.Items.Contains(currentTu))
            cboTu.SelectedItem = currentTu;
        else
            cboTu.SelectedIndex = 0;
    }

    private void ApplyLocalFilter()
    {
        var selectedKhu = cboKhu.SelectedIndex > 0 ? cboKhu.SelectedItem?.ToString() : null;
        var selectedTu = cboTu.SelectedIndex > 0 ? cboTu.SelectedItem?.ToString() : null;

        IEnumerable<AvailableStorageLocationDto> query = _allAvailable;
        if (!string.IsNullOrEmpty(selectedKhu))
            query = query.Where(x => x.Khu == selectedKhu);
        if (!string.IsNullOrEmpty(selectedTu))
            query = query.Where(x => x.Tu == selectedTu);

        dgvSlots.DataSource = query.ToList();
        UpdateSelectedSlotPreview();
    }

    private void UpdateSelectedSlotPreview()
    {
        var blockedStatus = _trangThaiHienTai is Body.StatusDaBanGiao or Body.StatusDongHoSo;
        var hasPerm = AccessControl.Can(ResourceStorage, ActionUpdate);

        if (dgvSlots.CurrentRow?.DataBoundItem is AvailableStorageLocationDto slot)
        {
            lblSelectedSlot.Text = $"Ngăn đang chọn: {slot.ViTriDayDu} (Mã #{slot.MaViTri} • Còn trống {slot.ConTrong}/{slot.SucChua})";
            btnXacNhan.Enabled = !_loading && !blockedStatus && hasPerm && slot.ConTrong > 0;
        }
        else
        {
            lblSelectedSlot.Text = "Ngăn đang chọn: (Chưa chọn ngăn lưu trữ)";
            btnXacNhan.Enabled = false;
        }
    }

    private async Task ConfirmAssignmentAsync()
    {
        if (!PermissionUi.Check(this, ResourceStorage, ActionUpdate))
            return;

        if (dgvSlots.CurrentRow?.DataBoundItem is not AvailableStorageLocationDto slot)
        {
            MessageBox.Show(this, "Vui lòng chọn một ngăn lưu trữ còn trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            this,
            $"Xác nhận phân hồ sơ thi thể #{_maHoSoThiThe} vào vị trí [{slot.ViTriDayDu}] (Mã #{slot.MaViTri})?",
            "Xác nhận phân vị trí",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        btnXacNhan.Enabled = false;
        btnLamMoi.Enabled = false;
        lblMessage.Text = "⏳ Đang thực hiện xếp vị trí lưu trữ...";
        lblMessage.ForeColor = UITheme.Blue;

        try
        {
            Result = await _storageService.AssignStorageLocationAsync(new AssignStorageLocationRequest
            {
                MaHoSoThiThe = _maHoSoThiThe,
                MaViTri = slot.MaViTri
            });

            MessageBox.Show(
                this,
                Result.ThongBao,
                "Phân vị trí thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "⛔ " + ex.Message;
            lblMessage.ForeColor = UITheme.Red;
            MessageBox.Show(this, ex.Message, "Không thể phân vị trí", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            await LoadAvailableSlotsAsync();
        }
        finally
        {
            if (!IsDisposed)
            {
                btnLamMoi.Enabled = true;
                UpdateSelectedSlotPreview();
            }
        }
    }

    private static DataGridViewTextBoxColumn MakeCol(string prop, string header, float weight) => new()
    {
        Name = prop,
        DataPropertyName = prop,
        HeaderText = header,
        FillWeight = weight,
        SortMode = DataGridViewColumnSortMode.NotSortable
    };
}
