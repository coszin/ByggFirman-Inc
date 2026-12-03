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
                Description = "Planning and renovation work in homes and apartments"
            },
            new Service
            {
                Name = "Building maintenance",
                HourlyRate = 575m,
                Description = "General building repair and maintenance"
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
                Description = "Portable concrete mixer for construction projects"
            },
            new For_Rent
            {
                Name = "Scaffolding",
                HourlyRate = 95m,
                Amount = 10,
                Description = "Modular scaffolding equipment for building work"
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
