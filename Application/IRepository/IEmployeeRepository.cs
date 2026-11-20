using Domain.Entities;
using Domain.DtoModels;

namespace Domain.IRepository;

public interface IEmployeeRepository
{
    Task CreateAsync(Employee employee);
    Task<Employee> UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(int id);
    Task<Employee> GetEmployeeByIdAsync(int id);
    Task<List<Employee>> GetAllEmployeesAsync();
    Task<List<EmployeeUserDto>> GetUsersByDepartment(int departmentId);
    Task<List<EmployeeSalaryInfo>> GetTaxbracketsAndSalary(Employee employee);
    Task SaveChangesAsync();
}