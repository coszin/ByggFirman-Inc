using Domain.Entities;
using Application.IRepository;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class CustomerComplaintsRepository : ICustomerComplaintsRepository
{
    private readonly ApplicationDbContext _db;

    public CustomerComplaintsRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task CreateAsync(CustomerComplaints customerComplaint)
    {
        _db.customerComplaints.Add(customerComplaint);
        await _db.SaveChangesAsync();
    }

    public async Task<CustomerComplaints> GetByIdAsync(int id)
    {
        return await _db.customerComplaints.FindAsync(id);
    }

    public async Task UpdateAsync(CustomerComplaints customerComplaint)
    {
        _db.customerComplaints.Update(customerComplaint);
        await _db.SaveChangesAsync();
    }

    public async Task <bool> DeleteAsync(int id)
    {
        var complaint = await _db.customerComplaints.FindAsync(id);
        if (complaint != null)
        {
            _db.customerComplaints.Remove(complaint);
            await _db.SaveChangesAsync();
            return true;
        }
        return false;
    }
    public async Task<List<CustomerComplaints>> GetAllAsync()
    {
        return await _db.customerComplaints.ToListAsync();
    }
    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }


}
