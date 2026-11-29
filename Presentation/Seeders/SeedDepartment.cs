using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeders;

public static class SeedDepartment
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>().HasData(
            new Department
            {
                Id = 1,
                Name = "Sales",
                WorkTask = "Sales"
            },
            new Department
            {
                Id = 2,
                Name = "HR",
                WorkTask = "Human Resources"
            },
            new Department
            {
                Id = 3,
                Name = "Construction",
                WorkTask = "Construction"
            });
    }
}
