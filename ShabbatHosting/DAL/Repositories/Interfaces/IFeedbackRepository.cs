using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IFeedbackRepository
    {
        Task<Feedback?> GetByIdAsync(int id);
        Task<List<Feedback>> GetAllAsync();
        Task<List<Feedback>> GetByRequestIdAsync(int requestId);
        Task<List<Feedback>> GetByAuthorIdAsync(int authorId);
        Task<Feedback> AddAsync(Feedback feedback);
        Task<Feedback?> UpdateAsync(Feedback feedback);
        Task<bool> DeleteAsync(int id);
    }
}