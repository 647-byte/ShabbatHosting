using DTO.City;

namespace BLL.Services.Interfaces
{
    public interface ICityService
    {
        Task<CityGetDto?> GetByIdAsync(int id);
        Task<List<CityGetDto>> GetAllAsync();
        Task<CityGetDto> CreateAsync(CityCreateDto dto);
        Task<CityGetDto?> UpdateAsync(CityUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}