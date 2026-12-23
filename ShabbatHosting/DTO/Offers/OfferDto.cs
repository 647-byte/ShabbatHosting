using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Offers
{
    public class OfferDto
    {
        public int Id { get; set; }
        public string HostAboutMe { get; set; }
        public int? HostCityId { get; set; }
        public string HostCityName { get; set; }
        public string? HostStreet { get; set; }
        public int? HostProfileTypeId { get; set; }
        public string HostProfileTypeName { get; set; }
        public int OccasionId { get; set; }
        public string OccasionName { get; set; }
        public DateOnly OccasionStartDate { get; set; }
        public bool HasFridayNight { get; set; }
        public bool HasShabbatDay { get; set; }
        public bool HasSeudaShlishit { get; set; }
        public int Capacity { get; set; }
        public bool AcceptsMale { get; set; }
        public bool AcceptsFemale { get; set; }
        public bool AcceptsFamily { get; set; }
        public bool IncludesLodging { get; set; }
        public string? Notes { get; set; }
        //לשאול את המטרה לגבי ב ENUMS 
        //public OfferStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
