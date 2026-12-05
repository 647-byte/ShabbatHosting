using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Entities;
namespace DAL.Repositories.Interfaces
{
    public interface IOccasionsRepository
    {
        async Task<List<Occasion>> GetOccasionsAsync(Dateonly fromDate);
        async Task<Occasion> GetOccasionById(int id);
    }
}
