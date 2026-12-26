using System.ComponentModel;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Forms;

/// <summary>
/// Form Tạo / Chỉnh sửa hồ sơ người mất tích tích hợp bộ chọn đặc điểm nhận dạng chuẩn hóa (Task 8.6).
/// </summary>
public partial class FrmThemSuaNguoiMatTich : Form
{
    private readonly IMissingPersonService _service;
    private readonly long? _id;
    private readonly BindingList<UpdateRelativeDto> _relatives = new();

    public FrmThemSuaNguoiMatTich(long? id = null, IMissingPersonService? service = null)
    {
        _id = id;
        _service = service ?? new MissingPersonService();

        InitializeComponent();
        FormUi.Configure(this);
        FormUi.ConfirmDiscard(this, "Đóng biểu mẫu và bỏ thay đổi chưa lưu?");
        Text = _id.HasValue ? $"Cập nhật hồ sơ người mất tích #{_id}" : "Lập hồ sơ người mất tích mới";
        lblTitle.Text = _id.HasValue ? $"CẬP NHẬT HỒ SƠ NGƯỜI MẤT TÍCH #{_id}" : "TẠO MỚI HỒ SƠ NGƯỜI MẤT TÍCH";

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
        dgvRelatives.Columns.AddRange(
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(UpdateRelativeDto.HoTen), HeaderText = "Họ tên", FillWeight = 130 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(UpdateRelativeDto.QuanHe), HeaderText = "Quan hệ", FillWeight = 80 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(UpdateRelativeDto.SoDienThoai), HeaderText = "Số điện thoại", FillWeight = 95 },
            new DataGridViewTextBoxColumn { DataPropertyName = nameof(UpdateRelativeDto.DiaChi), HeaderText = "Địa chỉ", FillWeight = 160 }
        );
        dgvRelatives.DataSource = _relatives;
    }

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
            var detail = ex.GetBaseException().Message;
            var msg = string.Equals(detail, ex.Message, StringComparison.Ordinal)
                ? ex.Message
                : $"{ex.Message}\nChi tiết: {detail}";
            MessageBox.Show($"Không thể lưu hồ sơ: {msg}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnSave.Enabled = true;
        }
    }
}
