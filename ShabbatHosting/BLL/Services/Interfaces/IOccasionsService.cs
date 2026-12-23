using DTO.Occasions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Interfaces
{
    public interface IOccasionsService
    {
        Task<List<OccasionDto>> GetOccasionsAsync();
        Task<OccasionDto?> GetOccasionByIdAsync(int id);
    }
}
