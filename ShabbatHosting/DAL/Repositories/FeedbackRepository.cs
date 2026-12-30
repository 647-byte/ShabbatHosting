using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly ShabbatHostingDbContext _context;

        public FeedbackRepository(ShabbatHostingDbContext context)
        {
            _context = context;
        }

        public async Task<Feedback?> GetByIdAsync(int id)
        {
            return await _context.Feedback
                .AsNoTracking()
                .Include(f => f.Author)
                .Include(f => f.Request)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<List<Feedback>> GetAllAsync()
        {
            return await _context.Feedback
                .AsNoTracking()
                .Include(f => f.Author)
                .Include(f => f.Request)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Feedback>> GetByRequestIdAsync(int requestId)
        {
            return await _context.Feedback
                .AsNoTracking()
                .Include(f => f.Author)
                .Where(f => f.RequestId == requestId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Feedback>> GetByAuthorIdAsync(int authorId)
        {
            return await _context.Feedback
                .AsNoTracking()
                .Include(f => f.Request)
                .Where(f => f.AuthorId == authorId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<Feedback> AddAsync(Feedback feedback)
        {
            await _context.Feedback.AddAsync(feedback);
            await _context.SaveChangesAsync();
            return feedback;
        }

        public async Task<Feedback?> UpdateAsync(Feedback feedback)
        {
            var existing = await _context.Feedback.FindAsync(feedback.Id);
            if (existing == null)
                return null;

            existing.Comment = feedback.Comment;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Feedback.FindAsync(id);
            if (existing == null)
                return false;

            _context.Feedback.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}