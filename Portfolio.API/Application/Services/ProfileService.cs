using Portfolio.API.Application.Dtos.SkillDtos;
using Portfolio.API.Application.Interfaces;
using Portfolio.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Portfolio.API.Application.Dtos.ExperienceDtos;
using Portfolio.API.Application.Dtos.ProfileDtos;
using Portfolio.API.Application.Dtos.EducationDtos;

namespace Portfolio.API.Application.Services
{
    public class ProfileService : IProfileService
    {
        private readonly PortfolioDbContext _context;
        private readonly IProjectService _projectService;
        private readonly IExperienceService _experienceService;
        private readonly IEducationService _educationService;

        public ProfileService(
            PortfolioDbContext context,
            IProjectService projectService,
            IExperienceService experienceService,
            IEducationService educationService)
        {
            _context = context;
            _projectService = projectService;
            _experienceService = experienceService;
            _educationService = educationService;
        }

        public async Task<ProfileAggregateDto> GetProfileAsync()
        {
            var profile = await _context.Profiles.AsNoTracking().FirstAsync();

            var skills = await _context.Skills
                .AsNoTracking()
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Name)
                .Select(x => new SkillDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Category = x.Category
                })
                .ToListAsync();

            var projects = await _projectService.GetAllWithStatsAsync();

            var experiences = await _experienceService.GetAllAsync();

            var educations = await _educationService.GetAllAsync();

            return new ProfileAggregateDto
            {
                FullName = profile.FullName,
                Title = profile.Title,
                About = profile.About,

                Skills = skills,
                Projects = projects,
                Experiences = experiences,
                Educations = educations
            };
        }

        public async Task UpdateAsync(ProfileUpdateDto dto)
        {
            var profile = await _context.Profiles.FirstAsync();

            profile.FullName = dto.FullName;
            profile.Title = dto.Title;
            profile.About = dto.About;

            await _context.SaveChangesAsync();
        }
    }
}
