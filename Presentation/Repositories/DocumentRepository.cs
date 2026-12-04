using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public DocumentRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task CreateAsync(Document document)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.documents.Add(document);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Document document)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.documents.Remove(document);
        await db.SaveChangesAsync();
    }

    public async Task<List<Document>> GetAllAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.documents
            .ToListAsync();
    }

    public async Task<Document?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.documents
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task UpdateAsync(Document document)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.documents.Update(document);
        await db.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await db.SaveChangesAsync();
    }
}
