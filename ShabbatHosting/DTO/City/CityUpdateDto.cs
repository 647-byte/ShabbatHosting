using System.ComponentModel.DataAnnotations;

namespace DTO.City
{
    public class CityUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}