using KZNEduCare.Business.Data;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KZNEduCare.Repository.Implementations;

public class DistrictRepository : IDistrictRepository
{
    private readonly EduCareDbContext _db;
    public DistrictRepository(EduCareDbContext db) => _db = db;

    public async Task<List<District>> GetAllAsync() =>
        await _db.Districts
                 .Include(d => d.Province)
                 .Where(d => d.IsEnabled && d.Province.IsEnabled)
                 .ToListAsync();

    public async Task<District?> GetByIdAsync(int id) =>
        await _db.Districts
                 .Include(d => d.Province)
                 .FirstOrDefaultAsync(d => d.Id == id && d.IsEnabled && d.Province.IsEnabled);

    public async Task AddAsync(District district)
    {
        _db.Districts.Add(district);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(District district)
    {
        _db.Districts.Update(district);
        await _db.SaveChangesAsync();
    }

    public async Task EnableAsync(int id)
    {
        var district = await _db.Districts.FindAsync(id);
        if (district != null)
        {
            district.IsEnabled = true;
            await _db.SaveChangesAsync();
        }
    }

    public async Task DisableAsync(int id)
    {
        var district = await _db.Districts.FindAsync(id);
        if (district != null)
        {
            district.IsEnabled = false;
            await _db.SaveChangesAsync();
        }
    }
}
