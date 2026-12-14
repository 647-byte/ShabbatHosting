using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using DTO.ProfileType;

namespace BLL.Services
{
    public class ProfileTypeService : IProfileTypeService
    {
        private readonly IProfileTypeRepository _profileTypeRepository;

        public ProfileTypeService(IProfileTypeRepository profileTypeRepository)
        {
            _profileTypeRepository = profileTypeRepository;
        }

        public async Task<ProfileTypeGetDto?> GetByIdAsync(int id)
        {
            var profileType = await _profileTypeRepository.GetByIdAsync(id);
            return profileType == null ? null : MapToGetDto(profileType);
        }

        public async Task<List<ProfileTypeGetDto>> GetAllAsync()
        {
            var items = await _profileTypeRepository.GetAllAsync();
            return items.Select(MapToGetDto).ToList();
        }

        public async Task<List<ProfileTypeGetDto>> GetForHostsAsync()
        {
            var items = await _profileTypeRepository.GetForHostsAsync();
            return items.Select(MapToGetDto).ToList();
        }

        public async Task<List<ProfileTypeGetDto>> GetForGuestsAsync()
        {
            var items = await _profileTypeRepository.GetForGuestsAsync();
            return items.Select(MapToGetDto).ToList();
        }

        public async Task<ProfileTypeGetDto> CreateAsync(ProfileTypeCreateDto dto)
        {
            ValidateRoleFlags(dto.ForHost, dto.ForGuest);

            var created = await _profileTypeRepository.AddAsync(new ProfileType
            {
                Name = dto.Name.Trim(),
                ForHost = dto.ForHost,
                ForGuest = dto.ForGuest,
                IsFamily = dto.IsFamily
            });

            return MapToGetDto(created);
        }

        public async Task<ProfileTypeGetDto?> UpdateAsync(ProfileTypeUpdateDto dto)
        {
            ValidateRoleFlags(dto.ForHost, dto.ForGuest);

            var updated = await _profileTypeRepository.UpdateAsync(new ProfileType
            {
                Id = dto.Id,
                Name = dto.Name.Trim(),
                ForHost = dto.ForHost,
                ForGuest = dto.ForGuest,
                IsFamily = dto.IsFamily
            });

            return updated == null ? null : MapToGetDto(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _profileTypeRepository.DeleteAsync(id);
        }

        private static void ValidateRoleFlags(bool forHost, bool forGuest)
        {
            if (!forHost && !forGuest)
                throw new ArgumentException("סוג פרופיל חייב להיות מיועד למארחים, למתארחים או לשניהם.");
        }

        private static ProfileTypeGetDto MapToGetDto(ProfileType profileType) => new()
        {
            Id = profileType.Id,
            Name = profileType.Name,
            ForHost = profileType.ForHost,
            ForGuest = profileType.ForGuest,
            IsFamily = profileType.IsFamily
        };
    }
}