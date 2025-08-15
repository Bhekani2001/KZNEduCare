using KZNEduCare.Business.Entities;

namespace KZNEduCare.Repository.Interfaces;

public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task AddAsync(Student student);
    Task UpdateAsync(Student student);
    Task EnableAsync(int id);
    Task DisableAsync(int id);
}
