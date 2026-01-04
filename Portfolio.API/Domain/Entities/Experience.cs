namespace Portfolio.API.Domain.Entities
{
    public class Experience
    {
        public int Id { get; set; }

        public string Company { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Description { get; set; } = null!;

        public int StartYear { get; set; }
        public int? EndYear { get; set; } // null = current

        public int Order { get; set; } // timeline sırası
    }
}
