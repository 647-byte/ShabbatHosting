using Common.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class Request
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public User Guest { get; set; }
        public int OccasionId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Occasion Occasion { get; set; }
        public int? OfferId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Offer? Offer { get; set; }
        public bool WantsFridayNight { get; set; }
        public bool WantsShabbatDay {  get; set; }
        public bool WantsSeudaShlishit { get; set; }
        public int PeopleCount { get; set; }
        public GuestComposition GuestComposition { get; set; }
        public bool IncludesLodging { get; set; }
        public string? Message { get; set; }
        public RequestSource Source { get; set; } = RequestSource.Direct;
        public decimal? MatchScore { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Open;
        public DateTime? RespondedAt {  get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

    }
}
