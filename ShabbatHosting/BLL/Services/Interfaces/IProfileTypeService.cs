using DTO.ProfileType;

namespace BLL.Services.Interfaces
{
    public interface IProfileTypeService
    {
        Task<ProfileTypeGetDto?> GetByIdAsync(int id);
        Task<List<ProfileTypeGetDto>> GetAllAsync();
        Task<List<ProfileTypeGetDto>> GetForHostsAsync();
        Task<List<ProfileTypeGetDto>> GetForGuestsAsync();
        Task<ProfileTypeGetDto> CreateAsync(ProfileTypeCreateDto dto);
        Task<ProfileTypeGetDto?> UpdateAsync(ProfileTypeUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}