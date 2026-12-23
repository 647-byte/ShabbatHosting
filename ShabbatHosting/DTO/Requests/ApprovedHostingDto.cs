using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Requests
{
    public class ApprovedHostingDto
    {
        //לבדוק מה לעשות לגבי כל ה ENUMS שקיימים בקוד המקורי
        public int Id { get; set; }
        public string GuestFullName { get; set; }
        public string GuestPhone { get; set; }
        public string? GuestCityName { get; set; }
        public int? GuestProfileTypeId { get; set; }
        public string? GuestProfileTypeName { get; set; }
        public int OccasionId { get; set; }
        public string OccasionName { get; set; }
        //public OccasionType OccasionType { get; set; }
        public DateOnly OccasionStartDate { get; set; }
        public TimeOnly? OccasionCandleLightingTime { get; set; }
        public TimeOnly? OccasionHavdalahTime { get; set; }
        public int OfferId { get; set; }
        public string OfferHostFullName { get; set; }
        public string OfferHostPhone { get; set; }
        public string? OfferHostCityName { get; set; }
        public string? OfferHostStreet { get; set; }
        public string? OfferHostHouseNumber { get; set; }
        public bool WantsFridayNight { get; set; }
        public bool WantsShabbatDay { get; set; }
        public bool WantsSeudaShlishit { get; set; }
        public int PeopleCount { get; set; }
        //public GuestComposition GuestComposition { get; set; }
        public bool IncludesLodging { get; set; }
        public string? Message { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
