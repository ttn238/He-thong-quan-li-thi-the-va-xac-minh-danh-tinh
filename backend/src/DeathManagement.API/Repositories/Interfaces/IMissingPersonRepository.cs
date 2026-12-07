using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;

namespace DeathManagement.API.Repositories.Interfaces;

public interface IMissingPersonRepository
{
    Task<MissingPerson?> GetByIdAsync(long id, bool includeRelatives = true);
    Task<(List<MissingPerson> Items, int Total)> GetPagedListAsync(string? keyword = null, string? status = null, int page = 1, int pageSize = 20);
    Task<(List<MissingPerson> Items, int Total)> FilterAsync(MissingPersonFilterRequest filter, long? currentUserId = null, bool isOwnScope = false);
    Task<MissingPerson> CreateAsync(MissingPerson entity, List<UpdateRelativeDto>? relatives, long? userId);
    Task UpdateAsync(MissingPerson entity, List<UpdateRelativeDto> relatives, long? userId);
    Task UpdateCharacteristicsAsync(long id, decimal? chieuCao, string? dacDiemNhanDang, long? userId);
    Task ChangeStatusAsync(long id, string newStatus, string? reason, long? userId);
    Task<bool> IsValidStatusTransitionAsync(string currentStatus, string newStatus);
    Task<MissingPersonDetailDto?> GetDetailByIdAsync(
        long maHoSoMatTich,
        long maTaiKhoan,
        bool coQuyenXemHinhAnh,
        bool coQuyenXemDoiSanh);

}
