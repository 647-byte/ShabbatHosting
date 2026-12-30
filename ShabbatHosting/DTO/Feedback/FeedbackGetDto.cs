namespace DTO.Feedback
{
    public class FeedbackGetDto
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public int AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}