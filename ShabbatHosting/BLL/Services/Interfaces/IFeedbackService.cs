using DTO.Feedback;

namespace BLL.Services.Interfaces
{
    public interface IFeedbackService
    {
        Task<FeedbackGetDto?> GetByIdAsync(int id);
        Task<List<FeedbackGetDto>> GetAllAsync();
        Task<List<FeedbackGetDto>> GetByRequestIdAsync(int requestId);
        Task<List<FeedbackGetDto>> GetByAuthorIdAsync(int authorId);
        Task<FeedbackGetDto> CreateAsync(FeedbackCreateDto dto);
        Task<FeedbackGetDto?> UpdateAsync(FeedbackUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}