using Microsoft.EntityFrameworkCore;
using Portfolio.API.Application.Dtos;
using Portfolio.API.Application.Dtos.EducationDtos;
using Portfolio.API.Application.Interfaces;
using Portfolio.API.Domain.Entities;
using Portfolio.API.Infrastructure.Persistence;

namespace Portfolio.API.Application.Services
{
    public class EducationService : IEducationService
    {
        private readonly PortfolioDbContext _context;

        public EducationService(PortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<List<EducationDto>> GetAllAsync()
        {
            return await _context.Educations
                .OrderBy(x => x.Order)
                .Select(x => new EducationDto
                {
                    Id = x.Id,
                    School = x.School,
                    Degree = x.Degree,
                    Field = x.Field,
                    StartYear = x.StartYear,
                    EndYear = x.EndYear,
                    Order = x.Order
                })
                .ToListAsync();
        }

        public async Task<int> CreateAsync(EducationCreateDto dto)
        {
            var entity = new Education
            {
                School = dto.School,
                Degree = dto.Degree,
                Field = dto.Field,
                StartYear = dto.StartYear,
                EndYear = dto.EndYear,
                Order = dto.Order
            };

            _context.Educations.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(int id, EducationUpdateDto dto)
        {
            var entity = await _context.Educations.FindAsync(id);
            if (entity == null)
                return false;

            entity.School = dto.School;
            entity.Degree = dto.Degree;
            entity.Field = dto.Field;
            entity.StartYear = dto.StartYear;
            entity.EndYear = dto.EndYear;
            entity.Order = dto.Order;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Educations.FindAsync(id);
            if (entity == null)
                return false;

            _context.Educations.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
