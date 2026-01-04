using Portfolio.API.Application.Dtos.ProjectDtos;

namespace Portfolio.API.Application.Interfaces;

public interface IProjectService
{
    Task<List<ProjectDto>> GetAllAsync();
    Task<ProjectDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(ProjectCreateDto dto);
    Task<bool> UpdateAsync(int id, ProjectUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<ProjectWithStatsDto>> GetAllWithStatsAsync();
}
