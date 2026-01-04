using Microsoft.AspNetCore.Mvc;
using Portfolio.API.Application.Dtos.ExperienceDtos;
using Portfolio.API.Application.Interfaces;

namespace Portfolio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExperienceController : ControllerBase
    {
        private readonly IExperienceService _experienceService;


        // GET: /api/experiences
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var experiences = await _experienceService.GetAllAsync();
            return Ok(experiences);
        }

        // POST: /api/experiences
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExperienceCreateDto dto)
        {
            var id = await _experienceService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id }, null);
        }

        // PUT: /api/experiences/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExperienceUpdateDto dto)
        {
            var updated = await _experienceService.UpdateAsync(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: /api/experiences/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _experienceService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
