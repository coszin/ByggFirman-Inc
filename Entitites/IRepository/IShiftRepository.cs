using Domain.Entities;

namespace Domain.IRepository
{
    public interface IShiftRepository
    {
        Task CreateAsync(Shift shift);
        Task<Shift> UpdateAsync(Shift shift);
        Task<bool> DeleteAsync(int id);
        Task<Shift> GetShiftByEmployeeAsync(Employee employee);
        Task<IEnumerable<Shift>> GetAllShiftsAsync();
    }
}