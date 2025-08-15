using KZNEduCare.API.DTOs;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KZNEduCare.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolRepository _repo;
        public SchoolController(ISchoolRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            var result = list.Select(s => new SchoolDto
            {
                Id = s.Id,
                Name = s.Name,
                IsEnabled = s.IsEnabled,
                MunicipalityId = s.MunicipalityId,
                MunicipalityName = s.Municipality?.Name ?? ""
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var s = await _repo.GetByIdAsync(id);
            if (s == null) return NotFound();

            return Ok(new SchoolDto
            {
                Id = s.Id,
                Name = s.Name,
                IsEnabled = s.IsEnabled,
                MunicipalityId = s.MunicipalityId,
                MunicipalityName = s.Municipality?.Name ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] SchoolDto dto)
        {
            var entity = new School
            {
                Name = dto.Name,
                IsEnabled = dto.IsEnabled,
                MunicipalityId = dto.MunicipalityId
            };
            await _repo.AddAsync(entity);

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new SchoolDto
            {
                Id = entity.Id,
                Name = entity.Name,
                IsEnabled = entity.IsEnabled,
                MunicipalityId = entity.MunicipalityId,
                MunicipalityName = entity.Municipality?.Name ?? ""
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SchoolDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.Name = dto.Name;
            entity.IsEnabled = dto.IsEnabled;
            entity.MunicipalityId = dto.MunicipalityId;

            await _repo.UpdateAsync(entity);
            return NoContent();
        }

        [HttpPut("enable/{id}")]
        public async Task<IActionResult> Enable(int id)
        {
            await _repo.EnableAsync(id);
            return NoContent();
        }

        [HttpPut("disable/{id}")]
        public async Task<IActionResult> Disable(int id)
        {
            await _repo.DisableAsync(id);
            return NoContent();
        }
    }

}
