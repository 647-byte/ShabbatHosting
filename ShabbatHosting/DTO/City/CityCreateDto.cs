using System.ComponentModel.DataAnnotations;

namespace DTO.City
{
    public class CityCreateDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}