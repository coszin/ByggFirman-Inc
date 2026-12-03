using Domain.Entities;

namespace Application.Interfaces
{
    public interface IShiftService
    {
        Task CreateAsync(Shift shift);
        Task<Shift> UpdateAsync(Shift shift);
        Task<bool> DeleteAsync(int id);
        Task<Shift> GetShiftByEmployeeAsync(Employee employee);
        Task<IEnumerable<Shift>> GetShiftsByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<Shift>> GetAllShiftsAsync();
    }
}