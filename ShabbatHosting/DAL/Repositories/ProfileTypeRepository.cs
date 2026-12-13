using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ProfileTypeRepository : IProfileTypeRepository
    {
        private readonly ShabbatHostingDbContext _context;

        public ProfileTypeRepository(ShabbatHostingDbContext context)
        {
            _context = context;
        }

        public async Task<ProfileType?> GetByIdAsync(int id)
        {
            return await _context.ProfileTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<ProfileType>> GetAllAsync()
        {
            return await _context.ProfileTypes
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        public async Task<List<ProfileType>> GetForHostsAsync()
        {
            return await _context.ProfileTypes
                .AsNoTracking()
                .Where(p => p.ForHost)
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        public async Task<List<ProfileType>> GetForGuestsAsync()
        {
            return await _context.ProfileTypes
                .AsNoTracking()
                .Where(p => p.ForGuest)
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        public async Task<ProfileType> AddAsync(ProfileType profileType)
        {
            await _context.ProfileTypes.AddAsync(profileType);
            await _context.SaveChangesAsync();
            return profileType;
        }

        public async Task<ProfileType?> UpdateAsync(ProfileType profileType)
        {
            var existing = await _context.ProfileTypes.FindAsync(profileType.Id);
            if (existing == null)
                return null;

            existing.Name = profileType.Name;
            existing.ForHost = profileType.ForHost;
            existing.ForGuest = profileType.ForGuest;
            existing.IsFamily = profileType.IsFamily;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.ProfileTypes.FindAsync(id);
            if (existing == null)
                return false;

            _context.ProfileTypes.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}