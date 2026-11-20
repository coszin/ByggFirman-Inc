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
    private readonly ApplicationDbContext _db;
    public LazyWorkerRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task CreateAsync(LazyWorker lazyWorker)
    {
        _db.lazyWorkers.Add(lazyWorker);
        await _db.SaveChangesAsync();
    }

    public async Task<LazyWorker> UpdateAsync(LazyWorker lazyWorker)
    {
        var ExistinglazyWorker = await _db.lazyWorkers
            .FirstOrDefaultAsync(s => s.Id == lazyWorker.Id);

        if (ExistinglazyWorker is null)
        {
            return null!;
        }

        ExistinglazyWorker.EmployeeId = lazyWorker.EmployeeId;
        ExistinglazyWorker.Reason = lazyWorker.Reason;
        ExistinglazyWorker.StartDate = lazyWorker.StartDate;
        ExistinglazyWorker.EndDate = lazyWorker.EndDate;

        await _db.SaveChangesAsync();
        return ExistinglazyWorker;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var LazyWorkers = await _db.lazyWorkers.FirstOrDefaultAsync(s => s.Id == id);
        if (LazyWorkers is null)
        {
            return false;
        }

        _db.lazyWorkers.Remove(LazyWorkers);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<LazyWorker> GetlazyWorkerByEmployeeAsync(Employee employee)
    {
        return await _db.lazyWorkers
            .Include(s => s.EmployeeId)
            .FirstOrDefaultAsync(s => s.EmployeeId == employee.Id);
    }

    public async Task<IEnumerable<LazyWorker>> GetAllLazyWorkersAsync()
    {
        return await _db.lazyWorkers.ToListAsync();
    }
}
