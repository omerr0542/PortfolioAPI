using Portfolio.API.Application.Dtos.EducationDtos;
using Portfolio.API.Application.Dtos.ExperienceDtos;
using Portfolio.API.Application.Dtos.ProjectDtos;
using Portfolio.API.Application.Dtos.SkillDtos;

namespace Portfolio.API.Application.Dtos.ProfileDtos
{
    public class ProfileAggregateDto
    {
        // Header / About
        public string FullName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string About { get; set; } = string.Empty;

        // Collections
        public List<SkillDto> Skills { get; set; } = new();
        public List<ProjectWithStatsDto> Projects { get; set; } = new();
        public List<ExperienceDto> Experiences { get; set; } = new();
        public List<EducationDto> Educations { get; set; } = new();
    }
}
