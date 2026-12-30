using BLL.Services.Interfaces;
using DTO.Offers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ShabbatHosting.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OffersController : ControllerBase
    {
        private readonly IOffersService _offersService;
        public OffersController(IOffersService offersService)
        {
            _offersService = offersService;
        }
        [HttpGet("{id}")]
        public async Task<OfferDto?> GetOfferById(int id)
        {
            var offer = await _offersService.GetOfferByIdAsync(id);
            if (offer == null) 
            {
                //להחזיר שגיאה שלא נימצאה ההצעה המבוקשת
            }
            return offer;
        }
        [HttpGet("host/{hostId}")]
        public async Task<List<OfferDto>> GetOffersByHost(int hostId)
        {
            // TODO: לקחת מה-JWT
            return await _offersService.GetOffersByHostAsync(hostId);
        }
        [HttpGet]
        public async Task<List<OfferDto>> GetAvailableOffers()
        {
           return await _offersService.GetAvailableOffersAsync();
        }
        [HttpPost]
        public async Task<List<OfferDto>> AddOffers(int hostId, CreateOfferDto dto)
        {
            // TODO: לקחת מה-JWT
            return await _offersService.AddOffersAsync(hostId, dto);
        }
        [HttpPut("{id}")]
        public async Task<OfferDto> UpdateOffer(int id, int hostId, UpdateOfferDto dto)
        {
            // TODO: לקחת מה-JWT
            return await _offersService.UpdateOfferAsync(id, hostId, dto);
        }
        [HttpPost("{id}/cancel")]
        public async Task CancelOffer(int id, int hostId)
        {
            // TODO: לקחת מה-JWT
            await _offersService.CancelOfferAsync(id, hostId);                        
        }
    }
}
