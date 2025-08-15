using KZNEduCare.Business.Entities;

namespace KZNEduCare.Repository.Interfaces;

public interface IProvinceRepository
{
    Task<List<Province>> GetAllAsync();
    Task<Province?> GetByIdAsync(int id);
    Task AddAsync(Province province);
    Task UpdateAsync(Province province);
    Task EnableAsync(int id);
    Task DisableAsync(int id);
}
