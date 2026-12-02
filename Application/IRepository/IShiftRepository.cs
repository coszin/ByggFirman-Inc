using Domain.Entities;

namespace Application.IRepository
{
    public interface IShiftRepository
    {
        Task CreateAsync(Shift shift);
        Task<Shift> UpdateAsync(Shift shift);
        Task<bool> DeleteAsync(int id);
        Task<Shift> GetShiftByEmployeeAsync(Employee employee);
        Task<IEnumerable<Shift>> GetShiftsByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<Shift>> GetAllShiftsAsync();
    }
}