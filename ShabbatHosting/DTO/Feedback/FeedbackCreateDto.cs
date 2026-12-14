using System.ComponentModel.DataAnnotations;

namespace DTO.Feedback
{
    public class FeedbackCreateDto
    {
        [Required]
        public int RequestId { get; set; }

        [Required]
        public int AuthorId { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 2)]
        public string Comment { get; set; } = string.Empty;
    }
}