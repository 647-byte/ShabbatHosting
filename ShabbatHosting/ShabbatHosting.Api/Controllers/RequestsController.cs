using BLL.Services.Interfaces;
using DTO.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ShabbatHosting.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestsController : ControllerBase
    {
        private readonly IRequestsService _requestsService;
        public RequestsController(IRequestsService requestsService)
        {
            _requestsService = requestsService;
        }
        [HttpGet("guest/{guestId}")]
        public async Task<List<RequestDto>> GetRequestsByGuest(int guestId)
        {
            // TODO: לקחת מה-JWT
            return await _requestsService.GetRequestsByGuestAsync(guestId);
        }
        [HttpGet("offer/{offerId}")]
        public async Task<List<RequestDto>> GetRequestsByOffer(int offerId, int hostId)
        {
            // TODO: לקחת מה-JWT
            return await _requestsService.GetRequestsByOfferAsync(offerId, hostId);
        }
        [HttpGet("general")]
        public async Task<List<RequestDto>> GetOpenGeneralRequests()
        {
            return await _requestsService.GetOpenGeneralRequestsAsync();
        }
        [HttpGet("approved/{userId}")]
        public async Task<List<ApprovedHostingDto>> GetApprovedRequestsByUser(int userId)
        {
            // TODO: לקחת מה-JWT
            return await _requestsService.GetApprovedRequestsByUserAsync(userId);
        }
        [HttpPost("general")]
        public async Task<List<RequestDto>> CreateGeneralRequests(int guestId, CreateGeneralRequestDto dto)
        {
            // TODO: לקחת מה-JWT
            return await _requestsService.CreateGeneralRequestsAsync(guestId, dto);
        }
        [HttpPost]
        public async Task<RequestDto> CreateRequestForOffer(int guestId, CreateRequestForOfferDto dto)
        {
            // TODO: לקחת מה-JWT
            return await _requestsService.CreateRequestForOfferAsync(guestId,dto);
        }
        [HttpPut("general/{id}")]
        public async Task<RequestDto> UpdateGeneralRequest(int id, int guestId, UpdateGeneralRequestDto dto)
        {
            // TODO: לקחת מה-JWT
            return await _requestsService.UpdateGeneralRequestAsync(id,guestId,dto);
        }
        [HttpPost("invite")]
        public async Task<RequestDto> Invite(int hostId, CreateInvitationDto dto)
        {
            // TODO: לקחת מה-JWT
            return await _requestsService.InviteAsync(hostId, dto);
        }
        [HttpPost("{id}/approve")]
        public async Task Approve(int id, int userId)
        {
            // TODO: לקחת מה-JWT
            await _requestsService.ApproveAsync(id, userId);
        }
        [HttpPost("{id}/reject")]
        public async Task Reject(int id, int userId)
        {
            // TODO: לקחת מה-JWT
            await _requestsService.RejectAsync(id,userId);
        }
        [HttpPost("{id}/cancel")]
        public async Task Cancel(int id, int userId)
        {
            // TODO: לקחת מה-JWT
            await _requestsService.CancelAsync(id, userId);
        }
    }
}
