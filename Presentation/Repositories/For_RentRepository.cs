using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class For_RentRepository : IFor_RentRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    public For_RentRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }
    public async Task CreateAsync(For_Rent for_Rent)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.for_Rents.Add(for_Rent);
        await db.SaveChangesAsync();
    }

    public async Task<For_Rent> UpdateAsync(For_Rent for_Rent)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var ExistingFor_Rent = await db.for_Rents
            .FirstOrDefaultAsync(i => i.Id == for_Rent.Id);

        if (ExistingFor_Rent is null)
        {
            return null!;
        }

        ExistingFor_Rent.Name = for_Rent.Name;
        ExistingFor_Rent.Description = for_Rent.Description;
        ExistingFor_Rent.Amount = for_Rent.Amount;
        ExistingFor_Rent.HourlyRate = for_Rent.HourlyRate;

        await db.SaveChangesAsync();
        return ExistingFor_Rent;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var for_Rent = await db.for_Rents.FirstOrDefaultAsync(s => s.Id == id);
        if (for_Rent is null)
        {
            return false;
        }

        db.for_Rents.Remove(for_Rent);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<For_Rent> GetFor_RentByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.for_Rents
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<For_Rent>> GetAllFor_RentAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.for_Rents.ToListAsync();
    }
}
