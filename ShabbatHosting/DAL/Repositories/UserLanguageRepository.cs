using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UserLanguageRepository : IUserLanguageRepository
    {
        private readonly ShabbatHostingDbContext _context;

        public UserLanguageRepository(ShabbatHostingDbContext context)
        {
            _context = context;
        }

        public async Task<List<int>> GetLanguageIdsByUserIdAsync(int userId)
        {
            return await _context.UserLanguages
                .AsNoTracking()
                .Where(ul => ul.UserId == userId)
                .Select(ul => ul.LanguageId)
                .ToListAsync();
        }

        public async Task SetLanguagesAsync(int userId, List<int> languageIds)
        {
            var current = await _context.UserLanguages
                .Where(ul => ul.UserId == userId)
                .ToListAsync();

            _context.UserLanguages.RemoveRange(current);

            var newLinks = languageIds
                .Distinct()
                .Select(langId => new UserLanguage
                {
                    UserId = userId,
                    LanguageId = langId
                });

            await _context.UserLanguages.AddRangeAsync(newLinks);
            await _context.SaveChangesAsync();
        }
    }
}