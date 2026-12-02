using Domain.Entities;
using Application.DtoModels;

namespace Application.Interfaces
{
    public interface IEmployeeService
    {
        Task CreateAsync(Employee employee);
        Task<Employee> UpdateAsync(Employee employee);
        Task<bool> DeleteAsync(int id);
        Task<Employee> GetEmployeeByIdAsync(int id);
        Task<Employee?> GetEmployeeByAspNetUserIdAsync(string aspNetUserId);
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<IEnumerable<EmployeeUserDto>> GetUsersByDepartment(int departmentId);
        Task<IEnumerable<EmployeeSalaryInfo>> GetTaxbracketsAndSalary(Employee employee);
        Task SaveChangesAsync();
    }
}