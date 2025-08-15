using KZNEduCare.Business.Entities;

namespace KZNEduCare.Repository.Interfaces;

public interface IDistrictRepository
{
    Task<List<District>> GetAllAsync();
    Task<District?> GetByIdAsync(int id);
    Task AddAsync(District district);
    Task UpdateAsync(District district);
    Task EnableAsync(int id);
    Task DisableAsync(int id);
}
