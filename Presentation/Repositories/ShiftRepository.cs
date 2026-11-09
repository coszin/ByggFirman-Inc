using Entities.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Shifts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class ShiftRepository(ApplicationDbContext db) : IShiftRepository
{
    public async Task CreateAsync(Shift shift)
    {
        db.shifts.Add(shift);
        await db.SaveChangesAsync();
    }
}
