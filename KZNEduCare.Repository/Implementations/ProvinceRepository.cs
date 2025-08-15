using KZNEduCare.Business.Data;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KZNEduCare.Repository.Implementations;

public class ProvinceRepository : IProvinceRepository
{
    private readonly EduCareDbContext _db;
    public ProvinceRepository(EduCareDbContext db) => _db = db;

    public async Task<List<Province>> GetAllAsync() =>
        await _db.Provinces
                 .Where(p => p.IsEnabled)
                 .ToListAsync();

    public async Task<Province?> GetByIdAsync(int id) =>
        await _db.Provinces.FirstOrDefaultAsync(p => p.Id == id && p.IsEnabled);

    public async Task AddAsync(Province province)
    {
        _db.Provinces.Add(province);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Province province)
    {
        _db.Provinces.Update(province);
        await _db.SaveChangesAsync();
    }

    public async Task EnableAsync(int id)
    {
        var province = await _db.Provinces.FindAsync(id);
        if (province != null && !province.IsEnabled)
        {
            province.IsEnabled = true;
            _db.Provinces.Update(province);
            await _db.SaveChangesAsync();
        }
    }

    public async Task DisableAsync(int id)
    {
        var province = await _db.Provinces.FindAsync(id);
        if (province != null && province.IsEnabled)
        {
            province.IsEnabled = false;
            _db.Provinces.Update(province);
            await _db.SaveChangesAsync();
        }
    }
}
