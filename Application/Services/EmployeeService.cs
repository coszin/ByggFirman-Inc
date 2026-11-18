using Application.Interfaces;
using Domain.Entities;
using Domain.DtoModels;
using Domain.IRepository;
using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs;
using Application.CreateDTO;
using Application.Mapping;

namespace Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;
    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
    {
        var employees = await _repository.GetAllEmployeesAsync();
        return employees.Select(e => e.ToDto()).ToList();
    }

    public async Task<EmployeeDto> GetEmployeeByIdAsync(int id)
    {
        var employee = await _repository.GetEmployeeByIdAsync(id);
        return employee.ToDto();
    }

    public async Task CreateAsync(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            AspNetUser_Id = dto.AspNetUserId,
            Description = dto.Description,
            DepartmentId = dto.DepartmentId,
            HourlyWage = dto.HourlyWage
        };
        await _repository.CreateAsync(employee);
    }

    public async Task<EmployeeDto?> UpdateAsync(EmployeeDto dto)
    {
        var employee = await _repository.GetEmployeeByIdAsync(dto.Id);
        if (employee is null) return null;

        employee.Description = dto.Description;
        employee.DepartmentId = dto.DepartmentId;

        await _repository.UpdateAsync(employee);

        // fetch again so the department name matches the new DepartmentId
        var refreshed = await _repository.GetEmployeeByIdAsync(employee.Id);
        return refreshed?.ToDto();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
    
    public async Task<List<EmployeeUserDto>> GetUsersByDepartment(int departmentId)
    {
        return await _repository.GetUsersByDepartment(departmentId);
    }
    
    public async Task<List<EmployeeSalaryInfo>> GetTaxbracketsAndSalary(Employee employee)
    {
        return await _repository.GetTaxbracketsAndSalary(employee);
    }

    public async Task SaveChangesAsync()
    {
        await _repository.SaveChangesAsync();
    }

}