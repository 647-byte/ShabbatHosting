using DTO.Language;

namespace BLL.Services.Interfaces
{
    public interface ILanguageService
    {
        Task<LanguageGetDto?> GetByIdAsync(int id);
        Task<List<LanguageGetDto>> GetAllAsync();
        Task<LanguageGetDto> CreateAsync(LanguageCreateDto dto);
        Task<LanguageGetDto?> UpdateAsync(LanguageUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}