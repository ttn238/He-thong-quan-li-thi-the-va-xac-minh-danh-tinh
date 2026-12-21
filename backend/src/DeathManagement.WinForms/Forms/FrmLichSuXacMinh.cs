using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Repositories;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Bảng Lịch sử Xác minh & Phê duyệt danh tính (Task 9.10).
/// Hiển thị toàn bộ lịch sử thẩm tra, kết luận, trình duyệt, phê duyệt / từ chối duyệt
/// từ XacMinh, PheDuyet, DoiSanh và dòng thời gian NhatKyHeThong.
/// </summary>
public partial class FrmLichSuXacMinh : Form
{
    private readonly IVerificationService? _injectedService;
    private readonly long? _fixedBodyId;
    private readonly long? _fixedMissingPersonId;

    private List<VerificationHistoryItemDto> _items = new();

    public FrmLichSuXacMinh(
        long? maHoSoThiThe = null,
        long? maHoSoMatTich = null,
        IVerificationService? service = null)
    {
        _fixedBodyId = maHoSoThiThe;
        _fixedMissingPersonId = maHoSoMatTich;
        _injectedService = service;

        InitializeComponent();
        FormUi.Configure(this);
        Text = BuildWindowTitle();

        if (_fixedBodyId.HasValue)
        {
            txtMaThiThe.Text = _fixedBodyId.Value.ToString();
            txtMaThiThe.ReadOnly = true;
        }
        if (_fixedMissingPersonId.HasValue)
        {
            txtMaMatTich.Text = _fixedMissingPersonId.Value.ToString();
            txtMaMatTich.ReadOnly = true;
        }

        BuildUI();
        BindEvents();
        Shown += async (_, _) => await TaiDuLieuAsync();
    }

    private string BuildWindowTitle()
    {
        if (_fixedBodyId.HasValue)
            return $"Lịch sử xác minh — Hồ sơ thi thể #{_fixedBodyId.Value}";
        if (_fixedMissingPersonId.HasValue)
            return $"Lịch sử xác minh — Hồ sơ người mất tích #{_fixedMissingPersonId.Value}";
        return "Lịch sử xác minh & Phê duyệt danh tính";
    }

    private static void StyleGrid(DataGridView g)
    {
        g.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(8.8f);
        g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 6, 4, 6);
        g.RowTemplate.Height = 32;
        g.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
    }

    private static DataGridViewTextBoxColumn MakeCol(string prop, string header, int fillWeight = 100, string? format = null)
    {
        var col = new DataGridViewTextBoxColumn
        {
            DataPropertyName = prop,
            HeaderText = header,
            FillWeight = fillWeight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (!string.IsNullOrEmpty(format))
            col.DefaultCellStyle.Format = format;
        return col;
    }

    private void BuildUI()
    {
        StyleGrid(dgvPhien);
        StyleGrid(dgvNhatKy);

        dgvPhien.Columns.AddRange(
            MakeCol(nameof(VerificationHistoryItemDto.MaXacMinh), "Mã XM", 48),
            MakeCol(nameof(VerificationHistoryItemDto.MaHoSoThiThe), "HS Thi thể", 62),
            MakeCol(nameof(VerificationHistoryItemDto.HoTenNguoiMatTich), "Người mất tích", 115),
            MakeCol(nameof(VerificationHistoryItemDto.DiemDoiSanhHienThi), "Điểm ĐS", 62),
            MakeCol(nameof(VerificationHistoryItemDto.PhuongPhap), "Phương pháp", 95),
            MakeCol(nameof(VerificationHistoryItemDto.NguoiThucHien), "Người thẩm tra", 115),
            MakeCol(nameof(VerificationHistoryItemDto.ThoiGianXacMinh), "Thời gian XM", 95, "dd/MM/yyyy HH:mm"),
            MakeCol(nameof(VerificationHistoryItemDto.NhanKetQua), "Kết luận", 85),
            MakeCol(nameof(VerificationHistoryItemDto.MucDoChacChanHienThi), "Độ chắc chắn", 72),
            MakeCol(nameof(VerificationHistoryItemDto.NhanTrangThaiXacMinh), "Trạng thái XM", 95),
            MakeCol(nameof(VerificationHistoryItemDto.NguoiDuyet), "Người duyệt", 110),
            MakeCol(nameof(VerificationHistoryItemDto.NhanTrangThaiPheDuyet), "Trạng thái duyệt", 92),
            MakeCol(nameof(VerificationHistoryItemDto.ThoiGianPheDuyet), "Thời gian duyệt", 95, "dd/MM/yyyy HH:mm"));

        Shown += (_, _) =>
        {
            if (split.Height > 100)
                split.SplitterDistance = Math.Clamp(330, split.Panel1MinSize, split.Height - split.Panel2MinSize);
        };

        dgvNhatKy.Columns.AddRange(
            MakeCol(nameof(VerificationAuditEntryDto.MaNhatKy), "Mã NK", 55),
            MakeCol(nameof(VerificationAuditEntryDto.ThoiGian), "Thời gian", 105, "dd/MM/yyyy HH:mm:ss"),
            MakeCol(nameof(VerificationAuditEntryDto.LoaiSuKien), "Loại sự kiện", 105),
            MakeCol(nameof(VerificationAuditEntryDto.HanhDong), "Hành động", 110),
            MakeCol(nameof(VerificationAuditEntryDto.DoiTuongTacDong), "Đối tượng tác động", 180),
            MakeCol(nameof(VerificationAuditEntryDto.NguoiThaoTac), "Người thao tác", 130));
    }

    private void BindEvents()
    {
        btnTimKiem.Click += async (_, _) => await TaiDuLieuAsync();
        btnLamMoi.Click += async (_, _) =>
        {
            if (!_fixedBodyId.HasValue) txtMaThiThe.Clear();
            if (!_fixedMissingPersonId.HasValue) txtMaMatTich.Clear();
            await TaiDuLieuAsync();
        };

        dgvPhien.SelectionChanged += (_, _) => ShowSelectedItemDetails();
    }

    private void ShowSelectedItemDetails()
    {
        if (dgvPhien.CurrentRow?.DataBoundItem is not VerificationHistoryItemDto item)
        {
            txtChiTietPhien.Text = "Chọn một phiên xác minh ở bảng trên để xem đầy đủ nhận xét, bằng chứng và ý kiến phê duyệt.";
            return;
        }

        txtChiTietPhien.Text = string.Join(Environment.NewLine,
        [
            $"Phiên xác minh #{item.MaXacMinh} (Cặp đối sánh #{item.MaDoiSanh}: Thi thể #{item.MaHoSoThiThe} ↔ Người mất tích #{item.MaHoSoMatTich} - {item.HoTenNguoiMatTich})",
            $"• Phương pháp: {item.PhuongPhap ?? "Chưa ghi nhận"}  |  Kết luận: {item.NhanKetQua}  |  Độ chắc chắn: {item.MucDoChacChanHienThi}",
            $"• Người thẩm tra: {item.NguoiThucHien} (lúc {item.ThoiGianXacMinh:dd/MM/yyyy HH:mm})",
            $"• Nhận xét thẩm tra: {item.NhanXet ?? "Không có nhận xét."}",
            $"• Bằng chứng: {item.BangChung ?? "Không có bằng chứng đính kèm."}",
            $"• Phê duyệt: {item.NhanTrangThaiPheDuyet}" + (item.NguoiDuyet != null ? $" — {item.NguoiDuyet} (lúc {item.ThoiGianPheDuyet:dd/MM/yyyy HH:mm})" : ""),
            $"• Ý kiến người duyệt: {item.YKienPheDuyet ?? "Chưa có ý kiến phê duyệt."}"
        ]);
    }

    public async Task TaiDuLieuAsync()
    {
        btnTimKiem.Enabled = btnLamMoi.Enabled = false;
        lblTrangThai.Text = "Đang tải lịch sử xác minh...";

        try
        {
            long? bodyId = _fixedBodyId;
            if (!bodyId.HasValue && !string.IsNullOrWhiteSpace(txtMaThiThe.Text))
            {
                if (!long.TryParse(txtMaThiThe.Text.Trim(), out var parsedBody) || parsedBody <= 0)
                {
                    MessageBox.Show("Mã hồ sơ thi thể phải là số nguyên dương.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                bodyId = parsedBody;
            }

            long? missingId = _fixedMissingPersonId;
            if (!missingId.HasValue && !string.IsNullOrWhiteSpace(txtMaMatTich.Text))
            {
                if (!long.TryParse(txtMaMatTich.Text.Trim(), out var parsedMissing) || parsedMissing <= 0)
                {
                    MessageBox.Show("Mã hồ sơ người mất tích phải là số nguyên dương.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                missingId = parsedMissing;
            }

            VerificationHistoryDto dto;
            if (_injectedService != null)
            {
                dto = await _injectedService.GetVerificationHistoryAsync(bodyId, missingId);
            }
            else
            {
                await using var db = Program.NewDb();
                var service = new VerificationService(new VerificationRepository(db));
                dto = await service.GetVerificationHistoryAsync(bodyId, missingId);
            }

            if (IsDisposed) return;

            _items = dto.PhienXacMinh;
            dgvPhien.DataSource = _items;
            dgvNhatKy.DataSource = dto.NhatKyLienQuan;

            lblTongPhien.Text = $"Tổng số phiên: {dto.TongSoPhien}";
            lblDaDuyet.Text = $"Đã duyệt: {dto.SoPhienDaDuyet}";
            lblDaDuyet.ForeColor = ColorTranslator.FromHtml("#15803d");
            lblChoDuyet.Text = $"Chờ duyệt: {dto.SoPhienChoDuyet}";
            lblChoDuyet.ForeColor = ColorTranslator.FromHtml("#b45309");
            lblTuChoi.Text = $"Từ chối / Không khớp: {dto.SoPhienTuChoi}";
            lblTuChoi.ForeColor = ColorTranslator.FromHtml("#b91c1c");

            tabPhien.Text = $"Lịch sử phiên xác minh & phê duyệt ({dto.TongSoPhien})";
            tabNhatKy.Text = $"Nhật ký hệ thống ({dto.NhatKyLienQuan.Count})";

            ShowSelectedItemDetails();
            lblTrangThai.Text = $"Đã tải {dto.TongSoPhien} phiên xác minh và {dto.NhatKyLienQuan.Count} dòng nhật ký lúc {DateTime.Now:HH:mm:ss}.";
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            lblTrangThai.Text = ex.Message;
            MessageBox.Show(ex.Message, "Lỗi tải lịch sử xác minh", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnTimKiem.Enabled = btnLamMoi.Enabled = true;
        }
    }
}
