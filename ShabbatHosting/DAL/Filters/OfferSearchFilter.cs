using DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Filters
{
    public class OfferSearchFilter
    {
        public DateOnly FromDate {  get; set; }
        // למי האירוח
        public GuestComposition? GuestComposition { get; set; }
        public int? PeopleCount { get; set; }
        // מי המארח
        public List<int>? HostProfileTypeIds { get; set; }
        public int? CityId { get; set; }
        public int? OccasionId { get; set; }
        public bool WantsFridayNight { get; set; }
        public bool WantsShabbatDay { get; set; }
        public bool WantsSeudaShlishit { get; set; }
        public bool NeedsLodging { get; set; }

    }
}
