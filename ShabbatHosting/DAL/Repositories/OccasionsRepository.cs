using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DAL.Entities;
using DAL.Repositories.Interfaces;
namespace DAL.Repositories
{
    public class OccasionsRepository:IOccasionsRepository
    {
        private readonly ShabbatHostingDbContext _dbContext;
        public OccasionsRepository(ShabbatHostingDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task<List<Occasion>> GetOccasionsAsync(DateOnly fromDate)
        {
            return await _dbContext.Occasions.Where(o=>o.StartDate>=fromDate).OrderBy(o => o.StartDate).ToListAsync();
        }
        public async Task<Occasion?> GetOccasionByIdAsync(int id)
        {
            return await _dbContext.Occasions.FirstOrDefaultAsync(o=>o.Id == id);
        }
        public async Task<List<Occasion>> GetOccasionsByIdsAsync(List<int> ids)
        {
            return await _dbContext.Occasions
                .Where(o => ids.Contains(o.Id))
                .ToListAsync();
        }
    }
}
