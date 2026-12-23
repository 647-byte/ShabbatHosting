using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO.Requests
{
    public class RequestDto
    {
        //לבדוק מה לעשות לגבי כל ה ENUMS שקיימים בקוד המקורי
        public int Id { get; set; }
        public string? GuestCityName { get; set; }
        public int? GuestProfileTypeId { get; set; }
        public string? GuestProfileTypeName { get; set; }
        public int OccasionId { get; set; }
        public string OccasionName { get; set; }
        //public OccasionType OccasionType { get; set; }
        public DateOnly OccasionStartDate { get; set; }
        public int? OfferId { get; set; }
        public string? OfferHostCityName { get; set; }
        public string? OfferHostStreet {  get; set; }
        public bool WantsFridayNight { get; set; }
        public bool WantsShabbatDay { get; set; }
        public bool WantsSeudaShlishit { get; set; }
        public int PeopleCount { get; set; }
        //public GuestComposition GuestComposition { get; set; }
        public bool IncludesLodging { get; set; }
        public string? Message { get; set; }
        //public RequestSource Source { get; set; }
        public decimal? MatchScore { get; set; }
        //public RequestStatus Status { get; set; }
        public DateTime? RespondedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
