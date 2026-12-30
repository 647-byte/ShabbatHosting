using System.Security.Cryptography;
using System.Text;
using BLL.Services.Interfaces;
using DAL.Entities;
using Common.Enums;
using DAL.Repositories.Interfaces;
using DTO.User;

namespace BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserLanguageRepository _userLanguageRepository;
        private readonly IUserPreferredProfileTypeRepository _userPreferredProfileTypeRepository;

        public UserService(
            IUserRepository userRepository,
            IUserLanguageRepository userLanguageRepository,
            IUserPreferredProfileTypeRepository userPreferredProfileTypeRepository)
        {
            _userRepository = userRepository;
            _userLanguageRepository = userLanguageRepository;
            _userPreferredProfileTypeRepository = userPreferredProfileTypeRepository;
        }

        public async Task<UserGetDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return null;

            return await MapToGetDtoAsync(user);
        }

        public async Task<List<UserGetDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            var result = new List<UserGetDto>();

            foreach (var user in users)
            {
                result.Add(await MapToGetDtoAsync(user));
            }

            return result;
        }

        public async Task<UserGetDto> CreateAsync(UserCreateDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var existing = await _userRepository.GetByEmailAsync(normalizedEmail);
            if (existing != null)
                throw new InvalidOperationException($"משתמש עם האימייל '{normalizedEmail}' כבר קיים במערכת.");

            var userToCreate = new User
            {
                Email = normalizedEmail,
                PasswordHash = HashPassword(dto.Password),
                FullName = dto.FullName.Trim(),
                Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
                Role = dto.Role,
                AboutMe = string.IsNullOrWhiteSpace(dto.AboutMe) ? null : dto.AboutMe.Trim(),
                CityId = dto.CityId,
                Street = string.IsNullOrWhiteSpace(dto.Street) ? null : dto.Street.Trim(),
                HouseNumber = string.IsNullOrWhiteSpace(dto.HouseNumber) ? null : dto.HouseNumber.Trim(),
                PeopleCount = dto.PeopleCount,
                Lodging = dto.Lodging ?? false,
                ProfileTypeId = dto.ProfileTypeId,
                GuestComposition = dto.GuestComposition,
                AcceptsMale = dto.AcceptsMale,
                AcceptsFemale = dto.AcceptsFemale,
                AcceptsFamily = dto.AcceptsFamily,
                ApprovalStatus = ApprovalStatus.Pending,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _userRepository.AddAsync(userToCreate);

            await _userLanguageRepository.SetLanguagesAsync(created.Id, dto.LanguageIds);
            await _userPreferredProfileTypeRepository.SetPreferredProfileTypesAsync(created.Id, dto.PreferredProfileTypeIds);

            var fullUser = await _userRepository.GetByIdAsync(created.Id) ?? created;
            return await MapToGetDtoAsync(fullUser);
        }

        public async Task<UserGetDto?> UpdateAsync(UserUpdateDto dto)
        {
            var existing = await _userRepository.GetByIdAsync(dto.Id);
            if (existing == null)
                return null;

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var existingWithEmail = await _userRepository.GetByEmailAsync(normalizedEmail);
            if (existingWithEmail != null && existingWithEmail.Id != dto.Id)
                throw new InvalidOperationException($"משתמש עם האימייל '{normalizedEmail}' כבר קיים במערכת.");

            var passwordHash = string.IsNullOrWhiteSpace(dto.NewPassword)
                ? existing.PasswordHash
                : HashPassword(dto.NewPassword);

            var userToUpdate = new User
            {
                Id = dto.Id,
                Email = normalizedEmail,
                PasswordHash = passwordHash,
                FullName = dto.FullName.Trim(),
                Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
                Role = dto.Role,
                AboutMe = string.IsNullOrWhiteSpace(dto.AboutMe) ? null : dto.AboutMe.Trim(),
                CityId = dto.CityId,
                Street = string.IsNullOrWhiteSpace(dto.Street) ? null : dto.Street.Trim(),
                HouseNumber = string.IsNullOrWhiteSpace(dto.HouseNumber) ? null : dto.HouseNumber.Trim(),
                PeopleCount = dto.PeopleCount,
                Lodging = dto.Lodging ?? false,
                ProfileTypeId = dto.ProfileTypeId,
                GuestComposition = dto.GuestComposition,
                AcceptsMale = dto.AcceptsMale,
                AcceptsFemale = dto.AcceptsFemale,
                AcceptsFamily = dto.AcceptsFamily,
                ApprovalStatus = dto.ApprovalStatus,
                IsActive = dto.IsActive
            };

            var updated = await _userRepository.UpdateAsync(userToUpdate);
            if (updated == null)
                return null;

            await _userLanguageRepository.SetLanguagesAsync(dto.Id, dto.LanguageIds);
            await _userPreferredProfileTypeRepository.SetPreferredProfileTypesAsync(dto.Id, dto.PreferredProfileTypeIds);

            var fullUser = await _userRepository.GetByIdAsync(dto.Id) ?? updated;
            return await MapToGetDtoAsync(fullUser);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await _userLanguageRepository.SetLanguagesAsync(id, new List<int>());
            await _userPreferredProfileTypeRepository.SetPreferredProfileTypesAsync(id, new List<int>());
            return await _userRepository.DeleteAsync(id);
        }

        private async Task<UserGetDto> MapToGetDtoAsync(User user)
        {
            var languageIds = await _userLanguageRepository.GetLanguageIdsByUserIdAsync(user.Id);
            var preferredProfileTypeIds = await _userPreferredProfileTypeRepository.GetPreferredProfileTypeIdsByUserIdAsync(user.Id);

            return new UserGetDto
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                Role = user.Role,
                AboutMe = user.AboutMe,
                CityId = user.CityId,
                CityName = user.City?.Name,
                Street = user.Street,
                HouseNumber = user.HouseNumber,
                PeopleCount = user.PeopleCount,
                Lodging = user.Lodging,
                ProfileTypeId = user.ProfileTypeId,
                ProfileTypeName = user.ProfileType?.Name,
                GuestComposition = user.GuestComposition,
                AcceptsMale = user.AcceptsMale,
                AcceptsFemale = user.AcceptsFemale,
                AcceptsFamily = user.AcceptsFamily,
                ApprovalStatus = user.ApprovalStatus,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LanguageIds = languageIds,
                PreferredProfileTypeIds = preferredProfileTypeIds
            };
        }

        private static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}