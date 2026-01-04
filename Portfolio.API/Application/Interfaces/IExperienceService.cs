using Portfolio.API.Application.Dtos.ExperienceDtos;

namespace Portfolio.API.Application.Interfaces;

public interface IExperienceService
{
    Task<List<ExperienceDto>> GetAllAsync();
    Task<int> CreateAsync(ExperienceCreateDto dto);
    Task<bool> UpdateAsync(int id, ExperienceUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
