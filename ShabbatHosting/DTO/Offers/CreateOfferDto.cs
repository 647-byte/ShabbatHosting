using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Offers
{
    public class CreateOfferDto:OfferDetailsDto
    {
        public List<int> OccasionIds { get; set; } = new();
    }
}
