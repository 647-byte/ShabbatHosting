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
        private readonly ShabbatHostingDbContext _dbContext;
        public RequestsRepository(ShabbatHostingDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task<Request?> GetRequestByIdAsync(int id)
        {
            return await _dbContext.Requests
                .Include(r => r.Guest)
                .Include(r => r.Offer)
                .Include(r => r.Occasion)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<List<Request>> GetRequestsByGuestAsync(int guestId)
        {
            return await _dbContext.Requests
                .Where(r => r.GuestId == guestId)
                .Include(r => r.Offer).ThenInclude(o => o!.Host).ThenInclude(h=>h.City)
                .Include(r => r.Occasion)
                .OrderBy(r => r.Occasion.StartDate)
                .ToListAsync();
        }
        public async Task<List<Request>> GetRequestsByOfferAsync(int offerId, int hostId)
        {
            return await _dbContext.Requests
                .Where(r => r.OfferId == offerId && r.Offer!.HostId == hostId)
                .Include(r => r.Guest).ThenInclude(g => g.City)
                .Include(r => r.Guest).ThenInclude(g => g.ProfileType)
                .Include(r => r.Occasion)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();
        }
        public async Task<List<Request>> GetOpenGeneralRequestsAsync(DateOnly fromDate)
        {
            return await _dbContext.Requests
                .Include(r => r.Occasion)
                .Include(r => r.Guest).ThenInclude(g => g.City)
                .Include(r => r.Guest).ThenInclude(g => g.ProfileType)
                .Where(r => r.Status == RequestStatus.Open
                         && r.Occasion.StartDate >= fromDate
                         && r.OfferId == null)
                .OrderBy(r => r.Occasion.StartDate)
                .ToListAsync();
        }
        public async Task<List<Request>> GetApprovedRequestsByUserAsync(int userId)
        {
            return await _dbContext.Requests
                .Where(r => r.Status == RequestStatus.Approved && (r.GuestId == userId || r.Offer!.HostId == userId))
                .Include(r => r.Guest).ThenInclude(g=>g.City)
                .Include(r => r.Offer).ThenInclude(o => o!.Host).ThenInclude(h => h.City)
                .Include(r=>r.Occasion)
                .OrderBy(r => r.Occasion.StartDate)
                .ToListAsync();
        }
        public async Task<List<Request>> AddRequestsAsync(List<Request> requests)
        {
            await _dbContext.AddRangeAsync(requests);
            await _dbContext.SaveChangesAsync();
            return requests;
        }
        public async Task<Request> UpdateRequestAsync(Request request)
        {
            _dbContext.Update(request);
            await _dbContext.SaveChangesAsync();
            return request;
        }
        public async Task<List<Request>> GetActiveRequestsForOfferAsync(int offerId)
        {
            return await _dbContext.Requests
                .Where(r => r.OfferId == offerId &&
                (r.Status == RequestStatus.Pending || r.Status == RequestStatus.Invited))
                .ToListAsync();
        }
        public async Task<List<Request>> GetActiveRequestsByGuestForOccasionAsync(int guestId, int occasionId)
        {
            return await _dbContext.Requests
                .Where(r => r.GuestId == guestId &&
                 r.OccasionId == occasionId &&
                 (r.Status == RequestStatus.Open || r.Status == RequestStatus.Invited || r.Status == RequestStatus.Pending))
                .ToListAsync();
        }
        public async Task<bool> GuestHasActiveRequestForOfferAsync(int guestId,int offerId)
        {
            return await _dbContext.Requests
                .AnyAsync(r => r.GuestId == guestId && r.OfferId == offerId &&
                (r.Status == RequestStatus.Approved || r.Status == RequestStatus.Invited || r.Status == RequestStatus.Pending));
        }
        
        public async Task<bool> GuestHasApprovedRequestForOccasionAsync(int guestId, int occasionId)
        {
            return await _dbContext.Requests
                .AnyAsync(r => r.GuestId == guestId &&
                r.OccasionId == occasionId &&
                r.Status == RequestStatus.Approved);
        }
        public async Task<List<Request>> GetBlockingRequestsForGuestAsync(int guestId, List<int> occasionIds)
        {
            return await _dbContext.Requests
                .Where(r => r.GuestId == guestId
                && occasionIds.Contains(r.OccasionId)
                && ((r.OfferId == null && r.Status == RequestStatus.Open)
                || r.Status == RequestStatus.Approved))
                .ToListAsync();
        }
        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
