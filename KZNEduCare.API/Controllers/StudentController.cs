using KZNEduCare.API.DTOs;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KZNEduCare.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repo;
        public StudentController(IStudentRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllAsync();
            var result = list.Select(st => new StudentDto
            {
                Id = st.Id,
                FullName = st.FullName,
                IsEnabled = st.IsEnabled,
                SchoolId = st.SchoolId,
                SchoolName = st.School?.Name ?? ""
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var st = await _repo.GetByIdAsync(id);
            if (st == null) return NotFound();

            return Ok(new StudentDto
            {
                Id = st.Id,
                FullName = st.FullName,
                IsEnabled = st.IsEnabled,
                SchoolId = st.SchoolId,
                SchoolName = st.School?.Name ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] StudentDto dto)
        {
            var entity = new Student
            {
                FullName = dto.FullName,
                IsEnabled = dto.IsEnabled,
                SchoolId = dto.SchoolId
            };
            await _repo.AddAsync(entity);

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new StudentDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                IsEnabled = entity.IsEnabled,
                SchoolId = entity.SchoolId,
                SchoolName = entity.School?.Name ?? ""
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.FullName = dto.FullName;
            entity.IsEnabled = dto.IsEnabled;
            entity.SchoolId = dto.SchoolId;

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
