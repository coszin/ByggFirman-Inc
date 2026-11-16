using Application.DTOs;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Domain.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class ServiceService : IServiceService
{
    private readonly IServiceRepository _serviceRepository;

    public ServiceService(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task<List<ServiceDto>> GetAllServicesAsync()
    {
        var services = await _serviceRepository.GetAllServicesAsync();
        return services.Select(s => s.ToDto()).ToList();
    }

    public async Task CreateAsync(Service service)
    {
        await _serviceRepository.CreateAsync(service);
    }
    public async Task<Service> UpdateAsync(Service service)
    {
        return await _serviceRepository.UpdateAsync(service);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _serviceRepository.DeleteAsync(id);
    }

    public async Task<Service> GetServiceAsync(int id)
    {
        return await _serviceRepository.GetServiceAsync(id);
    }
}