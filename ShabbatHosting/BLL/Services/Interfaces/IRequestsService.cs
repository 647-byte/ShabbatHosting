using DTO.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Interfaces
{
    public interface IRequestsService
    {
        Task<List<RequestDto>> GetRequestsByGuestAsync(int guestId);
        Task<List<RequestDto>> GetRequestsByOfferAsync(int offerId, int hostId);
        Task<List<RequestDto>> GetOpenGeneralRequestsAsync();
        Task<List<ApprovedHostingDto>> GetApprovedRequestsByUserAsync(int userId);
        Task<List<RequestDto>> CreateGeneralRequestsAsync(int guestId, CreateGeneralRequestDto dto);
        Task<RequestDto> CreateRequestForOfferAsync(int guestId, CreateRequestForOfferDto dto);
        Task<RequestDto> UpdateGeneralRequestAsync(int id, int guestId, UpdateGeneralRequestDto dto);
        Task<RequestDto> InviteAsync(int hostId, CreateInvitationDto dto);
        Task ApproveAsync(int id, int userId);
        Task RejectAsync(int id, int userId);
        Task CancelAsync(int id, int userId);
        
    }
}
