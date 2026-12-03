using Domain.Entities;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Application.IRepository;

namespace Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public CustomerRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task CreateAsync(Customer customer)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.customers.Add(customer);
        await db.SaveChangesAsync();
    }
    public async Task<Customer?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.customers.FindAsync(id);
    }
    public async Task UpdateAsync(Customer customer)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.customers.Update(customer);
        await db.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var customer = await db.customers.FindAsync(id);
        if (customer != null)
        {
            db.customers.Remove(customer);
            await db.SaveChangesAsync();
        }
    }

    public async Task<ICollection<Customer>> GetAllAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.customers.ToListAsync();
    }
}
