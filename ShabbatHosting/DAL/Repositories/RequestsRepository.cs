using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Entities;
using DAL.Enums;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace DAL.Repositories
{
    public class RequestsRepository:IRequestsRepository
    {
        private readonly ShabbatHostingDbContext _dbcontext;
        public RequestsRepository(ShabbatHostingDbContext dbcontext)
        {
            this._dbcontext = dbcontext;
        }
        public async Task<Request?> GetRequestByIdAsync(int id)
        {
            return await _dbcontext.Requests
                .Include(r => r.Guest)
                .Include(r => r.Offer)
                .Include(r => r.Occasion)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<List<Request>> GetRequestsByGuestAsync(int guestId)
        {
            return await _dbcontext.Requests
                .Where(r => r.GuestId == guestId)
                .Include(r => r.Offer).ThenInclude(o => o.Host).ThenInclude(h=>h.City)
                .Include(r => r.Occasion)
                .OrderBy(r => r.Occasion.StartDate)
                .ToListAsync();
        }
        public async Task<List<Request>> GetRequestsByOfferAsync(int offerId)
        {
            return await _dbcontext.Requests
                .Where(r => r.OfferId == offerId)
                .Include(r => r.Guest)
                .ToListAsync();
        }
        public async Task<List<Request>> GetOpenGeneralRequestsAsync(DateOnly fromDate)
        {
            return await _dbcontext.Requests
                .Include(r => r.Occasion)
                .Include(r => r.Guest).ThenInclude(g => g.City)
                .Include(r => r.Guest).ThenInclude(g => g.ProfileType)
                .Where(r => r.Status == RequestStatus.Open
                         && r.Occasion.StartDate >= fromDate)
                .OrderBy(r => r.Occasion.StartDate)
                .ToListAsync();
        }
        public async Task<List<Request>> GetApprovedRequestsByUserAsync(int userId)
        {
            return await _dbcontext.Requests
                .Where(r => r.Status == RequestStatus.Approved && (r.GuestId == userId || r.Offer!.HostId == userId))
                .Include(r => r.Guest).ThenInclude(g=>g.City)
                .Include(r => r.Offer).ThenInclude(o => o!.Host).ThenInclude(h => h.City)
                .Include(r=>r.Occasion)
                .OrderBy(r => r.Occasion.StartDate)
                .ToListAsync();
        }
        public async Task<List<Request>> AddRequestsAsync(List<Request> requests)
        {
            await _dbcontext.AddRangeAsync(requests);
            await _dbcontext.SaveChangesAsync();
            return requests;
        }
        public async Task<Request> UpdateRequestAsync(Request request)
        {
            _dbcontext.Update(request);
            await _dbcontext.SaveChangesAsync();
            return request;
        }
        public async Task<List<Request>> GetActiveRequestsForOfferAsync(int offerId)
        {
            return await _dbcontext.Requests
                .Where(r => r.OfferId == offerId &&
                (r.Status == RequestStatus.Pending || r.Status == RequestStatus.Invited))
                .ToListAsync();
        }
        public async Task<List<Request>> GetActiveRequestsByGuestForOccasionAsync(int guestId, int occasionId)
        {
            return await _dbcontext.Requests
                .Where(r => r.GuestId == guestId &&
                 r.OccasionId == occasionId &&
                 (r.Status == RequestStatus.Open || r.Status == RequestStatus.Invited || r.Status == RequestStatus.Pending))
                .ToListAsync();
        }
        public async Task<bool> GuestHasActiveRequestForOfferAsync(int guestId,int offerId)
        {
            return await _dbcontext.Requests
                .AnyAsync(r => r.GuestId == guestId && r.OfferId == offerId &&
                (r.Status == RequestStatus.Approved || r.Status == RequestStatus.Invited || r.Status == RequestStatus.Pending));
        }
        public async Task<bool> GuestHasOpenGeneralRequestAsync(int guestId, int occasionId)
        {
            return await _dbcontext.Requests
                .AnyAsync(r => r.GuestId == guestId &&
                r.OccasionId == occasionId &&
                r.OfferId == null &&
                (r.Status == RequestStatus.Open));
        }
        public async Task<bool> GuestHasApprovedRequestForOccasionAsync(int guestId, int occasionId)
        {
            return await _dbcontext.Requests
                .AnyAsync(r => r.GuestId == guestId &&
                r.OccasionId == occasionId &&
                r.Status == RequestStatus.Approved);
        }
        public async Task SaveChangesAsync()
        {
            await _dbcontext.SaveChangesAsync();
        }
    }
}
