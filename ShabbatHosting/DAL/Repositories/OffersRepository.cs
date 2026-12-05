using DAL.Entities;
using DAL.Enums;
using DAL.Filters;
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
                .Include(o => o.Occasion).
                Include(o => o.Host).ThenInclude(h => h.City)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
        public async Task<List<Offer>> GetOffersByHostAsync(int hostId)
        {
            return await _dbContext.Offers.
                Where(o => o.HostId == hostId && o.Status != OfferStatus.Cancelled)
                .Include(o => o.Occasion)
                .OrderBy(o => o.Occasion.StartDate)
                .ToListAsync();
        }
        public async Task<List<Offer>> SearchOffersAsync(OfferSearchFilter filters)
        {
            IQueryable<Offer> result = _dbContext.Offers
                .Include(o => o.Occasion)
                .Include(o => o.Host).ThenInclude(h => h.City)
                .Where(o => o.Status == OfferStatus.Open &&
                o.Occasion.StartDate >= filters.FromDate);
            if (filters.GuestComposition != null)
            {
                result = filters.GuestComposition switch
                {
                    GuestComposition.Male => result.Where(o => o.AcceptsMale),
                    GuestComposition.Female => result.Where(o => o.AcceptsFemale),
                    _ => result.Where(o => o.AcceptsFamily)
                };
            }
            if (filters.PeopleCount != null)
                result = result.Where(o => o.Capacity >= filters.PeopleCount);

            if (filters.HostProfileTypeIds != null && filters.HostProfileTypeIds.Count > 0) 
                result = result.Where(o => filters.HostProfileTypeIds.
                Contains(o.Host.ProfileTypeId.Value));

            if (filters.CityId != null)
                result = result.Where(o => o.Host.CityId == filters.CityId);

            if (filters.OccasionId != null)
                result = result.Where(o => o.OccasionId == filters.OccasionId);

            if (filters.WantsFridayNight)
                result = result.Where(o => o.HasFridayNight);

            if (filters.WantsShabbatDay)
                result = result.Where(o => o.HasShabbatDay);

            if (filters.WantsSeudaShlishit)
                result = result.Where(o => o.HasSeudaShlishit);

            if (filters.NeedsLodging)
                result = result.Where(o => o.IncludesLodging);
            return await result.
                OrderBy(o => o.Occasion.StartDate).
                ToListAsync();

        }
        public async Task<bool> HostHasOfferForOccasionAsync(int hostId,int occasionId)
        {
            return await _dbContext.Offers
                .AnyAsync(o => o.HostId == hostId &&
                o.OccasionId == occasionId &&
                o.Status != OfferStatus.Cancelled);    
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
    }
}
