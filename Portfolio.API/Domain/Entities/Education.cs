namespace Portfolio.API.Domain.Entities
{
    public class Education
    {
        public int Id { get; set; }

        public string School { get; set; } = null!;
        public string Degree { get; set; } = null!;
        public string Field { get; set; } = null!;

        public int StartYear { get; set; }
        public int? EndYear { get; set; }

        public int Order { get; set; }
    }
}
