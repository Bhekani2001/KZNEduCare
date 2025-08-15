using KZNEduCare.Business.Data;
using KZNEduCare.Business.Entities;
using KZNEduCare.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KZNEduCare.Repository.Implementations;

public class StudentRepository : IStudentRepository
{
    private readonly EduCareDbContext _db;
    public StudentRepository(EduCareDbContext db) => _db = db;

    public async Task<List<Student>> GetAllAsync() =>
        await _db.Students
                 .Include(st => st.School)
                 .ThenInclude(s => s.Municipality)
                 .ThenInclude(m => m.District)
                 .ThenInclude(d => d.Province)
                 .Where(st => st.IsEnabled &&
                              st.School.IsEnabled &&
                              st.School.Municipality.IsEnabled &&
                              st.School.Municipality.District.IsEnabled &&
                              st.School.Municipality.District.Province.IsEnabled)
                 .ToListAsync();

    public async Task<Student?> GetByIdAsync(int id) =>
        await _db.Students
                 .Include(st => st.School)
                 .ThenInclude(s => s.Municipality)
                 .ThenInclude(m => m.District)
                 .ThenInclude(d => d.Province)
                 .FirstOrDefaultAsync(st => st.Id == id &&
                                           st.IsEnabled &&
                                           st.School.IsEnabled &&
                                           st.School.Municipality.IsEnabled &&
                                           st.School.Municipality.District.IsEnabled &&
                                           st.School.Municipality.District.Province.IsEnabled);

    public async Task AddAsync(Student student)
    {
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Student student)
    {
        _db.Students.Update(student);
        await _db.SaveChangesAsync();
    }

    public async Task EnableAsync(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student != null)
        {
            student.IsEnabled = true;
            await _db.SaveChangesAsync();
        }
    }

    public async Task DisableAsync(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student != null)
        {
            student.IsEnabled = false;
            await _db.SaveChangesAsync();
        }
    }
}
