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
public sealed class FrmPhanViTriThiThe : Form
{
    private readonly long _maHoSoThiThe;
    private readonly string? _trangThaiHienTai;
    private readonly string? _viTriHienTai;
    private readonly IStorageService _storageService;

    private List<AvailableStorageLocationDto> _allAvailable = new();
    private bool _loading;

    public AssignStorageLocationResultDto? Result { get; private set; }

    private readonly Label lblBodyTitle = new() { AutoSize = true, Font = UITheme.FontBold(10.5f), ForeColor = UITheme.Navy };
    private readonly Label lblBodyStatus = new()
    {
        AutoSize = false,
        Size = new Size(160, 26),
        TextAlign = ContentAlignment.MiddleCenter,
        Font = UITheme.FontBold(8.5f)
    };
    private readonly Label lblCurrentSlot = new() { AutoSize = true, Font = UITheme.FontRegular(9f), ForeColor = UITheme.DarkText };
    private readonly Label lblHint = new() { AutoSize = true, Font = UITheme.FontRegular(8.5f), ForeColor = UITheme.Blue };

    private readonly ComboBox cboKhu = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160, Font = UITheme.FontRegular(9.5f) };
    private readonly ComboBox cboTu = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150, Font = UITheme.FontRegular(9.5f) };
    private readonly Button btnLamMoi = new()
    {
        Text = "🔄 Làm mới",
        AutoSize = true,
        MinimumSize = new Size(105, 30),
        Padding = new Padding(8, 2, 8, 2),
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Soft,
        ForeColor = UITheme.Navy,
        Font = UITheme.FontBold(8.5f),
        Cursor = Cursors.Hand
    };

    private readonly DataGridView dgvSlots = new()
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

    private readonly Label lblSelectedSlot = new()
    {
        AutoSize = true,
        Font = UITheme.FontBold(9.5f),
        ForeColor = UITheme.Navy
    };
    private readonly Label lblMessage = new()
    {
        AutoSize = true,
        Font = UITheme.FontRegular(9f),
        ForeColor = UITheme.Muted
    };

    private readonly Button btnXacNhan = new()
    {
        Text = "✓ XÁC NHẬN PHÂN VỊ TRÍ",
        AutoSize = true,
        MinimumSize = new Size(195, 36),
        Padding = new Padding(12, 4, 12, 4),
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Navy,
        ForeColor = Color.White,
        Font = UITheme.FontBold(9f),
        Cursor = Cursors.Hand
    };

    private readonly Button btnHuy = new()
    {
        Text = "Hủy bỏ",
        AutoSize = true,
        MinimumSize = new Size(95, 36),
        Padding = new Padding(10, 4, 10, 4),
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.White,
        ForeColor = UITheme.DarkText,
        Font = UITheme.FontBold(9f),
        Cursor = Cursors.Hand
    };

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
        Size = new Size(860, 620);
        MinimumSize = new Size(740, 520);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;

        // 1. Top Header Banner
        var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = UITheme.Navy };
        pnlHeader.Controls.Add(new Label
        {
            Text = "PHÂN VỊ TRÍ NGĂN LƯU TRỮ CHO THI THỂ",
            UseMnemonic = false,
            Font = UITheme.FontBold(11.5f),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(18, 10)
        });
        pnlHeader.Controls.Add(new Label
        {
            Text = "Chọn ngăn lưu trữ còn chỗ trống từ kho lạnh • Tự động chuyển trạng thái Mới tiếp nhận → Đang lưu giữ",
            UseMnemonic = false,
            Font = UITheme.FontRegular(8.5f),
            ForeColor = UITheme.Gold,
            AutoSize = true,
            Location = new Point(18, 36)
        });

        // 2. Body Summary Panel
        var pnlInfo = new Panel
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = Color.White,
            Padding = new Padding(16, 10, 16, 10)
        };
        lblBodyTitle.Location = new Point(16, 12);
        lblBodyStatus.Location = new Point(250, 10);
        lblCurrentSlot.Location = new Point(16, 42);
        lblHint.Location = new Point(16, 68);
        pnlInfo.Controls.AddRange([lblBodyTitle, lblBodyStatus, lblCurrentSlot, lblHint]);

        // 3. Filter Toolbar
        var pnlFilter = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = UITheme.Soft,
            Padding = new Padding(14, 9, 14, 6),
            WrapContents = false
        };
        pnlFilter.Controls.AddRange(
        [
            new Label { Text = "Khu vực:", AutoSize = true, Margin = new Padding(0, 6, 4, 0), Font = UITheme.FontBold(9f), ForeColor = UITheme.Navy },
            cboKhu,
            new Label { Text = "Tủ lưu trữ:", AutoSize = true, Margin = new Padding(12, 6, 4, 0), Font = UITheme.FontBold(9f), ForeColor = UITheme.Navy },
            cboTu,
            btnLamMoi
        ]);

        // 4. Grid of available slots
        var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 10, 16, 10), BackColor = UITheme.Bg };
        dgvSlots.EnableHeadersVisualStyles = false;
        dgvSlots.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        dgvSlots.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvSlots.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        dgvSlots.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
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
        pnlGrid.Controls.Add(dgvSlots);

        // 5. Bottom Footer
        var pnlFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 90,
            BackColor = Color.White,
            Padding = new Padding(16, 8, 16, 10)
        };
        lblSelectedSlot.Location = new Point(16, 10);
        lblMessage.Location = new Point(16, 34);

        var pnlButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 42,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 2, 0, 0),
            BackColor = Color.White
        };
        btnXacNhan.FlatAppearance.BorderSize = 0;
        btnHuy.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#cbd5e1");
        pnlButtons.Controls.AddRange([btnXacNhan, btnHuy]);

        pnlFooter.Controls.Add(lblSelectedSlot);
        pnlFooter.Controls.Add(lblMessage);
        pnlFooter.Controls.Add(pnlButtons);

        Controls.Add(pnlGrid);
        Controls.Add(pnlFooter);
        Controls.Add(pnlFilter);
        Controls.Add(pnlInfo);
        Controls.Add(pnlHeader);

        CancelButton = btnHuy;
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
