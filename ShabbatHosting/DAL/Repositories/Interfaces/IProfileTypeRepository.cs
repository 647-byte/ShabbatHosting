using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IProfileTypeRepository
    {
        Task<ProfileType?> GetByIdAsync(int id);
        Task<List<ProfileType>> GetAllAsync();
        Task<List<ProfileType>> GetForHostsAsync();
        Task<List<ProfileType>> GetForGuestsAsync();
        Task<ProfileType> AddAsync(ProfileType profileType);
        Task<ProfileType?> UpdateAsync(ProfileType profileType);
        Task<bool> DeleteAsync(int id);
    }
}