using System;
using System.Collections.Generic;
using System.Text;
using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public DepartmentRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task CreateAsync(Department department)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.departments.Add(department);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Department department)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.departments.Remove(department);
        await db.SaveChangesAsync();
    }

    public async Task<List<Department>> GetAllAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.departments
            .OrderByDescending(d => d.employees.Count())
            .ToListAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.departments
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task UpdateAsync(Department department)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.departments.Update(department);
        await db.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await db.SaveChangesAsync();
    }
}
