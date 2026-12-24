using DAL.Enums;
using DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO.Requests;

using AutoMapper;

namespace BLL.Services
{
    public class RequestsService
    {
        private readonly IRequestsRepository _requestsRepository;
        private readonly IMapper _mapper;
        public RequestsService(IRequestsRepository requestsRepository,IMapper mapper)
        {
            _requestsRepository = requestsRepository;
            _mapper = mapper;
        }
        public async Task<RequestDto?> GetRequestByIdAsync(int id)
        {
            var request = await _requestsRepository.GetRequestByIdAsync(id);
            return _mapper.Map<RequestDto?>(request);
        }
        public async Task<List<RequestDto>> GetRequestsByGuestAsync(int guestId)
        {
            var requests = await _requestsRepository.GetRequestsByGuestAsync(guestId);
            return _mapper.Map<List<RequestDto>>(requests);
        }
        public async Task<List<RequestDto>> GetRequestsByOfferAsync(int offerId, int hostId)
        {
            //בהמשך לדאוג שה ID של המשתמש יגיע מהטוקן
            var requests = await _requestsRepository.GetRequestsByOfferAsync(offerId, hostId);
            return _mapper.Map<List<RequestDto>>(requests);
        }
        public async Task<List<RequestDto>> GetOpenGeneralRequestsAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var requests = await _requestsRepository.GetOpenGeneralRequestsAsync(today);
            return _mapper.Map<List<RequestDto>>(requests);
        }
        public async Task<List<ApprovedHostingDto>> GetApprovedRequestsByUserAsync(int userId)
        {
            var requests = await _requestsRepository.GetApprovedRequestsByUserAsync(userId);
            return _mapper.Map<List<ApprovedHostingDto>>(requests);
        }
        public async Task<List<RequestDto>> AddRequestsAsync(List<RequestDetailsDto> requests)
        {

        }
        public async Task<Request> UpdateRequestAsync(Request request)
        {
        }
    }
}
