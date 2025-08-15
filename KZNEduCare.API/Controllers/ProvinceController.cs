using KZNEduCare.API.DTOs;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KZNEduCare.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProvinceController : ControllerBase
{
    private readonly IProvinceRepository _provinceRepo;

    public ProvinceController(IProvinceRepository provinceRepo)
    {
        _provinceRepo = provinceRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var provinces = await _provinceRepo.GetAllAsync();
        var result = provinces.Select(p => new ProvinceDto
        {
            Id = p.Id,
            Name = p.Name,
            IsEnabled = p.IsEnabled
        }).ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var province = await _provinceRepo.GetByIdAsync(id);
        if (province == null) return NotFound();

        var result = new ProvinceDto
        {
            Id = province.Id,
            Name = province.Name,
            IsEnabled = province.IsEnabled
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] ProvinceDto provinceDto)
    {
        var province = new Province
        {
            Name = provinceDto.Name,
            IsEnabled = provinceDto.IsEnabled
        };

        await _provinceRepo.AddAsync(province);

        var result = new ProvinceDto
        {
            Id = province.Id,
            Name = province.Name,
            IsEnabled = province.IsEnabled
        };

        return CreatedAtAction(nameof(GetById), new { id = province.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProvinceDto provinceDto)
    {
        if (id != provinceDto.Id) return BadRequest();

        var province = await _provinceRepo.GetByIdAsync(id);
        if (province == null) return NotFound();

        province.Name = provinceDto.Name;
        province.IsEnabled = provinceDto.IsEnabled;

        await _provinceRepo.UpdateAsync(province);

        return NoContent();
    }

    [HttpPut("enable/{id}")]
    public async Task<IActionResult> Enable(int id)
    {
        await _provinceRepo.EnableAsync(id);
        return NoContent();
    }

    [HttpPut("disable/{id}")]
    public async Task<IActionResult> Disable(int id)
    {
        await _provinceRepo.DisableAsync(id);
        return NoContent();
    }
}
