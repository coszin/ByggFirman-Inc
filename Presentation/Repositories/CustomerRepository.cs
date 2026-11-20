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
    private readonly ApplicationDbContext _db;

    public CustomerRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task CreateAsync(Customer customer)
    {
        _db.customers.Add(customer);
        await _db.SaveChangesAsync();
    }
    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _db.customers.FindAsync(id);
    }
    public async Task UpdateAsync(Customer customer)
    {
        _db.customers.Update(customer);
        await _db.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var customer = await _db.customers.FindAsync(id);
        if (customer != null)
        {
            _db.customers.Remove(customer);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<ICollection<Customer>> GetAllAsync()
    {
        return await _db.customers.ToListAsync();
    }
}
