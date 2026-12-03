using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class CompleteMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 2, "Mini excavator, 3 tons.", "A compact 3-ton excavator that fits through narrow gates and works well in gardens and tight building sites. Suitable for digging foundations, trenches and drainage. Operator not included.", 900m, "Mini excavator" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 10, "Scaffolding set, per section.", "Modular scaffolding rented per section, so you only pay for the length and height you need. Quick to assemble for facade, roof and painting work.", 150m, "Scaffolding" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 4, "Electric mixer, 160 liters.", "Electric 160-liter mixer for mortar and concrete. Quiet and fume-free, so it can be used indoors or in enclosed areas with a power outlet nearby.", 120m, "Concrete mixer" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 2, "Compact loader for tight spaces.", "A compact loader that turns on the spot, ideal for moving soil, gravel and debris in tight spaces. Attachments such as pallet forks and buckets can be arranged.", 850m, "Skid steer loader" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 1, "Telescopic handler, 9 m reach.", "A telescopic handler with a 9 m reach for lifting materials to roofs and upper floors. Combines the work of a forklift and a small crane on uneven ground.", 950m, "Telehandler" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 3, "Electric lift, 8 m working height.", "Electric scissor lift with an 8 m working height. Quiet and emission-free, suited for indoor ceilings, ventilation work and installations at height.", 400m, "Scissor lift" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 5, "Compacting gravel and sand.", "Compacts gravel, sand and crushed stone before paving or foundation work. A properly compacted base prevents settling and cracks later on.", 180m, "Plate compactor" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 4, "Electric breaker, 20 kg.", "A 20 kg electric breaker for concrete, asphalt and masonry. Good for removing floors, walls and foundations. Hearing protection is recommended.", 160m, "Jackhammer" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 3, "Petrol generator for sites.", "A 5 kW petrol generator that supplies power for tools and lighting where there is no mains electricity. Use outdoors only, with good ventilation.", 140m, "Generator 5 kW" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 3, "Portable compressor with hose.", "Portable compressor with hose for nail guns, impact wrenches and spray equipment. Easy to move around the site.", 130m, "Air compressor" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 6, "Wet tile saw.", "Wet tile saw for clean, precise cuts in ceramic, porcelain and natural stone. The water keeps dust down and extends the life of the blade.", 90m, "Tile cutter" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 2, "Belt sander for wooden floors.", "Belt sander for renewing wooden floors. Removes old finish and levels the surface before oiling or lacquering. Sanding paper is sold separately.", 110m, "Floor sander" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 1, "Concrete wall saw.", "Rail-guided concrete wall saw for door and window openings in walls. Gives straight, clean edges with little vibration. Requires water and experience to operate.", 300m, "Wall saw" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 3, "Tipping trailer, 2 tons.", "Tipping trailer with a 2-ton capacity for moving soil, gravel and demolition waste. Tips for fast unloading.", 200m, "Dump trailer" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 5, "Hot water pressure washer.", "Hot water pressure washer for facades, equipment and terraces. Hot water cleans grease and dirt more efficiently than cold.", 100m, "Pressure washer" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 40, "Temporary fence panel, 3.5 m.", "Temporary fence panels, 3.5 m each, for securing building sites and keeping the public out. Rented per panel, with stands included.", 30m, "Site fence panels" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 4, "Electric heater, 9 kW.", "A 9 kW electric heater for keeping sites warm and helping paint, plaster and glue dry in cold weather. Needs a suitable three-phase outlet.", 120m, "Construction heater" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 6, "Drying after water damage.", "Dehumidifier for drying out rooms after water damage or new plaster and concrete work. Runs continuously and has a drain hose connection.", 80m, "Dehumidifier" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 5, "Rotating laser with tripod.", "Rotating laser level with tripod and receiver for accurate heights over large areas. Useful for floors, foundations and ceilings.", 60m, "Laser level" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Compaction in narrow trenches.", "Compacts soil and gravel in narrow trenches where a plate compactor will not fit. Common for pipe and cable work.", 350m, "Trench roller" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 2, "Diamond core drill rig.", "Diamond core drill rig for clean, round holes in concrete and brick, for example for pipes, ducts and cables. Used with water cooling.", 170m, "Core drill" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 1, "Truck crane, 10 tons.", "A truck-mounted crane with a 10-ton capacity for heavy lifts such as beams, prefabricated parts and machinery. Supplied with a certified operator.", 1100m, "Mobile crane" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 8, "Mobile work platform.", "Mobile work platform on wheels for reaching ceilings and walls safely without ladders. Lockable wheels and guard rails.", 70m, "Work platform" });

            migrationBuilder.InsertData(
                table: "for_Rents",
                columns: new[] { "Id", "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 26, 6, "Manual pallet truck, 2.5 tons.", "Manual pallet truck rated for 2.5 tons, for moving heavy materials on level ground around a site or warehouse.", 40m, "Pallet truck" },
                    { 27, 10, "Open container for waste.", "Open 10 m³ container for construction and demolition waste. Placement and pickup can be arranged, and the rate is charged per hour of rental.", 60m, "Dumpster 10 m³" }
                });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Repair and replacement of roofs.", "We inspect, repair and replace roofs of all types. The price depends on roof size and material, and we always provide a quote before starting.", 650m, "Roof renovation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Complete bathroom remodels.", "Complete bathroom remodels from demolition to finished surfaces, including waterproofing, tiling and fittings. We coordinate the different trades for you.", 700m, "Bathroom renovation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Interior and exterior painting.", "Interior and exterior painting for homes and businesses. Includes preparation, such as scraping, filling and priming, so the finish lasts.", 450m, "Painting" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Cabinets, countertops and fittings.", "We install cabinets, countertops, appliances and fittings, and handle the adjustments to plumbing, electricity and walls that a new kitchen needs.", 720m, "Kitchen renovation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Laminate, parquet and vinyl floors.", "Laying of laminate, parquet and vinyl floors, including leveling of the subfloor and finishing with baseboards and thresholds.", 520m, "Flooring" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Wall and floor tiles.", "Precise tiling of walls and floors in bathrooms, kitchens and entrances. Works with ceramic, porcelain and natural stone.", 600m, "Tiling" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Pipes, taps and drainage.", "Installation and repair of pipes, taps, toilets and drainage. We can also help with leaks and replacing old pipework.", 680m, "Plumbing" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Wiring, outlets and lighting.", "Wiring, outlets, fuse boxes and lighting installations carried out by authorized electricians, in new builds and renovations.", 690m, "Electrical work" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "New windows and frames.", "Replacement and installation of windows and frames, with attention to airtightness, insulation and a neat finish inside and out.", 580m, "Window installation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Interior and exterior doors.", "Installation of interior and exterior doors, including frames, hinges, locks and adjustments so the door opens and closes smoothly.", 560m, "Door installation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Plaster, paint and cladding.", "Renovation of facades with plaster, paint or cladding. We repair damage and moisture problems before finishing the surface.", 640m, "Facade renovation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Walls, attics and floors.", "Insulation of walls, attics and floors to lower heating costs and improve comfort. We help choose a material that suits the building.", 500m, "Insulation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Plasterboard and finishing.", "Mounting of plasterboard walls and ceilings, with filling and sanding so the surface is ready for painting or wallpaper.", 480m, "Drywall" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Custom woodwork and framing.", "Custom woodwork such as built-in cabinets, stairs and framing, as well as general carpentry on renovation and building projects.", 590m, "Carpentry" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Wooden and composite decks.", "We design and build decks in wood or composite, including railings and stairs. We advise on materials that suit your climate and maintenance wishes.", 610m, "Deck building" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Fences and gates.", "Installation of fences and gates in wood, metal or composite. Includes setting posts so the fence stays straight over time.", 470m, "Fence installation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Controlled demolition and removal.", "Controlled demolition of walls, floors and fittings, with sorting and removal of the waste. We protect the parts of the building that remain.", 540m, "Demolition" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Foundations and drainage.", "New foundations, repairs and drainage around the base of a building. Proper drainage protects against moisture and damage.", 750m, "Foundation work" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Slabs, steps and walls.", "Casting of slabs, steps and walls, including formwork and reinforcement. Suitable for garages, patios and foundations.", 620m, "Concrete work" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Brick and stone work.", "Brick and stone work for walls, fireplaces and garden features, including repointing and repair of old masonry.", 630m, "Masonry" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Gutters and downpipes.", "Installation and replacement of gutters and downpipes so rainwater is led away from the walls and foundation.", 460m, "Gutter installation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Turn an attic into living space.", "We convert unused attics into bedrooms, offices or other living space, including insulation, windows, stairs and finished surfaces.", 710m, "Attic conversion" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Moisture protection and finishing.", "Finishing of basements into usable rooms. We start with moisture protection and insulation before walls, floors and lighting.", 690m, "Basement finishing" });

            migrationBuilder.InsertData(
                table: "services",
                columns: new[] { "Id", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 26, "Ventilation systems and ducts.", "Installation and adjustment of ventilation systems and ducts for a healthier indoor climate in homes and workplaces.", 570m, "Ventilation" },
                    { 27, "Cleaning and waste removal after work.", "Cleaning and waste removal after construction work, so the site is left tidy. Also available as a separate service.", 380m, "Site cleanup" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 4, "Electric mixer, 160 liters.", "Electric 160-liter mixer for mortar and concrete. Quiet and fume-free, so it can be used indoors or in enclosed areas with a power outlet nearby.", 120m, "Concrete mixer" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 2, "Compact loader for tight spaces.", "A compact loader that turns on the spot, ideal for moving soil, gravel and debris in tight spaces. Attachments such as pallet forks and buckets can be arranged.", 850m, "Skid steer loader" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 1, "Telescopic handler, 9 m reach.", "A telescopic handler with a 9 m reach for lifting materials to roofs and upper floors. Combines the work of a forklift and a small crane on uneven ground.", 950m, "Telehandler" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 3, "Electric lift, 8 m working height.", "Electric scissor lift with an 8 m working height. Quiet and emission-free, suited for indoor ceilings, ventilation work and installations at height.", 400m, "Scissor lift" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 5, "Compacting gravel and sand.", "Compacts gravel, sand and crushed stone before paving or foundation work. A properly compacted base prevents settling and cracks later on.", 180m, "Plate compactor" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 4, "Electric breaker, 20 kg.", "A 20 kg electric breaker for concrete, asphalt and masonry. Good for removing floors, walls and foundations. Hearing protection is recommended.", 160m, "Jackhammer" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 3, "Petrol generator for sites.", "A 5 kW petrol generator that supplies power for tools and lighting where there is no mains electricity. Use outdoors only, with good ventilation.", 140m, "Generator 5 kW" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 3, "Portable compressor with hose.", "Portable compressor with hose for nail guns, impact wrenches and spray equipment. Easy to move around the site.", 130m, "Air compressor" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 6, "Wet tile saw.", "Wet tile saw for clean, precise cuts in ceramic, porcelain and natural stone. The water keeps dust down and extends the life of the blade.", 90m, "Tile cutter" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 2, "Belt sander for wooden floors.", "Belt sander for renewing wooden floors. Removes old finish and levels the surface before oiling or lacquering. Sanding paper is sold separately.", 110m, "Floor sander" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 1, "Concrete wall saw.", "Rail-guided concrete wall saw for door and window openings in walls. Gives straight, clean edges with little vibration. Requires water and experience to operate.", 300m, "Wall saw" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 3, "Tipping trailer, 2 tons.", "Tipping trailer with a 2-ton capacity for moving soil, gravel and demolition waste. Tips for fast unloading.", 200m, "Dump trailer" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 5, "Hot water pressure washer.", "Hot water pressure washer for facades, equipment and terraces. Hot water cleans grease and dirt more efficiently than cold.", 100m, "Pressure washer" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 40, "Temporary fence panel, 3.5 m.", "Temporary fence panels, 3.5 m each, for securing building sites and keeping the public out. Rented per panel, with stands included.", 30m, "Site fence panels" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 4, "Electric heater, 9 kW.", "A 9 kW electric heater for keeping sites warm and helping paint, plaster and glue dry in cold weather. Needs a suitable three-phase outlet.", 120m, "Construction heater" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 6, "Drying after water damage.", "Dehumidifier for drying out rooms after water damage or new plaster and concrete work. Runs continuously and has a drain hose connection.", 80m, "Dehumidifier" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 5, "Rotating laser with tripod.", "Rotating laser level with tripod and receiver for accurate heights over large areas. Useful for floors, foundations and ceilings.", 60m, "Laser level" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 1, "Compaction in narrow trenches.", "Compacts soil and gravel in narrow trenches where a plate compactor will not fit. Common for pipe and cable work.", 350m, "Trench roller" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 2, "Diamond core drill rig.", "Diamond core drill rig for clean, round holes in concrete and brick, for example for pipes, ducts and cables. Used with water cooling.", 170m, "Core drill" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Truck crane, 10 tons.", "A truck-mounted crane with a 10-ton capacity for heavy lifts such as beams, prefabricated parts and machinery. Supplied with a certified operator.", 1100m, "Mobile crane" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 8, "Mobile work platform.", "Mobile work platform on wheels for reaching ceilings and walls safely without ladders. Lockable wheels and guard rails.", 70m, "Work platform" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 6, "Manual pallet truck, 2.5 tons.", "Manual pallet truck rated for 2.5 tons, for moving heavy materials on level ground around a site or warehouse.", 40m, "Pallet truck" });

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { 10, "Open container for waste.", "Open 10 m³ container for construction and demolition waste. Placement and pickup can be arranged, and the rate is charged per hour of rental.", 60m, "Dumpster 10 m³" });

            migrationBuilder.InsertData(
                table: "for_Rents",
                columns: new[] { "Id", "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 1, 2, "Mini excavator, 3 tons.", "A compact 3-ton excavator that fits through narrow gates and works well in gardens and tight building sites. Suitable for digging foundations, trenches and drainage. Operator not included.", 900m, "Mini excavator" },
                    { 2, 10, "Scaffolding set, per section.", "Modular scaffolding rented per section, so you only pay for the length and height you need. Quick to assemble for facade, roof and painting work.", 150m, "Scaffolding" }
                });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Interior and exterior painting.", "Interior and exterior painting for homes and businesses. Includes preparation, such as scraping, filling and priming, so the finish lasts.", 450m, "Painting" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Cabinets, countertops and fittings.", "We install cabinets, countertops, appliances and fittings, and handle the adjustments to plumbing, electricity and walls that a new kitchen needs.", 720m, "Kitchen renovation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Laminate, parquet and vinyl floors.", "Laying of laminate, parquet and vinyl floors, including leveling of the subfloor and finishing with baseboards and thresholds.", 520m, "Flooring" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Wall and floor tiles.", "Precise tiling of walls and floors in bathrooms, kitchens and entrances. Works with ceramic, porcelain and natural stone.", 600m, "Tiling" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Pipes, taps and drainage.", "Installation and repair of pipes, taps, toilets and drainage. We can also help with leaks and replacing old pipework.", 680m, "Plumbing" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Wiring, outlets and lighting.", "Wiring, outlets, fuse boxes and lighting installations carried out by authorized electricians, in new builds and renovations.", 690m, "Electrical work" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "New windows and frames.", "Replacement and installation of windows and frames, with attention to airtightness, insulation and a neat finish inside and out.", 580m, "Window installation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Interior and exterior doors.", "Installation of interior and exterior doors, including frames, hinges, locks and adjustments so the door opens and closes smoothly.", 560m, "Door installation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Plaster, paint and cladding.", "Renovation of facades with plaster, paint or cladding. We repair damage and moisture problems before finishing the surface.", 640m, "Facade renovation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Walls, attics and floors.", "Insulation of walls, attics and floors to lower heating costs and improve comfort. We help choose a material that suits the building.", 500m, "Insulation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Plasterboard and finishing.", "Mounting of plasterboard walls and ceilings, with filling and sanding so the surface is ready for painting or wallpaper.", 480m, "Drywall" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Custom woodwork and framing.", "Custom woodwork such as built-in cabinets, stairs and framing, as well as general carpentry on renovation and building projects.", 590m, "Carpentry" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Wooden and composite decks.", "We design and build decks in wood or composite, including railings and stairs. We advise on materials that suit your climate and maintenance wishes.", 610m, "Deck building" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Fences and gates.", "Installation of fences and gates in wood, metal or composite. Includes setting posts so the fence stays straight over time.", 470m, "Fence installation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Controlled demolition and removal.", "Controlled demolition of walls, floors and fittings, with sorting and removal of the waste. We protect the parts of the building that remain.", 540m, "Demolition" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Foundations and drainage.", "New foundations, repairs and drainage around the base of a building. Proper drainage protects against moisture and damage.", 750m, "Foundation work" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Slabs, steps and walls.", "Casting of slabs, steps and walls, including formwork and reinforcement. Suitable for garages, patios and foundations.", 620m, "Concrete work" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Brick and stone work.", "Brick and stone work for walls, fireplaces and garden features, including repointing and repair of old masonry.", 630m, "Masonry" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Gutters and downpipes.", "Installation and replacement of gutters and downpipes so rainwater is led away from the walls and foundation.", 460m, "Gutter installation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Turn an attic into living space.", "We convert unused attics into bedrooms, offices or other living space, including insulation, windows, stairs and finished surfaces.", 710m, "Attic conversion" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Moisture protection and finishing.", "Finishing of basements into usable rooms. We start with moisture protection and insulation before walls, floors and lighting.", 690m, "Basement finishing" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Ventilation systems and ducts.", "Installation and adjustment of ventilation systems and ducts for a healthier indoor climate in homes and workplaces.", 570m, "Ventilation" });

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[] { "Cleaning and waste removal after work.", "Cleaning and waste removal after construction work, so the site is left tidy. Also available as a separate service.", 380m, "Site cleanup" });

            migrationBuilder.InsertData(
                table: "services",
                columns: new[] { "Id", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 1, "Repair and replacement of roofs.", "We inspect, repair and replace roofs of all types. The price depends on roof size and material, and we always provide a quote before starting.", 650m, "Roof renovation" },
                    { 2, "Complete bathroom remodels.", "Complete bathroom remodels from demolition to finished surfaces, including waterproofing, tiling and fittings. We coordinate the different trades for you.", 700m, "Bathroom renovation" }
                });
        }
    }
}
