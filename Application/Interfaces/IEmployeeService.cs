using Domain.Entities;

namespace Application.Interfaces
{
    public interface IEmployeeService
    {
        Task CreateAsync(Employee employee);
        Task<Employee> UpdateAsync(Employee employee);
        Task<bool> DeleteAsync(int id);
        Task<Employee> GetEmployeeByIdAsync(int id);
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task SaveChangesAsync();
    }
}