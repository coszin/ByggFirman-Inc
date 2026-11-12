using Entities.Entities;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class CustomerRepository (ApplicationDbContext db) : ICustomerRepository
{
    public async Task CreateAsync(Customer customer)
    {
        db.customers.Add(customer);
        await db.SaveChangesAsync();
    }
    public async Task<Customer> GetByIdAsync(int id)
    {
        return await db.customers.FindAsync(id);
    }
    public async Task UpdateAsync(Customer customer)
    {
        db.customers.Update(customer);
        await db.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var customer = await db.customers.FindAsync(id);
        if (customer != null)
        {
            db.customers.Remove(customer);
            await db.SaveChangesAsync();
        }
    }
}
