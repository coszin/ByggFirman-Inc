using Application.IRepository;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class ImgRepository : IImgRepository
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public ImgRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }
    public async Task CreateAsync(Img img)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.imgs.Add(img);
        await db.SaveChangesAsync();
    }

    public async Task<Img> UpdateAsync(Img img)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var ExistingImg = await db.imgs
            .FirstOrDefaultAsync(i => i.Id == img.Id);

        if (ExistingImg is null)
        {
            return null!;
        }

        ExistingImg.ImgData = img.ImgData;

        await db.SaveChangesAsync();
        return ExistingImg;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var img = await db.imgs.FirstOrDefaultAsync(s => s.Id == id);
        if (img is null)
        {
            return false;
        }

        db.imgs.Remove(img);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<Img> GetImgByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.imgs
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Img>> GetAllImgAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.imgs.ToListAsync();
    }
}
