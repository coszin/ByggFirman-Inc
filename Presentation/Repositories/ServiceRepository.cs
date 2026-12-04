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
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    public ServiceRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task CreateAsync(Service service)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.services.Add(service);
        await db.SaveChangesAsync();
    }
    public async Task<Service> UpdateAsync(Service service)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var Existingservice = await db.services
            .FirstOrDefaultAsync(s => s.Id == service.Id);

        if (Existingservice is null)
        {
            return null;
        }

        Existingservice.Name = service.Name;
        Existingservice.Description = service.Description;
        Existingservice.HourlyRate = service.HourlyRate;

        await db.SaveChangesAsync();
        return Existingservice;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var service = await db.services.FirstOrDefaultAsync(s => s.Id == id);
        if (service is null)
        {
            return false;
        }

        db.services.Remove(service);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<Service?> GetServiceAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.services
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Service>> GetAllServicesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.services.ToListAsync();
    }
}
