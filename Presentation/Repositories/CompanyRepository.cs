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
    private readonly ApplicationDbContext _db;

    public CompanyRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task CreateAsync(Company company)
    {
        _db.Companies.Add(company);
        await _db.SaveChangesAsync();
    }

    public async Task<Company> GetByIdAsync(int id)
    {
        return await _db.Companies.FindAsync(id);
    }

    public async Task UpdateAsync(Company company)
    {
        _db.Companies.Update(company);
        await _db.SaveChangesAsync();
    }
    public async Task<bool> DeleteAsync(Company company)
    {
        var Company = await _db.Companies.FindAsync(company.Id);
        if (company != null)
        {
            _db.Companies.Remove(company);
            await _db.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<List<Company>> GetAllAsync()
    {
        return await _db.Companies.ToListAsync();
    }

}