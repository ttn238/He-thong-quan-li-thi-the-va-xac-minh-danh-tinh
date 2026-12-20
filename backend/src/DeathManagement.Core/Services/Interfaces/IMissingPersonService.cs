using DeathManagement.API.DTOs.MissingPerson;

namespace DeathManagement.API.Services.Interfaces;

public interface IMissingPersonService
{
    Task<MissingPersonDto?> GetSummaryByIdAsync(long id);
    Task<(List<MissingPersonDto> Items, int Total)> GetPagedListAsync(string? keyword = null, string? status = null, int page = 1, int pageSize = 20);
    Task<(List<MissingPersonDto> Items, int Total)> FilterAsync(MissingPersonFilterRequest request);
    Task<MissingPersonDto> CreateAsync(CreateMissingPersonRequest request);
    Task<MissingPersonDto> UpdateAsync(long id, UpdateMissingPersonRequest request);
    Task<MissingPersonDto> UpdateCharacteristicsAsync(long id, UpdateMissingPersonCharacteristicsRequest request);
    Task<MissingPersonDto> ChangeStatusAsync(long id, string newStatus, string? reason = null);
    Task<MissingPersonDetailDto?> GetByIdAsync(long id);
}
