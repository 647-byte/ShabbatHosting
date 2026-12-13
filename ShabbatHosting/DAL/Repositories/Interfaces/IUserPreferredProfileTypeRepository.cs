namespace DAL.Repositories.Interfaces
{
    public interface IUserPreferredProfileTypeRepository
    {
        Task<List<int>> GetPreferredProfileTypeIdsByUserIdAsync(int userId);
        Task SetPreferredProfileTypesAsync(int userId, List<int> profileTypeIds);
    }
}