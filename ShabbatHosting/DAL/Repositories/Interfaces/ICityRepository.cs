using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface ICityRepository
    {
        Task<City?> GetByIdAsync(int id);
        Task<List<City>> GetAllAsync();
        Task<City?> GetByNameAsync(string name);
        Task<City> AddAsync(City city);
        Task<City?> UpdateAsync(City city);
        Task<bool> DeleteAsync(int id);
    }
}