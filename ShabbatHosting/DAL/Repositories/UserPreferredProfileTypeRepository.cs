using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UserPreferredProfileTypeRepository : IUserPreferredProfileTypeRepository
    {
        private readonly ShabbatHostingDbContext _context;

        public UserPreferredProfileTypeRepository(ShabbatHostingDbContext context)
        {
            _context = context;
        }

        public async Task<List<int>> GetPreferredProfileTypeIdsByUserIdAsync(int userId)
        {
            return await _context.UserPreferredProfileTypes
                .AsNoTracking()
                .Where(up => up.UserId == userId)
                .Select(up => up.ProfileTypeId)
                .ToListAsync();
        }

        public async Task SetPreferredProfileTypesAsync(int userId, List<int> profileTypeIds)
        {
            var current = await _context.UserPreferredProfileTypes
                .Where(up => up.UserId == userId)
                .ToListAsync();

            _context.UserPreferredProfileTypes.RemoveRange(current);

            var newLinks = profileTypeIds
                .Distinct()
                .Select(ptId => new UserPreferredProfileType
                {
                    UserId = userId,
                    ProfileTypeId = ptId
                });

            await _context.UserPreferredProfileTypes.AddRangeAsync(newLinks);
            await _context.SaveChangesAsync();
        }
    }
}