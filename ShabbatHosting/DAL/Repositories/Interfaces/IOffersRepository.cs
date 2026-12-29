using DAL.Entities;
using Microsoft.EntityFrameworkCore;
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
        Task<List<Offer>> GetAvailableOffersAsync(DateOnly fromDate);
        Task<List<int>> GetOccasionIdsWithHostOffersAsync(int hostId, List<int> occasionIds);
        Task<List<Offer>> AddOffersAsync(List<Offer> offers);
        Task SaveChangesAsync();
    }
}
