using System.ComponentModel.DataAnnotations;

namespace DTO.ProfileType
{
    public class ProfileTypeCreateDto
    {
        [Required]
        [StringLength(80, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        public bool ForHost { get; set; }
        public bool ForGuest { get; set; }
        public bool IsFamily { get; set; }
    }
}