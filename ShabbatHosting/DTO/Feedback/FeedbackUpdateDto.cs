using System.ComponentModel.DataAnnotations;

namespace DTO.Feedback
{
    public class FeedbackUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 2)]
        public string Comment { get; set; } = string.Empty;
    }
}