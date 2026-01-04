namespace Portfolio.API.Application.Dtos.ExperienceDtos
{
    public class ExperienceDto
    {
        public int Id { get; set; }
        public string Company { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int StartYear { get; set; }
        public int? EndYear { get; set; }

        public int Order { get; set; }
    }
}
