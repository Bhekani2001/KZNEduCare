using KZNEduCare.Business.Data;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KZNEduCare.Repository.Implementations;

public class SchoolRepository : ISchoolRepository
{
    private readonly EduCareDbContext _db;
    public SchoolRepository(EduCareDbContext db) => _db = db;

    public async Task<List<School>> GetAllAsync() =>
        await _db.Schools
                 .Include(s => s.Municipality)
                 .ThenInclude(m => m.District)
                 .ThenInclude(d => d.Province)
                 .Where(s => s.IsEnabled && s.Municipality.IsEnabled && s.Municipality.District.IsEnabled && s.Municipality.District.Province.IsEnabled)
                 .ToListAsync();

    public async Task<School?> GetByIdAsync(int id) =>
        await _db.Schools
                 .Include(s => s.Municipality)
                 .ThenInclude(m => m.District)
                 .ThenInclude(d => d.Province)
                 .FirstOrDefaultAsync(s => s.Id == id && s.IsEnabled && s.Municipality.IsEnabled && s.Municipality.District.IsEnabled && s.Municipality.District.Province.IsEnabled);

    public async Task AddAsync(School school)
    {
        _db.Schools.Add(school);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(School school)
    {
        _db.Schools.Update(school);
        await _db.SaveChangesAsync();
    }

    public async Task EnableAsync(int id)
    {
        var school = await _db.Schools.FindAsync(id);
        if (school != null)
        {
            school.IsEnabled = true;
            await _db.SaveChangesAsync();
        }
    }

    public async Task DisableAsync(int id)
    {
        var school = await _db.Schools.FindAsync(id);
        if (school != null)
        {
            school.IsEnabled = false;
            await _db.SaveChangesAsync();
        }
    }
}
