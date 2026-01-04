using Portfolio.API.Application.Dtos.ProjectDtos;

namespace Portfolio.API.Application.Interfaces;

public interface IGithubService
{
    Task<GithubRepoResponse?> GetRepoStatsAsync(string repo);
}
