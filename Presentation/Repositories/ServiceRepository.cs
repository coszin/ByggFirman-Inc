using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly ApplicationDbContext _db;
    public ServiceRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task CreateAsync(Service service)
    {
        _db.services.Add(service);
        await _db.SaveChangesAsync();
    }
    public async Task<Service> UpdateAsync(Service service)
    {
        var Existingservice = await _db.services
            .FirstOrDefaultAsync(s => s.Id == service.Id);

        if (Existingservice is null)
        {
            return null;
        }

        Existingservice.Name = service.Name;
        Existingservice.Description = service.Description;
        Existingservice.HourlyRate = service.HourlyRate;

        await _db.SaveChangesAsync();
        return Existingservice;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var service = await _db.services.FirstOrDefaultAsync(s => s.Id == id);
        if (service is null)
        {
            return false;
        }

        _db.services.Remove(service);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<Service?> GetServiceAsync(int id)
    {
        return await _db.services
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Service>> GetAllServicesAsync()
    {
        return await _db.services.ToListAsync();
    }
}
