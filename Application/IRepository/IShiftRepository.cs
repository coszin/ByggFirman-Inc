using Domain.Entities;

namespace Domain.IRepository;

public interface IShiftRepository
{
    Task CreateAsync(Shift shift);
    Task<Shift> UpdateAsync(Shift shift);
    Task<bool> DeleteAsync(int id);
    Task<List<Shift>> GetShiftByEmployeeAsync(int employeeId);
    Task<Shift?> GetShiftAsync(int id);
    Task<IEnumerable<Shift>> GetAllShiftsAsync();
}