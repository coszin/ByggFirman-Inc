using Domain.Entities;
using Application.IRepository;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class For_RentRepository : IFor_RentRepository
{
    private readonly ApplicationDbContext _db;
    public For_RentRepository(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task CreateAsync(For_Rent for_Rent)
    {
        _db.for_Rents.Add(for_Rent);
        await _db.SaveChangesAsync();
    }

    public async Task<For_Rent> UpdateAsync(For_Rent for_Rent)
    {
        var ExistingFor_Rent = await _db.for_Rents
            .FirstOrDefaultAsync(i => i.Id == for_Rent.Id);

        if (ExistingFor_Rent is null)
        {
            return null!;
        }

        ExistingFor_Rent.Name = for_Rent.Name;
        ExistingFor_Rent.Description = for_Rent.Description;
        ExistingFor_Rent.Amount = for_Rent.Amount;
        ExistingFor_Rent.HourlyRate = for_Rent.HourlyRate;

        await _db.SaveChangesAsync();
        return ExistingFor_Rent;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var for_Rent = await _db.for_Rents.FirstOrDefaultAsync(s => s.Id == id);
        if (for_Rent is null)
        {
            return false;
        }

        _db.for_Rents.Remove(for_Rent);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<For_Rent> GetFor_RentByIdAsync(int id)
    {
        return await _db.for_Rents
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<For_Rent>> GetAllFor_RentAsync()
    {
        return await _db.for_Rents.ToListAsync();
    }

    public Task<Type> GetDataTypeAsync()
    {
        return Task.FromResult(typeof(For_Rent));
    }
}
