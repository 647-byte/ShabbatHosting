using System.ComponentModel.DataAnnotations;

namespace DTO.Language
{
    public class LanguageCreateDto
    {
        [Required]
        [StringLength(60, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}