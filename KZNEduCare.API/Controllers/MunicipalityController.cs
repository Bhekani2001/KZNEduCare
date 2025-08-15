using KZNEduCare.API.DTOs;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KZNEduCare.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MunicipalityController : ControllerBase
    {
        private readonly IMunicipalityRepository _repo;
        public MunicipalityController(IMunicipalityRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            var result = list.Select(m => new MunicipalityDto
            {
                Id = m.Id,
                Name = m.Name,
                IsEnabled = m.IsEnabled,
                DistrictId = m.DistrictId,
                DistrictName = m.District?.Name ?? ""
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var m = await _repo.GetByIdAsync(id);
            if (m == null) return NotFound();

            return Ok(new MunicipalityDto
            {
                Id = m.Id,
                Name = m.Name,
                IsEnabled = m.IsEnabled,
                DistrictId = m.DistrictId,
                DistrictName = m.District?.Name ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] MunicipalityDto dto)
        {
            var entity = new Municipality
            {
                Name = dto.Name,
                IsEnabled = dto.IsEnabled,
                DistrictId = dto.DistrictId
            };
            await _repo.AddAsync(entity);

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new MunicipalityDto
            {
                Id = entity.Id,
                Name = entity.Name,
                IsEnabled = entity.IsEnabled,
                DistrictId = entity.DistrictId,
                DistrictName = entity.District?.Name ?? ""
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MunicipalityDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.Name = dto.Name;
            entity.IsEnabled = dto.IsEnabled;
            entity.DistrictId = dto.DistrictId;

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
