using KZNEduCare.Business.Entities;

namespace KZNEduCare.Repository.Interfaces;

public interface ISchoolRepository
{
    Task<List<School>> GetAllAsync();
    Task<School?> GetByIdAsync(int id);
    Task AddAsync(School school);
    Task UpdateAsync(School school);
    Task EnableAsync(int id);
    Task DisableAsync(int id);
}
