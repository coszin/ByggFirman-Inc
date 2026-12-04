using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeders;

public static class SeedCsutomer
{
    public static async Task SeedAsync(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager)
    {
        var companies = new[]
        {
            "Nordic Construction AB",
            "Lakeview Properties",
            "Stockholm Renovations"
        };

        foreach (var companyName in companies)
        {
            if (!await dbContext.Companies.AnyAsync(company => company.Name == companyName))
            {
                dbContext.Companies.Add(new Company
                {
                    Name = companyName
                });
            }
        }

        await dbContext.SaveChangesAsync();

        for (var customerNumber = 1; customerNumber <= 25; customerNumber++)
        {
            var companyName = companies[(customerNumber - 1) % companies.Length];
            var company = await dbContext.Companies
                .SingleAsync(existingCompany => existingCompany.Name == companyName);

            var id = $"customer-user-{customerNumber:000}";
            var email = $"customer{customerNumber}@example.com";
            var user = await userManager.FindByIdAsync(id);

            var fullName = customerNumber switch
            {
                1 => "Sven Lindström",
                2 => "Maria Karlsson",
                3 => "Johan Bergström",
                4 => "Anna Andersson",
                5 => "Erik Eriksson",
                6 => "Elin Larsson",
                7 => "Karl Johansson",
                8 => "Liv Petersson",
                9 => "Oskar Nilsson",
                10 => "Sara Bengtsson",
                11 => "Mats Jonsson",
                12 => "Camilla Lundberg",
                13 => "Daniel Svensson",
                14 => "Emilia Berg",
                15 => "Henrik Lind",
                16 => "Julia Holm",
                17 => "Marcus Ek",
                18 => "Malin Åström",
                19 => "Peter Lindberg",
                20 => "Rebecka Bergström",
                21 => "Stefan Karlsson",
                22 => "Therese Magnusson",
                23 => "Viktor Gustafsson",
                24 => "Amanda Forsberg",
                25 => "Andreas Sandberg",
                _ => $"Customer {customerNumber}"
            };

            if (user is null)
            {
                user = new ApplicationUser
                {
                    Id = id,
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName
                };

                var createResult = await userManager.CreateAsync(user, "Employee-2026!");
                if (!createResult.Succeeded)
                {
                    var errors = string.Join(", ", createResult.Errors.Select(error => error.Description));
                    throw new InvalidOperationException($"Could not create customer '{email}': {errors}");
                }
            }
            else if (user.FullName != fullName)
            {
                user.FullName = fullName;
                var updateResult = await userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    var errors = string.Join(", ", updateResult.Errors.Select(error => error.Description));
                    throw new InvalidOperationException($"Could not update full name for '{email}': {errors}");
                }
            }

            var existingRoles = await userManager.GetRolesAsync(user);
            if (!existingRoles.Contains("Customer", StringComparer.OrdinalIgnoreCase))
            {
                var roleResult = await userManager.AddToRoleAsync(user, "Customer");
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(", ", roleResult.Errors.Select(error => error.Description));
                    throw new InvalidOperationException($"Could not assign Customer role to '{email}': {errors}");
                }
            }

            var hasCustomer = await dbContext.customers.AnyAsync(customer => customer.AspNetUser_Id == id);
            if (!hasCustomer)
            {
                dbContext.customers.Add(new Customer
                {
                    AspNetUser_Id = id,
                    CompanyID = company.Id,
                    Adress = $"Customer Street {customerNumber}, Sweden"
                });
            }
        }

        await dbContext.SaveChangesAsync();
    }
}
