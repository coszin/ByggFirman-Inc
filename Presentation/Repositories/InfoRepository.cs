using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class InfoRepository : IInfoRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public InfoRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }
    public async Task CreateAsync(Info info)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.infos.Add(info);
    }

    public async Task<Info> UpdateAsync(Info info)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var ExistingInfo = await db.infos
            .FirstOrDefaultAsync(i => i.Id == info.Id);

        if (ExistingInfo is null)
        {
            return null!;
        }

        ExistingInfo.BankInfo = info.BankInfo;
        ExistingInfo.SocialSecurityNum = info.SocialSecurityNum;
        ExistingInfo.TaxBracket = info.TaxBracket;
        ExistingInfo.VacationDays = info.VacationDays;

        await db.SaveChangesAsync();
        return ExistingInfo;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var info = await db.infos.FirstOrDefaultAsync(s => s.Id == id);
        if (info is null)
        {
            return false;
        }

        db.infos.Remove(info);
        return true;
    }

    public async Task<Info> GetInfoByEmployeeAsync(Employee employee)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.infos
            .Include(s => s.employee)
            .FirstOrDefaultAsync(s => s.employee.Id == employee.Id);
    }

    public async Task<IEnumerable<Info>> GetAllInfoAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.infos.ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await db.SaveChangesAsync();
    }
}
