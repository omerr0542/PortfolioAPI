using Portfolio.API.Application.Dtos.ExperienceDtos;
using Portfolio.API.Domain.Entities;
using Portfolio.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Portfolio.API.Application.Interfaces;

namespace Portfolio.API.Application.Services
{
    public class ExperienceService : IExperienceService
    {
        private readonly PortfolioDbContext _context;

        public ExperienceService(PortfolioDbContext context)
        {
            _context = context;
        }


        public async Task<List<ExperienceDto>> GetAllAsync()
        {
            return await _context.Experiences
                .OrderBy(x => x.Order)
                .Select(x => new ExperienceDto
                {
                    Id = x.Id,
                    Company = x.Company,
                    Role = x.Role,
                    Description = x.Description,
                    StartYear = x.StartYear,
                    EndYear = x.EndYear,
                    Order = x.Order
                })
                .ToListAsync();
        }

        public async Task<int> CreateAsync(ExperienceCreateDto dto)
        {
            var entity = new Experience
            {
                Company = dto.Company,
                Role = dto.Role,
                Description = dto.Description,
                StartYear = dto.StartYear,
                EndYear = dto.EndYear,
                Order = dto.Order
            };

            _context.Experiences.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(int id, ExperienceUpdateDto dto)
        {
            var entity = await _context.Experiences.FindAsync(id);
            if (entity == null) return false;

            entity.Company = dto.Company;
            entity.Role = dto.Role;
            entity.Description = dto.Description;
            entity.StartYear = dto.StartYear;
            entity.EndYear = dto.EndYear;
            entity.Order = dto.Order;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Experiences.FindAsync(id);
            if (entity == null) return false;

            _context.Experiences.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
