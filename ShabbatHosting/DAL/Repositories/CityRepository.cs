using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class CityRepository : ICityRepository
    {
        private readonly ShabbatHostingDbContext _context;

        public CityRepository(ShabbatHostingDbContext context)
        {
            _context = context;
        }

        public async Task<City?> GetByIdAsync(int id)
        {
            return await _context.Cities
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<City>> GetAllAsync()
        {
            return await _context.Cities
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<City?> GetByNameAsync(string name)
        {
            return await _context.Cities
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Name == name);
        }

        public async Task<City> AddAsync(City city)
        {
            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();
            return city;
        }

        public async Task<City?> UpdateAsync(City city)
        {
            var existing = await _context.Cities.FindAsync(city.Id);
            if (existing == null)
                return null;

            existing.Name = city.Name;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Cities.FindAsync(id);
            if (existing == null)
                return false;

            _context.Cities.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}