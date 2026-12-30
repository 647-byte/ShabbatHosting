using BLL.Services.Interfaces;
using DAL.Repositories.Interfaces;

namespace BLL.Services
{
    public class UserLanguageService : IUserLanguageService
    {
        private readonly IUserLanguageRepository _userLanguageRepository;
        private readonly IUserRepository _userRepository;

        public UserLanguageService(
            IUserLanguageRepository userLanguageRepository,
            IUserRepository userRepository)
        {
            _userLanguageRepository = userLanguageRepository;
            _userRepository = userRepository;
        }

        public async Task<List<int>> GetLanguageIdsByUserIdAsync(int userId)
        {
            return await _userLanguageRepository.GetLanguageIdsByUserIdAsync(userId);
        }

        public async Task SetLanguagesAsync(int userId, List<int> languageIds)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"משתמש עם מזהה {userId} לא נמצא.");

            await _userLanguageRepository.SetLanguagesAsync(userId, languageIds);
        }
    }
}