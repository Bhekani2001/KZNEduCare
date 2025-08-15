using KZNEduCare.Business.Entities;

namespace KZNEduCare.Repository.Interfaces;

public interface IMunicipalityRepository
{
    Task<List<Municipality>> GetAllAsync();
    Task<Municipality?> GetByIdAsync(int id);
    Task AddAsync(Municipality municipality);
    Task UpdateAsync(Municipality municipality);
    Task EnableAsync(int id);
    Task DisableAsync(int id);
}
