using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeders;

public static class SeedIdentityData
{
    private const string SeedPassword = "Employee-2026!";

    public static async Task SeedAsync(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        await CreateRoleAsync(roleManager, "Admin");
        await CreateRoleAsync(roleManager, "Customer");
        await CreateRoleAsync(roleManager, "Employee");
        await CreateRoleAsync(roleManager, "Sales");
        await CreateRoleAsync(roleManager, "HR");
        await CreateRoleAsync(roleManager, "Construction");

        var admin = await CreateUserAsync(userManager, "admin-user-001", "admin@example.com", "Alice Andersson");
        var salesEmployee = await CreateUserAsync(userManager, "employee-user-001", "employee1@example.com", "Emma Svensson");
        var hrEmployee = await CreateUserAsync(userManager, "employee-user-002", "employee2@example.com", "Oscar Larsson");
        var constructionEmployee = await CreateUserAsync(userManager, "employee-user-003", "employee3@example.com", "Liam Johansson");

        await AddRolesAsync(userManager, admin, "Admin");
        await AddRolesAsync(userManager, salesEmployee, "Employee", "Sales");
        await AddRolesAsync(userManager, hrEmployee, "Employee", "HR");
        await AddRolesAsync(userManager, constructionEmployee, "Employee", "Construction");

        var additionalEmployeeNames = new[]
        {
            "Erik Nilsson",
            "Sofia Berg",
            "Noah Lind",
            "Alva Holm",
            "Lucas Ek",
            "Freja Åström",
            "Viktor Lindberg",
            "Astrid Andersson",
            "Hugo Persson",
            "Maja Larsson",
            "William Johansson",
            "Elsa Nilsson",
            "Oliver Eriksson",
            "Wilma Lindberg",
            "Elias Karlsson",
            "Ella Svensson",
            "Leon Axelsson",
            "Alice Magnusson",
            "Adam Bergström",
            "Saga Lind",
            "Isak Holm",
            "Ida Gustafsson",
            "Filip Åström",
            "Linnea Lund",
            "Arvid Berg",
            "Nova Forsberg",
            "Milton Sandberg"
        };

        for (var employeeNumber = 4; employeeNumber <= 30; employeeNumber++)
        {
            var fullName = additionalEmployeeNames[employeeNumber - 4];
            var employee = await CreateUserAsync(
                userManager,
                $"employee-user-{employeeNumber:000}",
                $"employee{employeeNumber}@example.com",
                fullName);

            await AddRolesAsync(userManager, employee, "Employee", "Construction");
        }

        await SeedEmployeesAsync(dbContext);
        await SeedShiftsAsync(dbContext);
        await SeedCsutomer.SeedAsync(dbContext, userManager);
        await SeedServicesAndProducts.SeedAsync(dbContext);
    }

    private static async Task SeedShiftsAsync(ApplicationDbContext dbContext)
    {
        var seedEmployees = await dbContext.employees
            .OrderBy(employee => employee.Id)
            .ToListAsync();

        var firstShiftDate = new DateTime(2026, 12, 1);

        foreach (var employee in seedEmployees)
        {
            var employeeOffset = (employee.Id - 1) % 7;
            var startHour = employee.DepartmentId switch
            {
                1 => 8 + (employee.Id % 3),
                2 => 7 + (employee.Id % 2),
                _ => 6 + (employee.Id % 3)
            };

            var workDayOffsets = (employee.Id % 3) switch
            {
                0 => new[] { 0, 1, 3, 5, 6 },
                1 => new[] { 0, 2, 3, 4, 6 },
                _ => new[] { 1, 2, 4, 5, 6 }
            };

            for (var shiftIndex = 0; shiftIndex < workDayOffsets.Length; shiftIndex++)
            {
                var shiftDate = firstShiftDate
                    .AddDays(employeeOffset)
                    .AddDays(workDayOffsets[shiftIndex]);

                var shiftLength = 7 + (employee.Id + shiftIndex) % 3;
                var plannedStart = shiftDate.AddHours(startHour);
                var plannedEnd = plannedStart.AddHours(shiftLength);

                var existingShift = await dbContext.shifts.AnyAsync(shift =>
                    shift.EmployeeId == employee.Id &&
                    shift.PlannedStart == plannedStart);

                if (existingShift)
                {
                    continue;
                }

                dbContext.shifts.Add(new Shift
                {
                    EmployeeId = employee.Id,
                    PlannedStart = plannedStart,
                    PlannedEnd = plannedEnd
                });
            }
        }

        var testEmployee = seedEmployees.FirstOrDefault();
        if (testEmployee is not null)
        {
            var plannedStart = DateTime.Today.AddHours(8);
            var plannedEnd = DateTime.Today.AddHours(16);
            var hasTodaysShift = await dbContext.shifts.AnyAsync(shift =>
                shift.EmployeeId == testEmployee.Id &&
                shift.PlannedStart.Date == DateTime.Today);

            if (!hasTodaysShift)
            {
                dbContext.shifts.Add(new Shift
                {
                    EmployeeId = testEmployee.Id,
                    PlannedStart = plannedStart,
                    PlannedEnd = plannedEnd
                });
            }
        }

        await dbContext.SaveChangesAsync();
    }

    private static async Task SeedEmployeesAsync(ApplicationDbContext dbContext)
    {
        var employees = new (int Id, string UserId, int DepartmentId, decimal Wage, string Description, DateTime RecruitmentDay)[]
        {
            (1, "employee-user-001", 1, 185m, "Sales employee", new DateTime(2026, 1, 15)),
            (2, "employee-user-002", 2, 210m, "HR employee", new DateTime(2026, 2, 1)),
            (3, "employee-user-003", 3, 220m, "Construction employee", new DateTime(2026, 2, 15))
        };

        foreach (var employee in employees)
        {
            await EnsureEmployeeAsync(dbContext, employee.UserId, employee.DepartmentId,
                employee.Wage, employee.Description, employee.RecruitmentDay);
        }

        for (var employeeNumber = 4; employeeNumber <= 30; employeeNumber++)
        {
            await EnsureEmployeeAsync(
                dbContext,
                $"employee-user-{employeeNumber:000}",
                3,
                200m,
                "Construction employee",
                new DateTime(2026, 3, employeeNumber));
        }

        await dbContext.SaveChangesAsync();
    }

    private static async Task EnsureEmployeeAsync(
        ApplicationDbContext dbContext,
        string userId,
        int departmentId,
        decimal hourlyWage,
        string description,
        DateTime recruitmentDay)
    {
        if (await dbContext.employees.AnyAsync(employee => employee.AspNetUser_Id == userId))
        {
            return;
        }

        dbContext.employees.Add(new Employee
        {
            AspNetUser_Id = userId,
            DepartmentId = departmentId,
            HourlyWage = hourlyWage,
            Description = description,
            RecrutmentDay = recruitmentDay
        });
    }

    private static async Task CreateRoleAsync(RoleManager<ApplicationRole> roleManager, string roleName)
    {
        var existingRole = await roleManager.FindByNameAsync(roleName);
        if (existingRole is not null)
        {
            return;
        }

        var result = await roleManager.CreateAsync(new ApplicationRole { Name = roleName });
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not create role '{roleName}': {errors}");
        }
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string id,
        string email,
        string fullName)
    {
        var existingUser = await userManager.FindByIdAsync(id);
        if (existingUser is not null)
        {
            if (existingUser.FullName != fullName)
            {
                existingUser.FullName = fullName;
                var updateResult = await userManager.UpdateAsync(existingUser);
                if (!updateResult.Succeeded)
                {
                    var errors = string.Join(", ", updateResult.Errors.Select(error => error.Description));
                    throw new InvalidOperationException($"Could not update full name for '{email}': {errors}");
                }
            }

            await EnsureSeedPasswordAsync(userManager, existingUser);
            return existingUser;
        }

        var user = new ApplicationUser
        {
            Id = id,
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName
        };

        var result = await userManager.CreateAsync(user, SeedPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not create user '{email}': {errors}");
        }

        return user;
    }

    private static async Task EnsureSeedPasswordAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationUser user)
    {
        if (await userManager.CheckPasswordAsync(user, SeedPassword))
        {
            return;
        }

        var removeResult = await userManager.RemovePasswordAsync(user);
        if (!removeResult.Succeeded)
        {
            var errors = string.Join(", ", removeResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not reset password for '{user.Email}': {errors}");
        }

        var addResult = await userManager.AddPasswordAsync(user, SeedPassword);
        if (!addResult.Succeeded)
        {
            var errors = string.Join(", ", addResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not seed password for '{user.Email}': {errors}");
        }
    }

    private static async Task AddRolesAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationUser user,
        params string[] roles)
    {
        var existingRoles = await userManager.GetRolesAsync(user);
        var missingRoles = roles.Except(existingRoles, StringComparer.OrdinalIgnoreCase).ToArray();
        if (missingRoles.Length == 0)
        {
            return;
        }

        var result = await userManager.AddToRolesAsync(user, missingRoles);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not assign roles to '{user.Email}': {errors}");
        }
    }
}
