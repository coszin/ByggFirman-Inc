using Domain.Entities;
using Domain.DtoModels;
using Application.CreateDTO;
using Application.DTOs;

namespace Application.Interfaces;

public interface IEmployeeService
{
    Task CreateAsync(CreateEmployeeDto dto);
    Task<EmployeeDto?> UpdateAsync(EmployeeDto dto);
    Task<bool> DeleteAsync(int id);
    Task<EmployeeDto> GetEmployeeByIdAsync(int id);
    Task<List<EmployeeDto>> GetAllEmployeesAsync();
    Task<List<EmployeeUserDto>> GetUsersByDepartment(int departmentId);
    Task<List<EmployeeSalaryInfo>> GetTaxbracketsAndSalary(Employee employee);
    Task SaveChangesAsync();
}