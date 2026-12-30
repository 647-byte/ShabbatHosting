using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using DTO.Language;

namespace BLL.Services
{
    public class LanguageService : ILanguageService
    {
        private readonly ILanguageRepository _languageRepository;

        public LanguageService(ILanguageRepository languageRepository)
        {
            _languageRepository = languageRepository;
        }

        public async Task<LanguageGetDto?> GetByIdAsync(int id)
        {
            var language = await _languageRepository.GetByIdAsync(id);
            return language == null ? null : MapToGetDto(language);
        }

        public async Task<List<LanguageGetDto>> GetAllAsync()
        {
            var languages = await _languageRepository.GetAllAsync();
            return languages.Select(MapToGetDto).ToList();
        }

        public async Task<LanguageGetDto> CreateAsync(LanguageCreateDto dto)
        {
            var normalizedName = dto.Name.Trim();
            var existing = await _languageRepository.GetByNameAsync(normalizedName);
            if (existing != null)
                throw new InvalidOperationException($"שפה בשם '{normalizedName}' כבר קיימת במערכת.");

            var created = await _languageRepository.AddAsync(new Language
            {
                Name = normalizedName
            });

            return MapToGetDto(created);
        }

        public async Task<LanguageGetDto?> UpdateAsync(LanguageUpdateDto dto)
        {
            var normalizedName = dto.Name.Trim();
            var existingWithSameName = await _languageRepository.GetByNameAsync(normalizedName);
            if (existingWithSameName != null && existingWithSameName.Id != dto.Id)
                throw new InvalidOperationException($"שפה בשם '{normalizedName}' כבר קיימת במערכת.");

            var updated = await _languageRepository.UpdateAsync(new Language
            {
                Id = dto.Id,
                Name = normalizedName
            });

            return updated == null ? null : MapToGetDto(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _languageRepository.DeleteAsync(id);
        }

        private static LanguageGetDto MapToGetDto(Language language) => new()
        {
            Id = language.Id,
            Name = language.Name
        };
    }
}