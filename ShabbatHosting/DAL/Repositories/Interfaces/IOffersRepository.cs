using DAL.Entities;
using DAL.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Interfaces
{
    public interface IOffersRepository
    {
        Task<Offer?> GetOfferByIdAsync(int id);
        Task<List<Offer>> GetOffersByHostAsync(int hostId);

        Task<List<Offer>> SearchOffersAsync(OfferSearchFilter filters);
        Task<bool> HostHasOfferForOccasionAsync(int hostId, int occasionId);
        Task<List<Offer>> AddOffersAsync(List<Offer> offers);

        Task<Offer> UpdateOfferAsync(Offer offer);
    }
}
