using Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IRequestsRepository
    {
        Task<Request?> GetRequestByIdAsync(int id);
        Task<List<Request>> GetRequestsByGuestAsync(int guestId);
        Task<List<Request>> GetRequestsByOfferAsync(int offerId, int hostId);
        Task<List<Request>> GetOpenGeneralRequestsAsync(DateOnly fromDate);
        Task<List<Request>> GetApprovedRequestsByUserAsync(int userId);
        Task<List<Request>> AddRequestsAsync(List<Request> requests);
        Task<List<Request>> GetActiveRequestsByGuestForOccasionAsync(int guestId, int occasionId);
        Task<bool> GuestHasActiveRequestForOfferAsync(int guestId,int offerId);
        Task<bool> GuestHasApprovedRequestForOccasionAsync(int guestId, int occasionId);
        Task<List<Request>> GetBlockingRequestsForGuestAsync(int guestId, List<int> occasionIds);
        Task<List<Request>> GetRequestsForOfferByStatusesAsync(int offerId, params RequestStatus[] statuses);
        Task SaveChangesAsync();
    }
}
