using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Requests
{
    public abstract class RequestDetailsDto
    {
        //לבדוק מה לעשות לגבי כל ה ENUMS שקיימים בקוד המקורי
        public bool WantsFridayNight { get; set; }
        public bool WantsShabbatDay { get; set; }
        public bool WantsSeudaShlishit { get; set; }
        public int PeopleCount { get; set; }
        //public GuestComposition GuestComposition { get; set; }
        public bool IncludesLodging { get; set; }
        public string? Message { get; set; }
    }
}
