using Microsoft.EntityFrameworkCore;
using Portfolio.API.Application.Dtos.SkillDtos;
using Portfolio.API.Application.Interfaces;
using Portfolio.API.Domain.Entities;
using Portfolio.API.Infrastructure.Persistence;

namespace Portfolio.API.Application.Services
{
    public class SkillService : ISkillService
    {
        private readonly PortfolioDbContext _context;

        public SkillService(PortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<List<SkillDto>> GetAllAsync()
        {
            return await _context.Skills
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Name)
                .Select(x => new SkillDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Category = x.Category
                })
                .ToListAsync();
        }

        public async Task<SkillDto?> GetByIdAsync(int id)
        {
            return await _context.Skills.Where(x => x.Id == id)
                .Select(x => new SkillDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Category = x.Category
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int> CreateAsync(SkillCreateDto dto)
        {
            bool exists = await _context.Skills.AnyAsync(x => x.Name == dto.Name && x.Category == dto.Category);

            if (exists)
                throw new InvalidOperationException("Skill already exists.");

            var skill = new Skill()
            {
                Name = dto.Name,
                Category = dto.Category
            };

            await _context.Skills.AddAsync(skill);
            await _context.SaveChangesAsync();

            return skill.Id;
        }

        public async Task<bool> UpdateAsync(int id, SkillUpdateDto dto)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill == null)
                return false;

            bool exists = await _context.Skills.AnyAsync(x => x.Name == dto.Name && x.Category == dto.Category && x.Id != id);

            if (exists)
                throw new InvalidOperationException("Skill already exists.");

            skill.Name = dto.Name;
            skill.Category = dto.Category;

            _context.Skills.Update(skill);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill == null)
                return false;

            _context.Skills.Remove(skill);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
