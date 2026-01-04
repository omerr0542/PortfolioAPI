namespace Portfolio.API.Application.Dtos.ProjectDtos
{
    public class ProjectWithStatsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string? GithubUrl { get; set; }
        public string? LiveUrl { get; set; }

        public bool IsFeatured { get; set; }
        public int Order { get; set; }

        // External (GitHub)
        public int? Stars { get; set; }
        public int? Forks { get; set; }
        public string? Language { get; set; }
    }
}
