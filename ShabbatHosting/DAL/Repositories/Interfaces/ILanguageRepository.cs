using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface ILanguageRepository
    {
        Task<Language?> GetByIdAsync(int id);
        Task<List<Language>> GetAllAsync();
        Task<Language?> GetByNameAsync(string name);
        Task<Language> AddAsync(Language language);
        Task<Language?> UpdateAsync(Language language);
        Task<bool> DeleteAsync(int id);
    }
}