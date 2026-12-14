using System.ComponentModel.DataAnnotations;

namespace DTO.UserPreferredProfileType
{
    public class UserPreferredProfileTypeDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int ProfileTypeId { get; set; }
    }
}