using DeathManagement.API.DTOs.Storage;

namespace DeathManagement.API.Services.Interfaces;

/// <summary>
/// Dịch vụ tổng hợp thông tin nhà tang lễ / đơn vị lưu trữ và công suất kho chứa.
/// </summary>
public interface IMortuaryService
{
    /// <summary>
    /// Lấy báo cáo tổng quan công suất kho lưu trữ theo thời gian thực từ view v_TinhTrangViTri.
    /// </summary>
    Task<MortuarySummaryDto> GetOverviewAsync();
}
