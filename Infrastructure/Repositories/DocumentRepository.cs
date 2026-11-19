using Domain.Entities;
using Application.IRepository;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly ApplicationDbContext _context;

    public DocumentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(Document document)
    {
        _context.documents.Add(document);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Document document)
    {
        _context.documents.Remove(document);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Document>> GetAllAsync()
    {
        return await _context.documents
            .ToListAsync();
    }

    public async Task<Document?> GetByIdAsync(int id)
    {
        return await _context.documents
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task UpdateAsync(Document document)
    {
        _context.documents.Update(document);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
