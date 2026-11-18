using Application.CreateDTO;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces;

public interface IShiftService
{
    Task CreateAsync(CreateShiftDto dto);
    Task<ShiftDto> UpdateAsync(ShiftDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<ShiftDto>> GetShiftByEmployeeAsync(int employeeId);
    Task<ShiftDto?> GetShiftAsync(int id);
    Task<IEnumerable<ShiftDto>> GetAllShiftsAsync();
}