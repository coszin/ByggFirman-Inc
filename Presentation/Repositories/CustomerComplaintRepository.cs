using Entities.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class CustomerComplaintsRepository(ApplicationDbContext db) : ICustomerComplaintsRepository
{
    public async Task CreateAsync(CustomerComplaints customerComplaint)
    {
        db.customerComplaints.Add(customerComplaint);
        await db.SaveChangesAsync();
    }

    public async Task<CustomerComplaints> GetByIdAsync(int id)
    {
        return await db.customerComplaints.FindAsync(id);
    }

    public async Task UpdateAsync(CustomerComplaints customerComplaint)
    {
        db.customerComplaints.Update(customerComplaint);
        await db.SaveChangesAsync();
    }

    public async Task <bool> DeleteAsync(int id)
    {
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
        return await db.customerComplaints.ToListAsync();
    }
    public async Task SaveChangesAsync()
    {
        await db.SaveChangesAsync();
    }


}
