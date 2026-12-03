using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeders;

public static class SeedServicesAndProducts
{
    //
    //
    // PLACEHOLDER UNTILL WE MERG 
    //
    //
    public static async Task SeedAsync(ApplicationDbContext dbContext)
    {
        var services = new[]
        {
            new Service
            {
                Name = "Home renovation",
                HourlyRate = 650m,
                Description = "Planning and renovation work in homes and apartments",
                DetailedDescription = "Comprehensive planning and renovation for homes and apartments, including repairs, updates and coordination of the work needed to improve the property."
            },
            new Service
            {
                Name = "Building maintenance",
                HourlyRate = 575m,
                Description = "General building repair and maintenance",
                DetailedDescription = "Routine and corrective maintenance for buildings, including inspections, minor repairs and upkeep of fixtures, surfaces and other commonly used areas."
            }
        };

        foreach (var service in services)
        {
            if (!await dbContext.services.AnyAsync(existing => existing.Name == service.Name))
            {
                dbContext.services.Add(service);
            }
        }

        var products = new[]
        {
            new For_Rent
            {
                Name = "Concrete mixer",
                HourlyRate = 125m,
                Amount = 4,
                Description = "Portable concrete mixer for construction projects",
                DetailedDescription = "Portable mixer for preparing mortar and concrete on construction or renovation projects. Easy to move around the site and suitable for repeated small batches."
            },
            new For_Rent
            {
                Name = "Scaffolding",
                HourlyRate = 95m,
                Amount = 10,
                Description = "Modular scaffolding equipment for building work",
                DetailedDescription = "Modular scaffolding sections for safe work at height on facades, roofs and interior projects. Assembly components and the required quantity can be adapted to the work area."
            }
        };

        foreach (var product in products)
        {
            if (!await dbContext.for_Rents.AnyAsync(existing => existing.Name == product.Name))
            {
                dbContext.for_Rents.Add(product);
            }
        }

        await dbContext.SaveChangesAsync();
    }
}