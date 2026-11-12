using Entities.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Design.Internal;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Infrastructure.Repositories;

public class CompanyRepository(ApplicationDbContext db) : ICompanyRepository
{
    public async Task CreateAsync(Company company)
    {
        db.Companies.Add(company);
        await db.SaveChangesAsync();
    }

    public async Task<Company> GetByIdAsync(int id)
    {
        return await db.Companies.FindAsync(id);
    }

    public async Task UpdateAsync(Company company)
    {
        db.Companies.Update(company);
        await db.SaveChangesAsync();
    }
    public async Task DeleteAsync(Company company)
    {
        var Company = await db.Companies.FindAsync(company.Id);
        if (company != null)
        {
            db.Companies.Remove(company);
            await db.SaveChangesAsync();
        }
    }
}