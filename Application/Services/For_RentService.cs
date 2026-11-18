using Application.CreateDTO;
using Application.DTOs;
using Application.Mapping;
using Domain.Entities;
using Domain.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class For_RentService : IFor_RentService
{
    private readonly IFor_RentRepository _repository;
    public For_RentService(IFor_RentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<For_RentDto>> GetAllFor_RentAsync()
    {
        var items = await _repository.GetAllFor_RentAsync();
        return items.Select(r => r.ToDto()).ToList();
    }
    public async Task<For_RentDto> GetFor_RentByIdAsync(int id)
    {
        var item = await _repository.GetFor_RentByIdAsync(id);
        return item?.ToDto();
    }
    public async Task CreateAsync(CreateFor_RentDto dto)
    {
        var item = new For_Rent
        {
            Name = dto.Name,
            HourlyRate = dto.HourlyRate,
            Amount = dto.Amount,
            Description = dto.Description
        };
        await _repository.CreateAsync(item);
    }
    public async Task<For_RentDto> UpdateAsync(For_RentDto dto)
    {
        var item = await _repository.GetFor_RentByIdAsync(dto.Id);
        if (item is null) return null;

        item.Name = dto.Name;
        item.HourlyRate = dto.HourlyRate;
        item.Amount = dto.Amount;
        item.Description = dto.Description;

        var updated = await _repository.UpdateAsync(item);
        return updated.ToDto();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }



}