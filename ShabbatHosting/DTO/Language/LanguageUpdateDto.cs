using System.ComponentModel.DataAnnotations;

namespace DTO.Language
{
    public class LanguageUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(60, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}