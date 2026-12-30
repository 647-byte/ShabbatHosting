using Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Phone {  get; set; }
        public UserRole Role {  get; set; }
        public string AboutMe {  get; set; }
        public int? CityId { get; set; }
        public City? City { get; set; }
        public string? Street { get; set; }
        public string? HouseNumber { get; set; }
        public int? PeopleCount { get; set; }
        public bool Lodging {  get; set; }
        public int? ProfileTypeId { get; set; }
        public ProfileType? ProfileType { get; set; }
        public GuestComposition? GuestComposition {  get; set; }
        public bool AcceptsMale { get; set; }
        public bool AcceptsFemale { get; set; }
        public bool AcceptsFamily { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;               
    }
}
