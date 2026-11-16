using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IServiceService
    {
        Task CreateAsync(Service service);
        Task<Service> UpdateAsync(Service service);
        Task<bool> DeleteAsync(int id);
        Task<Service> GetServiceAsync(int id);
        Task<List<ServiceDto>> GetAllServicesAsync();
    }
}