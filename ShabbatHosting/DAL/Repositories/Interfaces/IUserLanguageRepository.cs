namespace DAL.Repositories.Interfaces
{
    public interface IUserLanguageRepository
    {
        Task<List<int>> GetLanguageIdsByUserIdAsync(int userId);
        Task SetLanguagesAsync(int userId, List<int> languageIds);
    }
}