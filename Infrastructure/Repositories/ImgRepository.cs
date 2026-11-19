using Domain.Entities;
using Application.IRepository;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories;

public class ImgRepository : IImgRepository
{
    private readonly ApplicationDbContext _db;
    public ImgRepository(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task CreateAsync(Img img)
    {
        _db.imgs.Add(img);
        await _db.SaveChangesAsync();
    }

    public async Task<Img> UpdateAsync(Img img)
    {
        var ExistingImg = await _db.imgs
            .FirstOrDefaultAsync(i => i.Id == img.Id);

        if (ExistingImg is null)
        {
            return null!;
        }

        ExistingImg.ImgData = img.ImgData;

        await _db.SaveChangesAsync();
        return ExistingImg;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var img = await _db.imgs.FirstOrDefaultAsync(s => s.Id == id);
        if (img is null)
        {
            return false;
        }

        _db.imgs.Remove(img);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<Img> GetImgByIdAsync(int id)
    {
        return await _db.imgs
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Img>> GetAllImgAsync()
    {
        return await _db.imgs.ToListAsync();
    }
}
