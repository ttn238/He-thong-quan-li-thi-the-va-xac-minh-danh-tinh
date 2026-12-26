using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ tính toán số liệu tổng quan nhà tang lễ / kho lưu trữ từ view v_TinhTrangViTri.
/// Cho phép các vai trò có quyền STORAGE:VIEW (NHA_XAC, CONG_AN, CONG_AN_DUYET, ADMIN) truy cập.
/// </summary>
public class MortuaryService : IMortuaryService
{
    private readonly IStorageRepository _storageRepository;

    public MortuaryService(IStorageRepository? storageRepository = null)
    {
        _storageRepository = storageRepository ?? new StorageRepository();
    }

    public async Task<MortuarySummaryDto> GetOverviewAsync()
    {
        AccessControl.Require(ResourceStorage, ActionView);

        var statuses = await _storageRepository.GetLocationStatusesAsync();

        var zones = statuses
            .GroupBy(x => (x.Khu ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var distinctTu = g.Select(x => (x.Tu ?? string.Empty).Trim())
                    .Where(t => !string.IsNullOrEmpty(t))
                    .Distinct()
                    .OrderBy(t => t)
                    .ToList();

                return new StorageZoneDto
                {
                    Khu = g.Key,
                    TongSoTu = distinctTu.Count,
                    TongSoNgan = g.Count(),
                    TongSucChua = g.Sum(x => Math.Max(0, x.SucChua)),
                    DangChua = g.Sum(x => Math.Max(0, x.DangChua)),
                    DanhSachTu = distinctTu
                };
            })
            .ToList();

        var tongSoNgan = statuses.Count;
        var soNganConTrong = statuses.Count(IsCompartmentAvailable);
        var soNganDangDung = statuses.Count(x => x.DangChua > 0);

        var tongSoTu = statuses
            .Where(x => !string.IsNullOrWhiteSpace(x.Khu) && !string.IsNullOrWhiteSpace(x.Tu))
            .Select(x => (Khu: x.Khu.Trim(), Tu: x.Tu.Trim()))
            .Distinct()
            .Count();

        return new MortuarySummaryDto
        {
            TongSoKhuVuc = zones.Count,
            TongSoTu = tongSoTu,
            TongSoNgan = tongSoNgan,
            TongSucChua = statuses.Sum(x => Math.Max(0, x.SucChua)),
            SoLuongThiTheDangLuuGiu = statuses.Sum(x => Math.Max(0, x.DangChua)),
            SoNganDangDung = soNganDangDung,
            SoNganConTrong = soNganConTrong,
            ThoiGianCapNhat = DateTime.Now,
            ChiTietTheoKhu = zones
        };
    }

    private static bool IsCompartmentAvailable(StorageLocationStatusDto status)
    {
        if (string.Equals(status.TrangThaiViTri, "DangLuuGiu", StringComparison.OrdinalIgnoreCase))
            return false;

        if (string.Equals(status.TrangThaiViTri, "Trong", StringComparison.OrdinalIgnoreCase))
            return true;

        return status.DangChua < status.SucChua;
    }
}
