using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure;

public static class ServiceSeed
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Service>().HasData(
            new Service
            {
                Id = 3,
                Name = "Roof renovation",
                HourlyRate = 650,
                Description = "Repair and replacement of roofs.",
                DetailedDescription = "We inspect, repair and replace roofs of all types. The price depends on roof size and material, and we always provide a quote before starting."
            },
            new Service
            {
                Id = 4,
                Name = "Bathroom renovation",
                HourlyRate = 700,
                Description = "Complete bathroom remodels.",
                DetailedDescription = "Complete bathroom remodels from demolition to finished surfaces, including waterproofing, tiling and fittings. We coordinate the different trades for you."
            },
            new Service
            {
                Id = 5,
                Name = "Painting",
                HourlyRate = 450,
                Description = "Interior and exterior painting.",
                DetailedDescription = "Interior and exterior painting for homes and businesses. Includes preparation, such as scraping, filling and priming, so the finish lasts."
            },
            new Service
            {
                Id = 6,
                Name = "Kitchen renovation",
                HourlyRate = 720,
                Description = "Cabinets, countertops and fittings.",
                DetailedDescription = "We install cabinets, countertops, appliances and fittings, and handle the adjustments to plumbing, electricity and walls that a new kitchen needs."
            },
            new Service
            {
                Id = 7,
                Name = "Flooring",
                HourlyRate = 520,
                Description = "Laminate, parquet and vinyl floors.",
                DetailedDescription = "Laying of laminate, parquet and vinyl floors, including leveling of the subfloor and finishing with baseboards and thresholds."
            },
            new Service
            {
                Id = 8,
                Name = "Tiling",
                HourlyRate = 600,
                Description = "Wall and floor tiles.",
                DetailedDescription = "Precise tiling of walls and floors in bathrooms, kitchens and entrances. Works with ceramic, porcelain and natural stone."
            },
            new Service
            {
                Id = 9,
                Name = "Plumbing",
                HourlyRate = 680,
                Description = "Pipes, taps and drainage.",
                DetailedDescription = "Installation and repair of pipes, taps, toilets and drainage. We can also help with leaks and replacing old pipework."
            },
            new Service
            {
                Id = 10,
                Name = "Electrical work",
                HourlyRate = 690,
                Description = "Wiring, outlets and lighting.",
                DetailedDescription = "Wiring, outlets, fuse boxes and lighting installations carried out by authorized electricians, in new builds and renovations."
            },
            new Service
            {
                Id = 11,
                Name = "Window installation",
                HourlyRate = 580,
                Description = "New windows and frames.",
                DetailedDescription = "Replacement and installation of windows and frames, with attention to airtightness, insulation and a neat finish inside and out."
            },
            new Service
            {
                Id = 12,
                Name = "Door installation",
                HourlyRate = 560,
                Description = "Interior and exterior doors.",
                DetailedDescription = "Installation of interior and exterior doors, including frames, hinges, locks and adjustments so the door opens and closes smoothly."
            },
            new Service
            {
                Id = 13,
                Name = "Facade renovation",
                HourlyRate = 640,
                Description = "Plaster, paint and cladding.",
                DetailedDescription = "Renovation of facades with plaster, paint or cladding. We repair damage and moisture problems before finishing the surface."
            },
            new Service
            {
                Id = 14,
                Name = "Insulation",
                HourlyRate = 500,
                Description = "Walls, attics and floors.",
                DetailedDescription = "Insulation of walls, attics and floors to lower heating costs and improve comfort. We help choose a material that suits the building."
            },
            new Service
            {
                Id = 15,
                Name = "Drywall",
                HourlyRate = 480,
                Description = "Plasterboard and finishing.",
                DetailedDescription = "Mounting of plasterboard walls and ceilings, with filling and sanding so the surface is ready for painting or wallpaper."
            },
            new Service
            {
                Id = 16,
                Name = "Carpentry",
                HourlyRate = 590,
                Description = "Custom woodwork and framing.",
                DetailedDescription = "Custom woodwork such as built-in cabinets, stairs and framing, as well as general carpentry on renovation and building projects."
            },
            new Service
            {
                Id = 17,
                Name = "Deck building",
                HourlyRate = 610,
                Description = "Wooden and composite decks.",
                DetailedDescription = "We design and build decks in wood or composite, including railings and stairs. We advise on materials that suit your climate and maintenance wishes."
            },
            new Service
            {
                Id = 18,
                Name = "Fence installation",
                HourlyRate = 470,
                Description = "Fences and gates.",
                DetailedDescription = "Installation of fences and gates in wood, metal or composite. Includes setting posts so the fence stays straight over time."
            },
            new Service
            {
                Id = 19,
                Name = "Demolition",
                HourlyRate = 540,
                Description = "Controlled demolition and removal.",
                DetailedDescription = "Controlled demolition of walls, floors and fittings, with sorting and removal of the waste. We protect the parts of the building that remain."
            },
            new Service
            {
                Id = 20,
                Name = "Foundation work",
                HourlyRate = 750,
                Description = "Foundations and drainage.",
                DetailedDescription = "New foundations, repairs and drainage around the base of a building. Proper drainage protects against moisture and damage."
            },
            new Service
            {
                Id = 21,
                Name = "Concrete work",
                HourlyRate = 620,
                Description = "Slabs, steps and walls.",
                DetailedDescription = "Casting of slabs, steps and walls, including formwork and reinforcement. Suitable for garages, patios and foundations."
            },
            new Service
            {
                Id = 22,
                Name = "Masonry",
                HourlyRate = 630,
                Description = "Brick and stone work.",
                DetailedDescription = "Brick and stone work for walls, fireplaces and garden features, including repointing and repair of old masonry."
            },
            new Service
            {
                Id = 23,
                Name = "Gutter installation",
                HourlyRate = 460,
                Description = "Gutters and downpipes.",
                DetailedDescription = "Installation and replacement of gutters and downpipes so rainwater is led away from the walls and foundation."
            },
            new Service
            {
                Id = 24,
                Name = "Attic conversion",
                HourlyRate = 710,
                Description = "Turn an attic into living space.",
                DetailedDescription = "We convert unused attics into bedrooms, offices or other living space, including insulation, windows, stairs and finished surfaces."
            },
            new Service
            {
                Id = 25,
                Name = "Basement finishing",
                HourlyRate = 690,
                Description = "Moisture protection and finishing.",
                DetailedDescription = "Finishing of basements into usable rooms. We start with moisture protection and insulation before walls, floors and lighting."
            },
            new Service
            {
                Id = 26,
                Name = "Ventilation",
                HourlyRate = 570,
                Description = "Ventilation systems and ducts.",
                DetailedDescription = "Installation and adjustment of ventilation systems and ducts for a healthier indoor climate in homes and workplaces."
            },
            new Service
            {
                Id = 27,
                Name = "Site cleanup",
                HourlyRate = 380,
                Description = "Cleaning and waste removal after work.",
                DetailedDescription = "Cleaning and waste removal after construction work, so the site is left tidy. Also available as a separate service."
            }
        );
    }
}
