using Entities.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class CustomerDocumentsRepository (ApplicationDbContext db) : ICustomerDocumentsRepository
{
    public async Task CreateAsync(CustomerDocuments customerDocument)
    {
        db.customerDocuments.Add(customerDocument);
        await db.SaveChangesAsync();
    }

    public async Task<CustomerDocuments> GetByIdAsync(int customerId, int documentId)
    {
        return await db.customerDocuments.FindAsync(customerId, documentId);
    }

    public async Task UpdateAsync(CustomerDocuments customerDocument)
    {
        db.customerDocuments.Update(customerDocument);
        await db.SaveChangesAsync();
    }

    public async Task <bool> DeleteAsync(int customerId, int documentId)
    {
        var document = await db.customerDocuments.FindAsync(customerId, documentId);
        if (document != null)
        {
            db.customerDocuments.Remove(document);
            await db.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<List<CustomerDocuments>> GetAllAsync(int customerId)
    {
        return await db.customerDocuments.Where(d => d.CustomerId == customerId).ToListAsync();
    }
    public async Task SaveChangesAsync()
    {
        await db.SaveChangesAsync();
    }
}