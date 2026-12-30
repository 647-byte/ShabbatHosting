using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using DTO.Feedback;

namespace BLL.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepository _feedbackRepository;

        public FeedbackService(IFeedbackRepository feedbackRepository)
        {
            _feedbackRepository = feedbackRepository;
        }

        public async Task<FeedbackGetDto?> GetByIdAsync(int id)
        {
            var item = await _feedbackRepository.GetByIdAsync(id);
            return item == null ? null : MapToGetDto(item);
        }

        public async Task<List<FeedbackGetDto>> GetAllAsync()
        {
            var items = await _feedbackRepository.GetAllAsync();
            return items.Select(MapToGetDto).ToList();
        }

        public async Task<List<FeedbackGetDto>> GetByRequestIdAsync(int requestId)
        {
            var items = await _feedbackRepository.GetByRequestIdAsync(requestId);
            return items.Select(MapToGetDto).ToList();
        }

        public async Task<List<FeedbackGetDto>> GetByAuthorIdAsync(int authorId)
        {
            var items = await _feedbackRepository.GetByAuthorIdAsync(authorId);
            return items.Select(MapToGetDto).ToList();
        }

        public async Task<FeedbackGetDto> CreateAsync(FeedbackCreateDto dto)
        {
            var created = await _feedbackRepository.AddAsync(new Feedback
            {
                RequestId = dto.RequestId,
                AuthorId = dto.AuthorId,
                Comment = dto.Comment.Trim(),
                CreatedAt = DateTime.UtcNow
            });

            var full = await _feedbackRepository.GetByIdAsync(created.Id) ?? created;
            return MapToGetDto(full);
        }

        public async Task<FeedbackGetDto?> UpdateAsync(FeedbackUpdateDto dto)
        {
            var updated = await _feedbackRepository.UpdateAsync(new Feedback
            {
                Id = dto.Id,
                Comment = dto.Comment.Trim()
            });

            if (updated == null)
                return null;

            var full = await _feedbackRepository.GetByIdAsync(updated.Id) ?? updated;
            return MapToGetDto(full);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _feedbackRepository.DeleteAsync(id);
        }

        private static FeedbackGetDto MapToGetDto(Feedback feedback) => new()
        {
            Id = feedback.Id,
            RequestId = feedback.RequestId,
            AuthorId = feedback.AuthorId,
            AuthorName = feedback.Author?.FullName,
            Comment = feedback.Comment,
            CreatedAt = feedback.CreatedAt
        };
    }
}