using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Application.IRepository;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _context;

    public DepartmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(Department department)
    {
        _context.departments.Add(department);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Department department)
    {
        _context.departments.Remove(department);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Department>> GetAllAsync()
    {
        return await _context.departments
            .OrderByDescending(d => d.employees.Count())
            .ToListAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _context.departments
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task UpdateAsync(Department department)
    {
        _context.departments.Update(department);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
