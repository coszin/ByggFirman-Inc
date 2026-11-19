using Domain.Entities;
using Application.IRepository;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class InfoRepository : IInfoRepository
{
    private readonly ApplicationDbContext _db;
    public InfoRepository(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task CreateAsync(Info info)
    {
        _db.infos.Add(info);
    }

    public async Task<Info> UpdateAsync(Info info)
    {
        var ExistingInfo = await _db.infos
            .FirstOrDefaultAsync(i => i.Id == info.Id);

        if (ExistingInfo is null)
        {
            return null!;
        }

        ExistingInfo.BankInfo = info.BankInfo;
        ExistingInfo.SocialSecurityNum = info.SocialSecurityNum;
        ExistingInfo.TaxBracket = info.TaxBracket;
        ExistingInfo.VacationDays = info.VacationDays;

        await _db.SaveChangesAsync();
        return ExistingInfo;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var info = await _db.infos.FirstOrDefaultAsync(s => s.Id == id);
        if (info is null)
        {
            return false;
        }

        _db.infos.Remove(info);
        return true;
    }

    public async Task<Info> GetInfoByEmployeeAsync(Employee employee)
    {
        return await _db.infos
            .Include(s => s.employee)
            .FirstOrDefaultAsync(s => s.employee.Id == employee.Id);
    }

    public async Task<IEnumerable<Info>> GetAllInfoAsync()
    {
        return await _db.infos.ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}
