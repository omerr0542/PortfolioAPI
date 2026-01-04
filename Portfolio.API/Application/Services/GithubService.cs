using Microsoft.Extensions.Caching.Memory;
using Portfolio.API.Application.Dtos.ProjectDtos;
using Portfolio.API.Application.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Portfolio.API.Application.Services
{
    public class GithubService : IGithubService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public GithubService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;

            _httpClient.BaseAddress = new Uri("https://api.github.com/");
            _httpClient.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("PortfolioApp", "1.0"));
        }

        public async Task<GithubRepoResponse?> GetRepoStatsAsync(string repo)
        {
            return await _cache.GetOrCreateAsync(
                $"github:{repo}",
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);

                    var response = await _httpClient.GetAsync($"repos/{repo}");
                    if (!response.IsSuccessStatusCode)
                        return null;

                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<GithubRepoResponse>(json);
                });
        }
    }
}
