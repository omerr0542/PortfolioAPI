using Portfolio.API.Application.Dtos.SkillDtos;

namespace Portfolio.API.Application.Interfaces;

public interface ISkillService
{
    Task<List<SkillDto>> GetAllAsync();
    Task<SkillDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(SkillCreateDto dto);
    Task<bool> UpdateAsync(int id, SkillUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
