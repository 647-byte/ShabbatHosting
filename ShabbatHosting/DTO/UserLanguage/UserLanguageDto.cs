using System.ComponentModel.DataAnnotations;

namespace DTO.UserLanguage
{
    public class UserLanguageDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int LanguageId { get; set; }
    }
}