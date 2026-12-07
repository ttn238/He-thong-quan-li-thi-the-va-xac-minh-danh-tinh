using System.ComponentModel;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Forms;

/// <summary>
/// Form Tạo / Chỉnh sửa hồ sơ người mất tích tích hợp bộ chọn đặc điểm nhận dạng chuẩn hóa (Task 8.6).
/// </summary>
public sealed class FrmThemSuaNguoiMatTich : Form
{
    private readonly IMissingPersonService _service;
    private readonly long? _id;

    private readonly TextBox txtHoTen = new() { Dock = DockStyle.Fill, MaxLength = 150, PlaceholderText = "Nhập họ và tên người mất tích..." };
    private readonly DateTimePicker dtpNgaySinh = new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false, Width = 170 };
    private readonly ComboBox cboGioiTinh = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
    private readonly DateTimePicker dtpThoiGianMatTich = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", ShowCheckBox = true, Checked = true, Width = 225 };
    private readonly TextBox txtNoiMatTich = new() { Dock = DockStyle.Fill, MaxLength = 255, PlaceholderText = "Địa điểm / Tỉnh thành mất tích..." };

    private readonly MissingPersonCharacteristicsControl _characteristicsControl = new() { Dock = DockStyle.Fill };

    // Người thân
    private readonly BindingList<UpdateRelativeDto> _relatives = new();
    private readonly TextBox txtRelTen = new() { Width = 150, PlaceholderText = "Họ tên thân nhân", MaxLength = 150 };
    private readonly TextBox txtRelQuanHe = new() { Width = 100, PlaceholderText = "Quan hệ", MaxLength = 50 };
    private readonly TextBox txtRelSdt = new() { Width = 115, PlaceholderText = "SĐT (9-12 số)", MaxLength = 15 };
    private readonly TextBox txtRelDiaChi = new() { Width = 180, PlaceholderText = "Địa chỉ liên hệ", MaxLength = 255 };
    private readonly Button btnAddRel = new() { Text = "+ Thêm thân nhân", AutoSize = true, BackColor = UITheme.Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    private readonly Button btnRemoveRel = new() { Text = "Xóa dòng", AutoSize = true, BackColor = UITheme.Soft, ForeColor = UITheme.Red, FlatStyle = FlatStyle.Flat };
    private readonly DataGridView dgvRelatives = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoGenerateColumns = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        RowHeadersVisible = false,
        BackgroundColor = Color.White
    };

    private readonly Button btnSave = new() { Text = "💾 Lưu hồ sơ", Width = 135, Height = 36, BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = UITheme.FontBold(9.5f), Cursor = Cursors.Hand };
    private readonly Button btnCancel = new() { Text = "Hủy", Width = 95, Height = 36, BackColor = UITheme.Soft, ForeColor = UITheme.Navy, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };

    public FrmThemSuaNguoiMatTich(long? id = null, IMissingPersonService? service = null)
    {
        _id = id;
        _service = service ?? new MissingPersonService();

        Text = _id.HasValue ? $"Cập nhật hồ sơ người mất tích #{_id}" : "Lập hồ sơ người mất tích mới";
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1060, 840);
        MinimumSize = new Size(960, 740);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        InitOptions();
        BuildLayout();
        WireEvents();

        if (_id.HasValue)
        {
            Shown += async (_, _) => await LoadExistingAsync(_id.Value);
        }
    }

    private void InitOptions()
    {
        cboGioiTinh.Items.AddRange(["-- Chưa rõ --", "Nam", "Nu", "Khac"]);
        cboGioiTinh.SelectedIndex = 0;
    }

    private void BuildLayout()
    {
        var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = UITheme.Navy, Padding = new Padding(16, 12, 16, 8) };
        pnlHeader.Controls.Add(new Label
        {
            Text = _id.HasValue ? $"CẬP NHẬT HỒ SƠ NGƯỜI MẤT TÍCH #{_id}" : "TẠO MỚI HỒ SƠ NGƯỜI MẤT TÍCH",
            Font = UITheme.FontBold(11),
            ForeColor = Color.White,
            AutoSize = true,
            Dock = DockStyle.Left
        });

        var pnlFooter = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            FlowDirection = FlowDirection.RightToLeft,
            BackColor = Color.White,
            Padding = new Padding(14, 8, 14, 8)
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnCancel.FlatAppearance.BorderSize = 0;
        pnlFooter.Controls.Add(btnSave);
        pnlFooter.Controls.Add(btnCancel);

        var pnlBody = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(12)
        };
        pnlBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 152)); // Thông tin cơ bản
        pnlBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 318)); // Đặc điểm nhận dạng
        pnlBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Người thân

        // 1. Thông tin cơ bản
        var grpBasic = new GroupBox
        {
            Text = "Thông tin cá nhân và thời điểm mất tích",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Font = UITheme.FontBold(9f),
            ForeColor = UITheme.Navy,
            Padding = new Padding(10)
        };
        var tblBasic = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 3, Font = UITheme.FontRegular(9f) };
        tblBasic.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        tblBasic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tblBasic.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
        tblBasic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tblBasic.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
        tblBasic.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
        tblBasic.RowStyles.Add(new RowStyle(SizeType.Percent, 34));

        tblBasic.Controls.Add(MakeLbl("Họ tên (*):"), 0, 0);
        tblBasic.Controls.Add(txtHoTen, 1, 0);
        tblBasic.Controls.Add(MakeLbl("Giới tính:"), 2, 0);
        tblBasic.Controls.Add(cboGioiTinh, 3, 0);

        tblBasic.Controls.Add(MakeLbl("Ngày sinh:"), 0, 1);
        tblBasic.Controls.Add(dtpNgaySinh, 1, 1);
        tblBasic.Controls.Add(MakeLbl("Thời gian mất tích:"), 2, 1);
        tblBasic.Controls.Add(dtpThoiGianMatTich, 3, 1);

        tblBasic.Controls.Add(MakeLbl("Nơi mất tích:"), 0, 2);
        tblBasic.Controls.Add(txtNoiMatTich, 1, 2);
        tblBasic.SetColumnSpan(txtNoiMatTich, 3);
        grpBasic.Controls.Add(tblBasic);

        // 2. Đặc điểm nhận dạng (8.6)
        pnlBody.Controls.Add(grpBasic, 0, 0);
        pnlBody.Controls.Add(_characteristicsControl, 0, 1);

        // 3. Thân nhân
        var grpRel = new GroupBox
        {
            Text = "Thông tin thân nhân liên hệ (tùy chọn)",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Font = UITheme.FontBold(9f),
            ForeColor = UITheme.Navy,
            Padding = new Padding(10)
        };
        var flpRelInput = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, WrapContents = false, AutoScroll = true, Font = UITheme.FontRegular(8.5f) };
        btnAddRel.FlatAppearance.BorderSize = 0;
        btnRemoveRel.FlatAppearance.BorderSize = 0;
        flpRelInput.Controls.AddRange([txtRelTen, txtRelQuanHe, txtRelSdt, txtRelDiaChi, btnAddRel, btnRemoveRel]);

        dgvRelatives.Columns.AddRange(
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(UpdateRelativeDto.HoTen), HeaderText = "Họ tên", FillWeight = 130 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(UpdateRelativeDto.QuanHe), HeaderText = "Quan hệ", FillWeight = 80 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(UpdateRelativeDto.SoDienThoai), HeaderText = "Số điện thoại", FillWeight = 95 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(UpdateRelativeDto.DiaChi), HeaderText = "Địa chỉ", FillWeight = 160 }
        );
        dgvRelatives.DataSource = _relatives;

        grpRel.Controls.Add(dgvRelatives);
        grpRel.Controls.Add(flpRelInput);
        pnlBody.Controls.Add(grpRel, 0, 2);

        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
    }

    private static Label MakeLbl(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleRight,
        Font = UITheme.FontBold(8.5f),
        ForeColor = UITheme.Muted,
        Padding = new Padding(0, 0, 8, 0)
    };

    private void WireEvents()
    {
        btnCancel.Click += (_, _) => Close();
        btnAddRel.Click += (_, _) => AddRelativeRow();
        btnRemoveRel.Click += (_, _) =>
        {
            if (dgvRelatives.CurrentRow?.DataBoundItem is UpdateRelativeDto item)
                _relatives.Remove(item);
        };
        btnSave.Click += async (_, _) => await SaveAsync();
    }

    private void AddRelativeRow()
    {
        if (string.IsNullOrWhiteSpace(txtRelTen.Text))
        {
            MessageBox.Show("Vui lòng nhập họ tên thân nhân.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _relatives.Add(new UpdateRelativeDto
        {
            HoTen = txtRelTen.Text.Trim(),
            QuanHe = string.IsNullOrWhiteSpace(txtRelQuanHe.Text) ? null : txtRelQuanHe.Text.Trim(),
            SoDienThoai = string.IsNullOrWhiteSpace(txtRelSdt.Text) ? null : txtRelSdt.Text.Trim(),
            DiaChi = string.IsNullOrWhiteSpace(txtRelDiaChi.Text) ? null : txtRelDiaChi.Text.Trim()
        });

        txtRelTen.Clear();
        txtRelQuanHe.Clear();
        txtRelSdt.Clear();
        txtRelDiaChi.Clear();
    }

    private async Task LoadExistingAsync(long id)
    {
        btnSave.Enabled = false;
        try
        {
            var dto = await _service.GetSummaryByIdAsync(id);
            if (IsDisposed) return;

            if (dto == null)
            {
                MessageBox.Show($"Không tìm thấy hồ sơ #{id}.", "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            txtHoTen.Text = dto.HoTen;
            if (dto.NgaySinh.HasValue)
            {
                dtpNgaySinh.Checked = true;
                dtpNgaySinh.Value = dto.NgaySinh.Value;
            }
            else
            {
                dtpNgaySinh.Checked = false;
            }

            cboGioiTinh.SelectedIndex = dto.GioiTinh switch
            {
                "Nam" => 1,
                "Nu" => 2,
                "Khac" => 3,
                _ => 0
            };

            if (dto.ThoiGianMatTich.HasValue)
            {
                dtpThoiGianMatTich.Checked = true;
                dtpThoiGianMatTich.Value = dto.ThoiGianMatTich.Value;
            }
            else
            {
                dtpThoiGianMatTich.Checked = false;
            }

            txtNoiMatTich.Text = dto.NoiMatTich ?? string.Empty;
            _characteristicsControl.LoadCharacteristics(dto.ChieuCao, dto.DacDiemNhanDang, dto.DacDiemChiTiet);

            _relatives.Clear();
            foreach (var r in dto.NguoiThans)
            {
                _relatives.Add(new UpdateRelativeDto
                {
                    MaNguoiThan = r.MaNguoiThan,
                    HoTen = r.HoTen,
                    QuanHe = r.QuanHe,
                    SoDienThoai = r.SoDienThoai,
                    DiaChi = r.DiaChi
                });
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show($"Lỗi tải hồ sơ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnSave.Enabled = true;
        }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(txtHoTen.Text))
        {
            MessageBox.Show("Họ tên người mất tích không được để trống.", "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return;
        }

        btnSave.Enabled = false;
        try
        {
            var gender = cboGioiTinh.SelectedIndex > 0 ? cboGioiTinh.SelectedItem?.ToString() : null;
            var ngaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : (DateTime?)null;
            var thoiGianMatTich = dtpThoiGianMatTich.Checked ? dtpThoiGianMatTich.Value : (DateTime?)null;
            var noiMatTich = string.IsNullOrWhiteSpace(txtNoiMatTich.Text) ? null : txtNoiMatTich.Text.Trim();
            var characteristics = _characteristicsControl.GetCharacteristics();
            var normalizedText = MissingPersonCharacteristicsHelper.FormatText(characteristics);

            if (_id.HasValue)
            {
                await _service.UpdateAsync(_id.Value, new UpdateMissingPersonRequest
                {
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = ngaySinh,
                    GioiTinh = gender,
                    ThoiGianMatTich = thoiGianMatTich,
                    NoiMatTich = noiMatTich,
                    ChieuCao = characteristics.ChieuCao,
                    DacDiemNhanDang = normalizedText,
                    DacDiemChiTiet = characteristics,
                    NguoiThans = _relatives.ToList()
                });
                MessageBox.Show("Cập nhật hồ sơ và đặc điểm nhận dạng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                await _service.CreateAsync(new CreateMissingPersonRequest
                {
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = ngaySinh,
                    GioiTinh = gender,
                    ThoiGianMatTich = thoiGianMatTich,
                    NoiMatTich = noiMatTich,
                    ChieuCao = characteristics.ChieuCao,
                    DacDiemNhanDang = normalizedText,
                    DacDiemChiTiet = characteristics,
                    NguoiThans = _relatives.ToList()
                });
                MessageBox.Show("Tạo hồ sơ người mất tích mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể lưu hồ sơ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnSave.Enabled = true;
        }
    }
}
