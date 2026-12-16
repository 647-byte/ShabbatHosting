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
        private ShabbatHostingDbContext context;
        public OccasionsRepository(ShabbatHostingDbContext context)
        {
            this.context = context;
        }
        public async Task<List<Occasion>> GetOccasionsAsync(DateOnly fromDate)
        {
            return await context.Occasions.Where(o=>o.StartDate>=fromDate).OrderBy(o => o.StartDate).ToListAsync();
        }
        public async Task<Occasion?> GetOccasionByIdAsync(int id)
        {
            return await context.Occasions.FirstOrDefaultAsync(o=>o.Id == id);
        }
    }
}
