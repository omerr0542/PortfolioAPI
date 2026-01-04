using Portfolio.API.Application.Dtos;
using Portfolio.API.Application.Dtos.EducationDtos;

namespace Portfolio.API.Application.Interfaces;

public interface IEducationService
{
    Task<List<EducationDto>> GetAllAsync();
    Task<int> CreateAsync(EducationCreateDto dto);
    Task<bool> UpdateAsync(int id, EducationUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
