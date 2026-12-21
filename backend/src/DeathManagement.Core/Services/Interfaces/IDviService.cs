namespace DeathManagement.API.Services.Interfaces;

public sealed record DviRecordDto(
    long MaDVI,
    long MaHoSoThiThe,
    string? MaDviChuan,
    bool AdnCoMau,
    string? AdnMaMau,
    string? AdnHoSoSTR,
    string? AdnKetLuan,
    bool VanTayCoMau,
    string? VanTayMaMau,
    string? VanTayChiTiet,
    string? VanTayKetLuan,
    bool NhaKhoaCoMau,
    string? NhaKhoaMaHoSo,
    string? NhaKhoaSoDoRang,
    string? NhaKhoaKetLuan,
    string MucDoHoanThienDVI,
    string? GhiChuChung,
    long? MaNguoiCapNhat,
    DateTime NgayTao,
    DateTime NgayCapNhat);

public sealed record UpsertDviRequest(
    string? MaDviChuan = null,
    bool AdnCoMau = false,
    string? AdnMaMau = null,
    string? AdnHoSoSTR = null,
    string? AdnKetLuan = null,
    bool VanTayCoMau = false,
    string? VanTayMaMau = null,
    string? VanTayChiTiet = null,
    string? VanTayKetLuan = null,
    bool NhaKhoaCoMau = false,
    string? NhaKhoaMaHoSo = null,
    string? NhaKhoaSoDoRang = null,
    string? NhaKhoaKetLuan = null,
    string? MucDoHoanThienDVI = null,
    string? GhiChuChung = null);

public interface IDviService
{
    Task<DviRecordDto?> LayTheoHoSoThiTheAsync(long maHoSoThiThe, CancellationToken ct = default);
    Task<DviRecordDto> CapNhatHoSoDviAsync(long maHoSoThiThe, UpsertDviRequest request, CancellationToken ct = default);
}
