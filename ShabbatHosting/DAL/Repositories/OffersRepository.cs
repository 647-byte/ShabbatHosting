using DAL.Entities;
using DAL.Enums;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAL.Repositories
{
    public class OffersRepository:IOffersRepository
    {
        private readonly ShabbatHostingDbContext _dbContext;
        public OffersRepository(ShabbatHostingDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task<Offer?> GetOfferByIdAsync(int id)
        {
            return await _dbContext.Offers
                .Include(o => o.Occasion)
                .Include(o => o.Host).ThenInclude(h => h.ProfileType)
                .Include(o => o.Host).ThenInclude(h => h.City)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
        public async Task<List<Offer>> GetOffersByHostAsync(int hostId)
        {
            return await _dbContext.Offers
                .Where(o => o.HostId == hostId && o.Status != OfferStatus.Cancelled)
                .Include(o => o.Occasion)
                .OrderBy(o => o.Occasion.StartDate)
                .ToListAsync();
        }
        public async Task<List<Offer>> GetAvailableOffersAsync(DateOnly fromDate)
        {
            return await _dbContext.Offers
                .Include(o => o.Occasion)
                .Include(o => o.Host).ThenInclude(h => h.City)
                .Include(o=>o.Host).ThenInclude(h=>h.ProfileType)
                .Where(o => o.Occasion.StartDate >= fromDate && o.Status == OfferStatus.Open)
                .OrderBy(o => o.Occasion.StartDate)
                .ToListAsync();
        }
        public async Task<List<Offer>> AddOffersAsync(List<Offer> offers)
        {
            await _dbContext.AddRangeAsync(offers);
            await _dbContext.SaveChangesAsync();
            return offers;
        }
        public async Task<Offer> UpdateOfferAsync(Offer offer)
        {
            _dbContext.Update(offer);
            await _dbContext.SaveChangesAsync();
            return offer;
        }
        public async Task<List<int>> GetOccasionIdsWithHostOffersAsync(int hostId,List<int> occasionIds)
        {
            return await _dbContext.Offers
                .Where(o=>o.HostId==hostId &&
                occasionIds.Contains(o.OccasionId) &&
                o.Status != OfferStatus.Cancelled)
                .Select(o => o.OccasionId)
                .ToListAsync();
        }
    }
}
