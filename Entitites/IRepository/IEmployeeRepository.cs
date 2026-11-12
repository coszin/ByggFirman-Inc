using Domain.Entities;

namespace Domain.IRepository
{
    public interface IEmployeeRepository
    {
        Task CreateAsync(Employee employee);
        Task<Employee> UpdateAsync(Employee employee);
        Task<bool> DeleteAsync(int id);
        Task<Employee> GetEmployeeByIdAsync(int id);
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<List<EmployeeUserDto>> GetUsersByDepartment(int departmentId);
        Task SaveChangesAsync();
    }
}