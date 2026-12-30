namespace BLL.Services.Interfaces
{
    public interface IUserLanguageService
    {
        Task<List<int>> GetLanguageIdsByUserIdAsync(int userId);
        Task SetLanguagesAsync(int userId, List<int> languageIds);
    }
}