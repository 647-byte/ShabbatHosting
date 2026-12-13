using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class LanguageRepository : ILanguageRepository
    {
        private readonly ShabbatHostingDbContext _context;

        public LanguageRepository(ShabbatHostingDbContext context)
        {
            _context = context;
        }

        public async Task<Language?> GetByIdAsync(int id)
        {
            return await _context.Languages
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<List<Language>> GetAllAsync()
        {
            return await _context.Languages
                .AsNoTracking()
                .OrderBy(l => l.Name)
                .ToListAsync();
        }

        public async Task<Language?> GetByNameAsync(string name)
        {
            return await _context.Languages
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Name == name);
        }

        public async Task<Language> AddAsync(Language language)
        {
            await _context.Languages.AddAsync(language);
            await _context.SaveChangesAsync();
            return language;
        }

        public async Task<Language?> UpdateAsync(Language language)
        {
            var existing = await _context.Languages.FindAsync(language.Id);
            if (existing == null)
                return null;

            existing.Name = language.Name;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Languages.FindAsync(id);
            if (existing == null)
                return false;

            _context.Languages.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}