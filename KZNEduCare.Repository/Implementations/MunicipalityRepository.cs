using KZNEduCare.Business.Data;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KZNEduCare.Repository.Implementations;

public class MunicipalityRepository : IMunicipalityRepository
{
    private readonly EduCareDbContext _db;
    public MunicipalityRepository(EduCareDbContext db) => _db = db;

    public async Task<List<Municipality>> GetAllAsync() =>
        await _db.Municipalities
                 .Include(m => m.District)
                 .ThenInclude(d => d.Province)
                 .Where(m => m.IsEnabled && m.District.IsEnabled && m.District.Province.IsEnabled)
                 .ToListAsync();

    public async Task<Municipality?> GetByIdAsync(int id) =>
        await _db.Municipalities
                 .Include(m => m.District)
                 .ThenInclude(d => d.Province)
                 .FirstOrDefaultAsync(m => m.Id == id && m.IsEnabled && m.District.IsEnabled && m.District.Province.IsEnabled);

    public async Task AddAsync(Municipality municipality)
    {
        _db.Municipalities.Add(municipality);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Municipality municipality)
    {
        _db.Municipalities.Update(municipality);
        await _db.SaveChangesAsync();
    }

    public async Task EnableAsync(int id)
    {
        var municipality = await _db.Municipalities.FindAsync(id);
        if (municipality != null)
        {
            municipality.IsEnabled = true;
            await _db.SaveChangesAsync();
        }
    }

    public async Task DisableAsync(int id)
    {
        var municipality = await _db.Municipalities.FindAsync(id);
        if (municipality != null)
        {
            municipality.IsEnabled = false;
            await _db.SaveChangesAsync();
        }
    }
}
