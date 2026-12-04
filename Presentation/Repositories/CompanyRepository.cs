using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design.Internal;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Infrastructure.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public CompanyRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task CreateAsync(Company company)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Companies.Add(company);
        await db.SaveChangesAsync();
    }

    public async Task<Company> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Companies.FindAsync(id);
    }

    public async Task UpdateAsync(Company company)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Companies.Update(company);
        await db.SaveChangesAsync();
    }
    public async Task<bool> DeleteAsync(Company company)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var existingCompany = await db.Companies.FindAsync(company.Id);
        if (existingCompany != null)
        {
            db.Companies.Remove(existingCompany);
            await db.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<List<Company>> GetAllAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Companies.ToListAsync();
    }

}