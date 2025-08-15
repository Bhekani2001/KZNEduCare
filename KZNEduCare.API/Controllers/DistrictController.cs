using KZNEduCare.API.DTOs;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KZNEduCare.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DistrictController : ControllerBase
{
    private readonly IDistrictRepository _districtRepo;

    public DistrictController(IDistrictRepository districtRepo)
    {
        _districtRepo = districtRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var districts = await _districtRepo.GetAllAsync();
        var result = districts.Select(d => new DistrictDto
        {
            Id = d.Id,
            Name = d.Name,
            IsEnabled = d.IsEnabled,
            ProvinceId = d.ProvinceId,
            ProvinceName = d.Province?.Name ?? ""
        }).ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var d = await _districtRepo.GetByIdAsync(id);
        if (d == null) return NotFound();

        var result = new DistrictDto
        {
            Id = d.Id,
            Name = d.Name,
            IsEnabled = d.IsEnabled,
            ProvinceId = d.ProvinceId,
            ProvinceName = d.Province?.Name ?? ""
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] DistrictDto dto)
    {
        var district = new District
        {
            Name = dto.Name,
            IsEnabled = dto.IsEnabled,
            ProvinceId = dto.ProvinceId
        };
        await _districtRepo.AddAsync(district);

        var result = new DistrictDto
        {
            Id = district.Id,
            Name = district.Name,
            IsEnabled = district.IsEnabled,
            ProvinceId = district.ProvinceId,
            ProvinceName = district.Province?.Name ?? ""
        };

        return CreatedAtAction(nameof(GetById), new { id = district.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] DistrictDto dto)
    {
        if (id != dto.Id) return BadRequest();

        var district = await _districtRepo.GetByIdAsync(id);
        if (district == null) return NotFound();

        district.Name = dto.Name;
        district.IsEnabled = dto.IsEnabled;
        district.ProvinceId = dto.ProvinceId;

        await _districtRepo.UpdateAsync(district);
        return NoContent();
    }

    [HttpPut("enable/{id}")]
    public async Task<IActionResult> Enable(int id)
    {
        await _districtRepo.EnableAsync(id);
        return NoContent();
    }

    [HttpPut("disable/{id}")]
    public async Task<IActionResult> Disable(int id)
    {
        await _districtRepo.DisableAsync(id);
        return NoContent();
    }
}
