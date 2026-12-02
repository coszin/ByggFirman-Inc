using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeders;

public static class SeedEmployee
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().HasData(
            new Employee
            {
                Id = 1,
                AspNetUser_Id = "employee-user-001",
                DepartmentId = 1,
                HourlyWage = 185.00m,
                Description = "Sales employee",
                RecrutmentDay = new DateTime(2026, 1, 15)
            },
            new Employee
            {
                Id = 2,
                AspNetUser_Id = "employee-user-002",
                DepartmentId = 2,
                HourlyWage = 210.00m,
                Description = "HR employee",
                RecrutmentDay = new DateTime(2026, 2, 1)
            },
            new Employee
            {
                Id = 3,
                AspNetUser_Id = "employee-user-003",
                DepartmentId = 3,
                HourlyWage = 220.00m,
                Description = "Construction employee",
                RecrutmentDay = new DateTime(2026, 2, 15)
            });

        for (var employeeNumber = 4; employeeNumber <= 10; employeeNumber++)
        {
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = employeeNumber,
                    AspNetUser_Id = $"employee-user-{employeeNumber:000}",
                    DepartmentId = 3,
                    HourlyWage = 200.00m,
                    Description = "Construction employee",
                    RecrutmentDay = new DateTime(2026, 3, employeeNumber)
                });
        }
    }
}