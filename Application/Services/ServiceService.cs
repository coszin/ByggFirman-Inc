using Application.CreateDTO;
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
    private readonly IServiceRepository repository;

    public ServiceService(IServiceRepository repository)
    {
        this.repository = repository;
    }

    public async Task<List<ServiceDto>> GetAllServicesAsync()
    {
        var services = await repository.GetAllServicesAsync();
        return services.Select(s => s.ToDto()).ToList();
    }
    public async Task<ServiceDto?> GetServiceAsync(int id)
    {
        var service = await repository.GetServiceAsync(id);
        return service?.ToDto();
    }

    public async Task CreateAsync(CreateServiceDto dto)
    {
        var service = new Service
        {
            Name = dto.Name,
            HourlyRate = dto.HourlyRate,
            Description = dto.Description
        };
        await repository.CreateAsync(service);
    }
    public async Task<ServiceDto?> UpdateAsync(ServiceDto dto)
    {
        var service = await repository.GetServiceAsync(dto.Id);
        if (service is null) return null;

        service.Name = dto.Name;
        service.HourlyRate = dto.HourlyRate;
        service.Description = dto.Description;

        var updated = await repository.UpdateAsync(service);
        return updated.ToDto();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await repository.DeleteAsync(id);
    }

}