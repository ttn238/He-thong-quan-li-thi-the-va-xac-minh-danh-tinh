using HandoverEntity = DeathManagement.API.Entities.Handover;
using BodyEntity = DeathManagement.API.Entities.Body;

namespace DeathManagement.API.DTOs.Handover;

/// <summary>
/// Thông tin chi tiết Phiếu bàn giao thi thể kèm hồ sơ liên quan (Task 7.10 — QLTT-76)
/// </summary>
public class HandoverDto
{
    public long MaBanGiao { get; set; }
    public DateTime ThoiGian { get; set; }
    public string? DiaDiem { get; set; }
    public string TrangThai { get; set; } = HandoverEntity.StatusChoBanGiao;
    public string NhanTrangThai => HandoverEntity.GetStatusLabel(TrangThai);
    public string MauTrangThai => HandoverEntity.GetStatusColorHex(TrangThai);
    public string MauChuTrangThai => HandoverEntity.GetStatusTextColorHex(TrangThai);

    public long MaXacMinh { get; set; }
    public string? TrangThaiXacMinh { get; set; }

    public long? MaHoSoThiThe { get; set; }
    public string? TrangThaiThiThe { get; set; }
    public string? NhanTrangThaiThiThe => TrangThaiThiThe == null ? null : BodyEntity.GetStatusLabel(TrangThaiThiThe);

    public long? MaHoSoMatTich { get; set; }
    public string? HoTenNguoiMatTich { get; set; }

    public long MaNguoiThan { get; set; }
    public string? HoTenNguoiThan { get; set; }
    public string? QuanHeNguoiThan { get; set; }
    public string? SoDienThoaiNguoiThan { get; set; }

    public long MaNguoiGiao { get; set; }
    public string? HoTenNguoiGiao { get; set; }
    public string? DonViNguoiGiao { get; set; }

    public int? MaViTriHienTai { get; set; }
    public string? ViTriLuuTruHienThi { get; set; }

    public IReadOnlyList<string> BuocTiepTheoHopLe => HandoverEntity.GetAllowedNextSteps(TrangThai);
}

/// <summary>
/// Hồ sơ đã xác minh được duyệt (từ v_CapDaXacDinh) và đủ điều kiện lập phiếu bàn giao (HoSoThiThe.TrangThai = DaXacDinh)
/// </summary>
public class HandoverEligibleCaseDto
{
    public long MaXacMinh { get; set; }
    public long MaHoSoThiThe { get; set; }
    public long MaHoSoMatTich { get; set; }
    public string HoTenNguoiMatTich { get; set; } = string.Empty;
    public string TrangThaiThiThe { get; set; } = BodyEntity.StatusDaXacDinh;
    public DateTime? ThoiGianDuyet { get; set; }
    public string? ViTriLuuTruHienThi { get; set; }
    public List<HandoverRelativeDto> DanhSachNguoiThan { get; set; } = new();
}

/// <summary>
/// Thông tin thân nhân thuộc hồ sơ người mất tích được phép nhận bàn giao
/// </summary>
public class HandoverRelativeDto
{
    public long MaNguoiThan { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string? QuanHe { get; set; }
    public string? SoDienThoai { get; set; }
    public string? DiaChi { get; set; }
    public long MaHoSoMatTich { get; set; }
}
