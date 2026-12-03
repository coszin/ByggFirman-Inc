using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class LazyWorkerRepository : ILazyWorkerRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public LazyWorkerRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task CreateAsync(LazyWorker lazyWorker)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.lazyWorkers.Add(lazyWorker);
        await db.SaveChangesAsync();
    }

    public async Task<LazyWorker> UpdateAsync(LazyWorker lazyWorker)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var ExistinglazyWorker = await db.lazyWorkers
            .FirstOrDefaultAsync(s => s.Id == lazyWorker.Id);

        if (ExistinglazyWorker is null)
        {
            return null!;
        }

        ExistinglazyWorker.EmployeeId = lazyWorker.EmployeeId;
        ExistinglazyWorker.Reason = lazyWorker.Reason;
        ExistinglazyWorker.StartDate = lazyWorker.StartDate;
        ExistinglazyWorker.EndDate = lazyWorker.EndDate;

        await db.SaveChangesAsync();
        return ExistinglazyWorker;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var LazyWorkers = await db.lazyWorkers.FirstOrDefaultAsync(s => s.Id == id);
        if (LazyWorkers is null)
        {
            return false;
        }

        db.lazyWorkers.Remove(LazyWorkers);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<LazyWorker> GetlazyWorkerByEmployeeAsync(Employee employee)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.lazyWorkers
            .Include(s => s.EmployeeId)
            .FirstOrDefaultAsync(s => s.EmployeeId == employee.Id);
    }

    public async Task<IEnumerable<LazyWorker>> GetAllLazyWorkersAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.lazyWorkers.ToListAsync();
    }
}
