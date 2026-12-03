using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class CustomerComplaintsRepository : ICustomerComplaintsRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public CustomerComplaintsRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task CreateAsync(CustomerComplaints customerComplaint)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.customerComplaints.Add(customerComplaint);
        await db.SaveChangesAsync();
    }

    public async Task<CustomerComplaints> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.customerComplaints.FindAsync(id);
    }

    public async Task UpdateAsync(CustomerComplaints customerComplaint)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.customerComplaints.Update(customerComplaint);
        await db.SaveChangesAsync();
    }

    public async Task <bool> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var complaint = await db.customerComplaints.FindAsync(id);
        if (complaint != null)
        {
            db.customerComplaints.Remove(complaint);
            await db.SaveChangesAsync();
            return true;
        }
        return false;
    }
    public async Task<List<CustomerComplaints>> GetAllAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.customerComplaints.ToListAsync();
    }
    public async Task SaveChangesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await db.SaveChangesAsync();
    }


}
