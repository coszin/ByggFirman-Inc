using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure;

public static class For_RentSeed
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<For_Rent>().HasData(
            new For_Rent
            {
                Id = 3,
                Name = "Mini excavator",
                HourlyRate = 900,
                Amount = 2,
                Description = "Mini excavator, 3 tons.",
                DetailedDescription = "A compact 3-ton excavator that fits through narrow gates and works well in gardens and tight building sites. Suitable for digging foundations, trenches and drainage. Operator not included."
            },
            new For_Rent
            {
                Id = 4,
                Name = "Scaffolding",
                HourlyRate = 150,
                Amount = 10,
                Description = "Scaffolding set, per section.",
                DetailedDescription = "Modular scaffolding rented per section, so you only pay for the length and height you need. Quick to assemble for facade, roof and painting work."
            },
            new For_Rent
            {
                Id = 5,
                Name = "Concrete mixer",
                HourlyRate = 120,
                Amount = 4,
                Description = "Electric mixer, 160 liters.",
                DetailedDescription = "Electric 160-liter mixer for mortar and concrete. Quiet and fume-free, so it can be used indoors or in enclosed areas with a power outlet nearby."
            },
            new For_Rent
            {
                Id = 6,
                Name = "Skid steer loader",
                HourlyRate = 850,
                Amount = 2,
                Description = "Compact loader for tight spaces.",
                DetailedDescription = "A compact loader that turns on the spot, ideal for moving soil, gravel and debris in tight spaces. Attachments such as pallet forks and buckets can be arranged."
            },
            new For_Rent
            {
                Id = 7,
                Name = "Telehandler",
                HourlyRate = 950,
                Amount = 1,
                Description = "Telescopic handler, 9 m reach.",
                DetailedDescription = "A telescopic handler with a 9 m reach for lifting materials to roofs and upper floors. Combines the work of a forklift and a small crane on uneven ground."
            },
            new For_Rent
            {
                Id = 8,
                Name = "Scissor lift",
                HourlyRate = 400,
                Amount = 3,
                Description = "Electric lift, 8 m working height.",
                DetailedDescription = "Electric scissor lift with an 8 m working height. Quiet and emission-free, suited for indoor ceilings, ventilation work and installations at height."
            },
            new For_Rent
            {
                Id = 9,
                Name = "Plate compactor",
                HourlyRate = 180,
                Amount = 5,
                Description = "Compacting gravel and sand.",
                DetailedDescription = "Compacts gravel, sand and crushed stone before paving or foundation work. A properly compacted base prevents settling and cracks later on."
            },
            new For_Rent
            {
                Id = 10,
                Name = "Jackhammer",
                HourlyRate = 160,
                Amount = 4,
                Description = "Electric breaker, 20 kg.",
                DetailedDescription = "A 20 kg electric breaker for concrete, asphalt and masonry. Good for removing floors, walls and foundations. Hearing protection is recommended."
            },
            new For_Rent
            {
                Id = 11,
                Name = "Generator 5 kW",
                HourlyRate = 140,
                Amount = 3,
                Description = "Petrol generator for sites.",
                DetailedDescription = "A 5 kW petrol generator that supplies power for tools and lighting where there is no mains electricity. Use outdoors only, with good ventilation."
            },
            new For_Rent
            {
                Id = 12,
                Name = "Air compressor",
                HourlyRate = 130,
                Amount = 3,
                Description = "Portable compressor with hose.",
                DetailedDescription = "Portable compressor with hose for nail guns, impact wrenches and spray equipment. Easy to move around the site."
            },
            new For_Rent
            {
                Id = 13,
                Name = "Tile cutter",
                HourlyRate = 90,
                Amount = 6,
                Description = "Wet tile saw.",
                DetailedDescription = "Wet tile saw for clean, precise cuts in ceramic, porcelain and natural stone. The water keeps dust down and extends the life of the blade."
            },
            new For_Rent
            {
                Id = 14,
                Name = "Floor sander",
                HourlyRate = 110,
                Amount = 2,
                Description = "Belt sander for wooden floors.",
                DetailedDescription = "Belt sander for renewing wooden floors. Removes old finish and levels the surface before oiling or lacquering. Sanding paper is sold separately."
            },
            new For_Rent
            {
                Id = 15,
                Name = "Wall saw",
                HourlyRate = 300,
                Amount = 1,
                Description = "Concrete wall saw.",
                DetailedDescription = "Rail-guided concrete wall saw for door and window openings in walls. Gives straight, clean edges with little vibration. Requires water and experience to operate."
            },
            new For_Rent
            {
                Id = 16,
                Name = "Dump trailer",
                HourlyRate = 200,
                Amount = 3,
                Description = "Tipping trailer, 2 tons.",
                DetailedDescription = "Tipping trailer with a 2-ton capacity for moving soil, gravel and demolition waste. Tips for fast unloading."
            },
            new For_Rent
            {
                Id = 17,
                Name = "Pressure washer",
                HourlyRate = 100,
                Amount = 5,
                Description = "Hot water pressure washer.",
                DetailedDescription = "Hot water pressure washer for facades, equipment and terraces. Hot water cleans grease and dirt more efficiently than cold."
            },
            new For_Rent
            {
                Id = 18,
                Name = "Site fence panels",
                HourlyRate = 30,
                Amount = 40,
                Description = "Temporary fence panel, 3.5 m.",
                DetailedDescription = "Temporary fence panels, 3.5 m each, for securing building sites and keeping the public out. Rented per panel, with stands included."
            },
            new For_Rent
            {
                Id = 19,
                Name = "Construction heater",
                HourlyRate = 120,
                Amount = 4,
                Description = "Electric heater, 9 kW.",
                DetailedDescription = "A 9 kW electric heater for keeping sites warm and helping paint, plaster and glue dry in cold weather. Needs a suitable three-phase outlet."
            },
            new For_Rent
            {
                Id = 20,
                Name = "Dehumidifier",
                HourlyRate = 80,
                Amount = 6,
                Description = "Drying after water damage.",
                DetailedDescription = "Dehumidifier for drying out rooms after water damage or new plaster and concrete work. Runs continuously and has a drain hose connection."
            },
            new For_Rent
            {
                Id = 21,
                Name = "Laser level",
                HourlyRate = 60,
                Amount = 5,
                Description = "Rotating laser with tripod.",
                DetailedDescription = "Rotating laser level with tripod and receiver for accurate heights over large areas. Useful for floors, foundations and ceilings."
            },
            new For_Rent
            {
                Id = 22,
                Name = "Trench roller",
                HourlyRate = 350,
                Amount = 1,
                Description = "Compaction in narrow trenches.",
                DetailedDescription = "Compacts soil and gravel in narrow trenches where a plate compactor will not fit. Common for pipe and cable work."
            },
            new For_Rent
            {
                Id = 23,
                Name = "Core drill",
                HourlyRate = 170,
                Amount = 2,
                Description = "Diamond core drill rig.",
                DetailedDescription = "Diamond core drill rig for clean, round holes in concrete and brick, for example for pipes, ducts and cables. Used with water cooling."
            },
            new For_Rent
            {
                Id = 24,
                Name = "Mobile crane",
                HourlyRate = 1100,
                Amount = 1,
                Description = "Truck crane, 10 tons.",
                DetailedDescription = "A truck-mounted crane with a 10-ton capacity for heavy lifts such as beams, prefabricated parts and machinery. Supplied with a certified operator."
            },
            new For_Rent
            {
                Id = 25,
                Name = "Work platform",
                HourlyRate = 70,
                Amount = 8,
                Description = "Mobile work platform.",
                DetailedDescription = "Mobile work platform on wheels for reaching ceilings and walls safely without ladders. Lockable wheels and guard rails."
            },
            new For_Rent
            {
                Id = 26,
                Name = "Pallet truck",
                HourlyRate = 40,
                Amount = 6,
                Description = "Manual pallet truck, 2.5 tons.",
                DetailedDescription = "Manual pallet truck rated for 2.5 tons, for moving heavy materials on level ground around a site or warehouse."
            },
            new For_Rent
            {
                Id = 27,
                Name = "Dumpster 10 m³",
                HourlyRate = 60,
                Amount = 10,
                Description = "Open container for waste.",
                DetailedDescription = "Open 10 m³ container for construction and demolition waste. Placement and pickup can be arranged, and the rate is charged per hour of rental."
            }
        );
    }
}
