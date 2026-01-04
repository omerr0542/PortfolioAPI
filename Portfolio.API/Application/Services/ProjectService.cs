using Portfolio.API.Application.Dtos.ProjectDtos;
using Portfolio.API.Application.Interfaces;
using Portfolio.API.Domain.Entities;
using Portfolio.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Portfolio.API.Application.Services
{
    public class ProjectService : IProjectService
    {
        private readonly PortfolioDbContext _context;
        private readonly IGithubService _githubService;

        public ProjectService(PortfolioDbContext context, IGithubService githubService)
        {
            _context = context;
            _githubService = githubService;
        }

        public async Task<List<ProjectDto>> GetAllAsync()
        {
            return await _context.Projects
                .OrderBy(x => x.Order)
                .Select(x => new ProjectDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    GithubUrl = x.GithubUrl,
                    LiveUrl = x.LiveUrl,
                    IsFeatured = x.IsFeatured,
                    Order = x.Order
                })
                .ToListAsync();
        }

        public async Task<ProjectDto?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Where(x => x.Id == id)
                .Select(x => new ProjectDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    GithubUrl = x.GithubUrl,
                    LiveUrl = x.LiveUrl,
                    IsFeatured = x.IsFeatured,
                    Order = x.Order
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int> CreateAsync(ProjectCreateDto dto)
        {
            var project = new Project
            {
                Title = dto.Title,
                Description = dto.Description,
                GithubUrl = dto.GithubUrl,
                LiveUrl = dto.LiveUrl,
                IsFeatured = dto.IsFeatured,
                Order = dto.Order
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project.Id;
        }

        public async Task<bool> UpdateAsync(int id, ProjectUpdateDto dto)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
                return false;

            project.Title = dto.Title;
            project.Description = dto.Description;
            project.GithubUrl = dto.GithubUrl;
            project.LiveUrl = dto.LiveUrl;
            project.IsFeatured = dto.IsFeatured;
            project.Order = dto.Order;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
                return false;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProjectWithStatsDto>> GetAllWithStatsAsync()
        {
            var projects = await _context.Projects
                .OrderBy(x => x.Order)
                .ToListAsync();

            var result = new List<ProjectWithStatsDto>();

            foreach (var project in projects)
            {
                GithubRepoResponse? stats = null;

                if (!string.IsNullOrWhiteSpace(project.GithubRepo))
                {
                    stats = await _githubService.GetRepoStatsAsync(project.GithubRepo);
                }

                result.Add(new ProjectWithStatsDto
                {
                    Id = project.Id,
                    Title = project.Title,
                    Description = project.Description,
                    GithubUrl = project.GithubRepo != null
                        ? $"https://github.com/{project.GithubRepo}"
                        : null,
                    LiveUrl = project.LiveUrl,
                    IsFeatured = project.IsFeatured,
                    Order = project.Order,

                    Stars = stats?.stargazers_count,
                    Forks = stats?.forks_count,
                    Language = stats?.language
                });
            }

            return result;
        }
    }
}
