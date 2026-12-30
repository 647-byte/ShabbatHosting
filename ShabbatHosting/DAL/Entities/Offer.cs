using Common.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class Offer
    {
        public int Id { get; set; }
        public int HostId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public User Host {  get; set; }
        public int OccasionId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Occasion Occasion { get; set; }
        public bool HasFridayNight { get; set; }
        public bool HasShabbatDay { get; set; }
        public bool HasSeudaShlishit { get; set; }
        public int Capacity { get; set; }
        public bool AcceptsMale { get; set; }
        public bool AcceptsFemale { get; set; }
        public bool AcceptsFamily { get; set; }
        public bool IncludesLodging { get; set; }
        public string? Notes { get; set; }
        public OfferStatus Status { get; set; } = OfferStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

    }
}
