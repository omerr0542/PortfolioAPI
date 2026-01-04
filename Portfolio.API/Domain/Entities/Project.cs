namespace Portfolio.API.Domain.Entities
{
    public class Project
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;

        public string? GithubUrl { get; set; }
        public string? LiveUrl { get; set; }

        public bool IsFeatured { get; set; }
        public int Order { get; set; }

        public string? GithubRepo { get; set; }
    }
}
