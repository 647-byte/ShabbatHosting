using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAL.Repositories.Interfaces
{
    public interface IOccasionsRepository
    {
        Task<List<Occasion>> GetOccasionsAsync(DateOnly fromDate);
        Task<Occasion?> GetOccasionByIdAsync(int id);
        Task<List<Occasion>> GetOccasionsByIdsAsync(List<int> ids);
    }
}
