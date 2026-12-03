using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class ShiftRepository : IShiftRepository
{

    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    public ShiftRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }
    public async Task CreateAsync(Shift shift)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.shifts.Add(shift);
        await db.SaveChangesAsync();
    }

    public async Task<Shift> UpdateAsync(Shift shift)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var ExistingShift = await db.shifts
            .FirstOrDefaultAsync(s => s.Id == shift.Id);
            
        if(ExistingShift is null)
        {
            return null!;
        }

        ExistingShift.EmployeeId = shift.EmployeeId;
        ExistingShift.PlannedStart = shift.PlannedStart;
        ExistingShift.PlannedEnd = shift.PlannedEnd;
        ExistingShift.ActualStart = shift.ActualStart;
        ExistingShift.ActualEnd = shift.ActualEnd;

        await db.SaveChangesAsync();
        return ExistingShift;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var shift = await db.shifts.FirstOrDefaultAsync(s => s.Id == id);
        if(shift is null)
        {
            return false;
        }

        db.shifts.Remove(shift);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<Shift> GetShiftByEmployeeAsync(Employee employee)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.shifts
            .Include(s => s.EmployeeId)
            .FirstOrDefaultAsync(s => s.EmployeeId == employee.Id);
    }

    public async Task<IEnumerable<Shift>> GetShiftsByEmployeeIdAsync(int employeeId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.shifts
            .Where(shift => shift.EmployeeId == employeeId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Shift>> GetAllShiftsAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.shifts.ToListAsync();
    }
}
