using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class CustomerDocumentsRepository : ICustomerDocumentsRepository
{
    private readonly ApplicationDbContext _db;

    public CustomerDocumentsRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task CreateAsync(CustomerDocuments customerDocument)
    {
        _db.customerDocuments.Add(customerDocument);
        await _db.SaveChangesAsync();
    }

    public async Task<CustomerDocuments> GetByIdAsync(int customerId, int documentId)
    {
        return await _db.customerDocuments.FindAsync(customerId, documentId);
    }

    public async Task UpdateAsync(CustomerDocuments customerDocument)
    {
        _db.customerDocuments.Update(customerDocument);
        await _db.SaveChangesAsync();
    }

    public async Task <bool> DeleteAsync(int customerId, int documentId)
    {
        var document = await _db.customerDocuments.FindAsync(customerId, documentId);
        if (document != null)
        {
            _db.customerDocuments.Remove(document);
            await _db.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<List<CustomerDocuments>> GetAllAsync(int customerId)
    {
        return await _db.customerDocuments.Where(d => d.CustomerId == customerId).ToListAsync();
    }
    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}