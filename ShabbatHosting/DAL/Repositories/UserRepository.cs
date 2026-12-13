using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ShabbatHostingDbContext _context;

        public UserRepository(ShabbatHostingDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .Include(u => u.City)
                .Include(u => u.ProfileType)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .Include(u => u.City)
                .Include(u => u.ProfileType)
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .Include(u => u.City)
                .Include(u => u.ProfileType)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> UpdateAsync(User user)
        {
            var existing = await _context.Users.FindAsync(user.Id);
            if (existing == null)
                return null;

            existing.Email = user.Email;
            existing.PasswordHash = user.PasswordHash;
            existing.FullName = user.FullName;
            existing.Phone = user.Phone;
            existing.Role = user.Role;
            existing.AboutMe = user.AboutMe;
            existing.CityId = user.CityId;
            existing.Street = user.Street;
            existing.HouseNumber = user.HouseNumber;
            existing.PeopleCount = user.PeopleCount;
            existing.Lodging = user.Lodging;
            existing.ProfileTypeId = user.ProfileTypeId;
            existing.GuestComposition = user.GuestComposition;
            existing.AcceptsMale = user.AcceptsMale;
            existing.AcceptsFemale = user.AcceptsFemale;
            existing.AcceptsFamily = user.AcceptsFamily;
            existing.ApprovalStatus = user.ApprovalStatus;
            existing.IsActive = user.IsActive;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Users.FindAsync(id);
            if (existing == null)
                return false;

            _context.Users.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}