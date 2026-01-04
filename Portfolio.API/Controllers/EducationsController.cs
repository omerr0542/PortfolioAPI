using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portfolio.API.Application.Dtos;
using Portfolio.API.Application.Dtos.EducationDtos;
using Portfolio.API.Application.Interfaces;

namespace Portfolio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationsController : ControllerBase
    {
        private readonly IEducationService _educationService;

        public EducationsController(IEducationService educationService)
        {
            _educationService = educationService;
        }

        // GET: /api/educations
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var educations = await _educationService.GetAllAsync();
            return Ok(educations);
        }

        // POST: /api/educations
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] EducationCreateDto dto)
        {
            var id = await _educationService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id }, null);
        }

        // PUT: /api/educations/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] EducationUpdateDto dto)
        {
            var updated = await _educationService.UpdateAsync(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: /api/educations/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _educationService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
