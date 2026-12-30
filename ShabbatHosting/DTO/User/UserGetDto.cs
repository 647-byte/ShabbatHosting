using Common.Enums;

namespace DTO.User
{
    public class UserGetDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public UserRole Role { get; set; }
        public string? AboutMe { get; set; }
        public int? CityId { get; set; }
        public string? CityName { get; set; }
        public string? Street { get; set; }
        public string? HouseNumber { get; set; }
        public int? PeopleCount { get; set; }
        public bool? Lodging { get; set; }
        public int? ProfileTypeId { get; set; }
        public string? ProfileTypeName { get; set; }
        public GuestComposition? GuestComposition { get; set; }
        public bool AcceptsMale { get; set; }
        public bool AcceptsFemale { get; set; }
        public bool AcceptsFamily { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<int> LanguageIds { get; set; } = new();
        public List<int> PreferredProfileTypeIds { get; set; } = new();
    }
}