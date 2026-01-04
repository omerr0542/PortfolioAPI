namespace Portfolio.API.Application.Dtos.ProjectDtos
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? GithubUrl { get; set; }
        public string? LiveUrl { get; set; }
        public bool IsFeatured { get; set; }
        public int Order { get; set; }
    }
}
