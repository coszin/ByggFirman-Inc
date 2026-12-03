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
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    public EmployeeRepository(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;

    }
    public async Task CreateAsync(Employee employee)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.employees.Add(employee);
        await db.SaveChangesAsync();
    }

    public async Task<Employee> UpdateAsync(Employee employee)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var ExistingEmployee = await db.employees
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

        await db.SaveChangesAsync();
        return ExistingEmployee;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var employee = await db.employees.FirstOrDefaultAsync(s => s.Id == id);
        if (employee is null)
        {
            return false;
        }

        db.employees.Remove(employee);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<Employee> GetEmployeeByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.employees
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Employee?> GetEmployeeByAspNetUserIdAsync(string aspNetUserId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.employees
            .FirstOrDefaultAsync(employee => employee.AspNetUser_Id == aspNetUserId);
    }

    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.employees.ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await db.SaveChangesAsync();
    }

    public async Task<List<EmployeeUserDto>> GetUsersByDepartment(int departmentId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.employees
            .Where(e => e.DepartmentId == departmentId)
            .Join(db.Users,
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
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.employees
            .Where(e => e.Id == employee.Id)
            .Join(db.infos,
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
