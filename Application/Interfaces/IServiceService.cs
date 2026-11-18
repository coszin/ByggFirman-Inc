using Application.CreateDTO;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IServiceService
    {
        Task CreateAsync(CreateServiceDto service);
        Task<ServiceDto?> UpdateAsync(ServiceDto dto);
        Task<bool> DeleteAsync(int id);
        Task<ServiceDto?> GetServiceAsync(int id);
        Task<List<ServiceDto>> GetAllServicesAsync();
    }
}