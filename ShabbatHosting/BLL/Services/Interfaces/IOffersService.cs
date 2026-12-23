using DTO.Offers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Interfaces
{
    public interface IOffersService
    {
        Task<OfferDto?> GetOfferByIdAsync(int id);
        Task<List<OfferDto>> GetOffersByHostAsync(int hostId);
        Task<List<OfferDto>> GetAvailableOffersAsync();
        Task<List<OfferDto>> AddOffersAsync(int hostId, CreateOfferDto dto);
        Task<OfferDto> UpdateOfferAsync(int id, int hostId, UpdateOfferDto dto);
        Task CancelOfferAsync(int id, int hostId);
    }
}
