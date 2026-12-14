using BLL.Services.Interfaces;
using DAL.Repositories.Interfaces;

namespace BLL.Services
{
    public class UserPreferredProfileTypeService : IUserPreferredProfileTypeService
    {
        private readonly IUserPreferredProfileTypeRepository _userPreferredProfileTypeRepository;
        private readonly IUserRepository _userRepository;

        public UserPreferredProfileTypeService(
            IUserPreferredProfileTypeRepository userPreferredProfileTypeRepository,
            IUserRepository userRepository)
        {
            _userPreferredProfileTypeRepository = userPreferredProfileTypeRepository;
            _userRepository = userRepository;
        }

        public async Task<List<int>> GetPreferredProfileTypeIdsByUserIdAsync(int userId)
        {
            return await _userPreferredProfileTypeRepository.GetPreferredProfileTypeIdsByUserIdAsync(userId);
        }

        public async Task SetPreferredProfileTypesAsync(int userId, List<int> profileTypeIds)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"משתמש עם מזהה {userId} לא נמצא.");

            await _userPreferredProfileTypeRepository.SetPreferredProfileTypesAsync(userId, profileTypeIds);
        }
    }
}