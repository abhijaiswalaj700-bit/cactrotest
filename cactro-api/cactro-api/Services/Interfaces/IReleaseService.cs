using cactro_api.DTOs;

namespace cactro_api.Services.Interfaces
{
    public interface IReleaseService
    {
        Task<List<ReleaseDto>> GetAllAsync();
        Task<ReleaseDto?> GetByIdAsync(int id);
        Task<ReleaseDto> CreateAsync(CreateReleaseDto dto);
        Task<ReleaseDto?> UpdateAsync(int id, UpdateReleaseDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
