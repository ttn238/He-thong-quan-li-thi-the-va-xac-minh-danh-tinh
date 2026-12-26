using DeathManagement.API.DTOs.Citizen;

namespace DeathManagement.API.Services.Interfaces;

public interface ICitizenService
{
    Task<List<CitizenProfileDto>> GetAllAsync(string? keyword = null, string? gioiTinh = null, string? trangThai = null);
    Task<CitizenProfileDto?> GetByIdAsync(long id);
    Task<CitizenProfileDto?> GetByCccdAsync(string cccd);
    Task<CitizenProfileDto> CreateAsync(CreateCitizenRequest req);
    Task<CitizenProfileDto> UpdateAsync(long id, UpdateCitizenRequest req);
    Task DeleteAsync(long id);
    Task<CitizenProfileDto> UpdateStatusAsync(long id, string trangThai);
    Task<List<CitizenMatchResultDto>> MatchBodyWithCitizensAsync(long bodyId);
}

