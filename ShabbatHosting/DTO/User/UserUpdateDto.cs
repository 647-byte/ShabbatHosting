using System.ComponentModel.DataAnnotations;
using Common.Enums;

namespace DTO.User
{
    public class UserUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(100, MinimumLength = 6)]
        public string? NewPassword { get; set; }

        [Required]
        [StringLength(120, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [Phone]
        [StringLength(30)]
        public string? Phone { get; set; }

        [Required]
        public UserRole Role { get; set; }

        [StringLength(1000)]
        public string? AboutMe { get; set; }

        public int? CityId { get; set; }

        [StringLength(120)]
        public string? Street { get; set; }

        [StringLength(20)]
        public string? HouseNumber { get; set; }

        [Range(1, 50)]
        public int? PeopleCount { get; set; }

        public bool? Lodging { get; set; }

        public int? ProfileTypeId { get; set; }

        public GuestComposition? GuestComposition { get; set; }

        public bool AcceptsMale { get; set; }
        public bool AcceptsFemale { get; set; }
        public bool AcceptsFamily { get; set; }

        public ApprovalStatus ApprovalStatus { get; set; }
        public bool IsActive { get; set; }

        public List<int> LanguageIds { get; set; } = new();
        public List<int> PreferredProfileTypeIds { get; set; } = new();
    }
}