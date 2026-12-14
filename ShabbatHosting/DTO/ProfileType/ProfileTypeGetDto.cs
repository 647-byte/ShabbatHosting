namespace DTO.ProfileType
{
    public class ProfileTypeGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool ForHost { get; set; }
        public bool ForGuest { get; set; }
        public bool IsFamily { get; set; }
    }
}