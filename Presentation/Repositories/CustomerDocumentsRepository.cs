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
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public CustomerDocumentsRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task CreateAsync(CustomerDocuments customerDocument)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.customerDocuments.Add(customerDocument);
        await db.SaveChangesAsync();
    }

    public async Task<CustomerDocuments> GetByIdAsync(int customerId, int documentId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.customerDocuments.FindAsync(customerId, documentId);
    }

    public async Task UpdateAsync(CustomerDocuments customerDocument)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.customerDocuments.Update(customerDocument);
        await db.SaveChangesAsync();
    }

    public async Task <bool> DeleteAsync(int customerId, int documentId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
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
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.customerDocuments.Where(d => d.CustomerId == customerId).ToListAsync();
    }
    public async Task SaveChangesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await db.SaveChangesAsync();
    }
}