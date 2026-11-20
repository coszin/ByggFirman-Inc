using Domain.Entities;

namespace Application.IRepository
{
    public interface IServiceRepository
    {
        Task CreateAsync(Service service);
        Task<Service> UpdateAsync(Service service);
        Task<bool> DeleteAsync(int id);
        Task<Service?> GetServiceAsync(int id);
        Task<IEnumerable<Service>> GetAllServicesAsync();
    }
}