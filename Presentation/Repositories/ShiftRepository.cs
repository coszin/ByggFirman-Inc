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

    private readonly ApplicationDbContext _db;
    public ShiftRepository(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task CreateAsync(Shift shift)
    {
        _db.shifts.Add(shift);
        await _db.SaveChangesAsync();
    }

    public async Task<Shift> UpdateAsync(Shift shift)
    {
        var ExistingShift = await _db.shifts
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

        await _db.SaveChangesAsync();
        return ExistingShift;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var shift = await _db.shifts.FirstOrDefaultAsync(s => s.Id == id);
        if(shift is null)
        {
            return false;
        }

        _db.shifts.Remove(shift);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<Shift> GetShiftByEmployeeAsync(Employee employee)
    {
        return await _db.shifts
            .Include(s => s.EmployeeId)
            .FirstOrDefaultAsync(s => s.EmployeeId == employee.Id);
    }

    public async Task<IEnumerable<Shift>> GetShiftsByEmployeeIdAsync(int employeeId)
    {
        return await _db.shifts
            .Where(shift => shift.EmployeeId == employeeId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Shift>> GetAllShiftsAsync()
    {
        return await _db.shifts.ToListAsync();
    }
}
