using Application.CreateDTO;
using Application.DTOs;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Domain.IRepository;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Application.Services;

public class ShiftService : IShiftService
{
    private readonly IShiftRepository _repository;

    public ShiftService(IShiftRepository repository)
    {
        _repository = repository;
    }
    public async Task<IEnumerable<ShiftDto>> GetAllShiftsAsync()
    {
        var shifts = await _repository.GetAllShiftsAsync();
        return shifts.Select(s => s.ToDto()).ToList();
    }

    public async Task<ShiftDto?> GetShiftAsync(int id)
    {
        var shift = await _repository.GetShiftAsync(id);
        return shift?.ToDto();
    }

    public async Task CreateAsync(CreateShiftDto dto)
    {
        if (dto.PlannedEnd <= dto.PlannedStart)
            throw new ArgumentException("PlannedEnd must be after PlannedStart");

        var shift = new Shift
        {
            EmployeeId = dto.EmployeeId,
            PlannedStart = dto.PlannedStart,
            PlannedEnd = dto.PlannedEnd
        };
        await _repository.CreateAsync(shift);
    }

    public async Task<ShiftDto> UpdateAsync(ShiftDto dto)
    {
        var shift = await _repository.GetShiftAsync(dto.Id);
        if (shift is null) return null;

        if (dto.PlannedEnd <= dto.PlannedStart)
            throw new ArgumentException("PlannedEnd must be after PlannedStart");

        shift.EmployeeId = dto.EmployeeId;
        shift.PlannedStart = dto.PlannedStart;
        shift.PlannedEnd = dto.PlannedEnd;
        shift.ActualStart = dto.ActualStart;
        shift.ActualEnd = dto.ActualEnd;

        var updated = await _repository.UpdateAsync(shift);
        return updated.ToDto();
    }

    public async Task<bool> DeleteAsync(int id) 
    { 
        return await _repository.DeleteAsync(id);
    }
    public async Task<List<ShiftDto>> GetShiftByEmployeeAsync(int employeeId)
    {
        var shifts = await _repository.GetShiftByEmployeeAsync(employeeId);
        return shifts.Select(s => s.ToDto()).ToList();
    }


    

}
