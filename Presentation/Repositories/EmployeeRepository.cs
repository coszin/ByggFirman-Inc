using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Application.DtoModels;
using Application.IRepository;

namespace Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _db;
    public EmployeeRepository(ApplicationDbContext db)
    {
        _db = db;

    }
    public async Task CreateAsync(Employee employee)
    {
        _db.employees.Add(employee);
    }

    public async Task<Employee> UpdateAsync(Employee employee)
    {
        var ExistingEmployee = await _db.employees
            .FirstOrDefaultAsync(i => i.Id == employee.Id);

        if (ExistingEmployee is null)
        {
            return null!;
        }

        ExistingEmployee.AspNetUser_Id = employee.AspNetUser_Id;
        ExistingEmployee.DepartmentId = employee.DepartmentId;
        ExistingEmployee.Description = employee.Description;
        ExistingEmployee.RecrutmentDay = employee.RecrutmentDay;
        ExistingEmployee.HourlyWage = employee.HourlyWage;

        await _db.SaveChangesAsync();
        return ExistingEmployee;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _db.employees.FirstOrDefaultAsync(s => s.Id == id);
        if (employee is null)
        {
            return false;
        }

        _db.employees.Remove(employee);
        return true;
    }

    public async Task<Employee> GetEmployeeByIdAsync(int id)
    {
        return await _db.employees
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Employee?> GetEmployeeByAspNetUserIdAsync(string aspNetUserId)
    {
        return await _db.employees
            .FirstOrDefaultAsync(employee => employee.AspNetUser_Id == aspNetUserId);
    }

    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        return await _db.employees.ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task<List<EmployeeUserDto>> GetUsersByDepartment(int departmentId)
    {
        return await _db.employees
            .Where(e => e.DepartmentId == departmentId)
            .Join(_db.Users,
                  e => e.AspNetUser_Id,
                  u => u.Id,
                  (e, u) => new EmployeeUserDto
                  {
                      Id = e.Id,
                      UserName = u.UserName,
                      Email = u.Email
                  })
            .ToListAsync();
    }

    public async Task<IEnumerable<EmployeeSalaryInfo>> GetTaxbracketsAndSalary(Employee employee)
    {
        return await _db.employees
            .Where(e => e.Id == employee.Id)
            .Join(_db.infos,
                e => e.info.Id,
                i => i.Id,
                (e, i) => new EmployeeSalaryInfo
                {
                    TaxBracket = i.TaxBracket,
                    BankInfo = i.BankInfo,
                    HourlyWage = e.HourlyWage
                })
            .ToListAsync();
    }
}
