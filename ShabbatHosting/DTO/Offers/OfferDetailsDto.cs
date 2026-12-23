using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Offers
{
    public abstract class OfferDetailsDto
    {
        public bool HasFridayNight { get; set; }
        public bool HasShabbatDay { get; set; }
        public bool HasSeudaShlishit { get; set; }
        public int Capacity { get; set; }
        public bool AcceptsMale { get; set; }
        public bool AcceptsFemale { get; set; }
        public bool AcceptsFamily { get; set; }
        public bool IncludesLodging { get; set; }
        public string? Notes { get; set; }
    }
}
