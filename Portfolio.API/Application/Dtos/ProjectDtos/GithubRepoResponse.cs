namespace Portfolio.API.Application.Dtos.ProjectDtos
{
    public class GithubRepoResponse
    {
        public int stargazers_count { get; set; }
        public int forks_count { get; set; }
        public string? language { get; set; }
    }
}
