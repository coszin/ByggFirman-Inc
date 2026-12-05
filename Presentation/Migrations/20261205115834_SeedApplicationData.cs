using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedApplicationData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM departments WHERE Id = 1)
    INSERT INTO departments (Id, Name, WorkTask) VALUES (1, N'Sales', N'Sales');
IF NOT EXISTS (SELECT 1 FROM departments WHERE Id = 2)
    INSERT INTO departments (Id, Name, WorkTask) VALUES (2, N'HR', N'Human Resources');
IF NOT EXISTS (SELECT 1 FROM departments WHERE Id = 3)
    INSERT INTO departments (Id, Name, WorkTask) VALUES (3, N'Construction', N'Construction');

IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Roof renovation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Roof renovation', 650, N'Repair and replacement of roofs.', N'We inspect, repair and replace roofs of all types.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Bathroom renovation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Bathroom renovation', 700, N'Complete bathroom remodels.', N'Complete bathroom remodels from demolition to finished surfaces.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Painting')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Painting', 450, N'Interior and exterior painting.', N'Interior and exterior painting for homes and businesses.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Kitchen renovation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Kitchen renovation', 720, N'Cabinets, countertops and fittings.', N'Installation of cabinets, countertops, appliances and fittings.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Flooring')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Flooring', 520, N'Laminate, parquet and vinyl floors.', N'Laying of laminate, parquet and vinyl floors.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Tiling')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Tiling', 600, N'Wall and floor tiles.', N'Tiling of walls and floors in bathrooms, kitchens and entrances.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Plumbing')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Plumbing', 680, N'Pipes, taps and drainage.', N'Installation and repair of pipes, taps, toilets and drainage.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Electrical work')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Electrical work', 690, N'Wiring, outlets and lighting.', N'Wiring, outlets, fuse boxes and lighting installations.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Window installation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Window installation', 580, N'New windows and frames.', N'Replacement and installation of windows and frames.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Door installation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Door installation', 560, N'Interior and exterior doors.', N'Installation of interior and exterior doors.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Facade renovation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Facade renovation', 640, N'Plaster, paint and cladding.', N'Renovation of facades with plaster, paint or cladding.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Insulation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Insulation', 500, N'Walls, attics and floors.', N'Insulation of walls, attics and floors.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Drywall')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Drywall', 480, N'Plasterboard and finishing.', N'Mounting of plasterboard walls and ceilings.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Carpentry')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Carpentry', 590, N'Custom woodwork and framing.', N'Custom woodwork for renovation and building projects.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Deck building')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Deck building', 610, N'Wooden and composite decks.', N'Design and building of decks in wood or composite.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Fence installation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Fence installation', 470, N'Fences and gates.', N'Installation of fences and gates.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Demolition')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Demolition', 540, N'Controlled demolition and removal.', N'Controlled demolition of walls, floors and fittings.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Foundation work')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Foundation work', 750, N'Foundations and drainage.', N'New foundations, repairs and drainage around buildings.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Concrete work')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Concrete work', 620, N'Slabs, steps and walls.', N'Casting of slabs, steps and walls.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Masonry')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Masonry', 630, N'Brick and stone work.', N'Brick and stone work for walls and garden features.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Gutter installation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Gutter installation', 460, N'Gutters and downpipes.', N'Installation and replacement of gutters and downpipes.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Attic conversion')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Attic conversion', 710, N'Turn an attic into living space.', N'Conversion of unused attics into living space.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Basement finishing')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Basement finishing', 690, N'Moisture protection and finishing.', N'Finishing of basements with moisture protection.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Ventilation')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Ventilation', 570, N'Ventilation systems and ducts.', N'Installation and adjustment of ventilation systems and ducts.');
IF NOT EXISTS (SELECT 1 FROM services WHERE Name = N'Site cleanup')
    INSERT INTO services (Name, HourlyRate, Description, DetailedDescription) VALUES (N'Site cleanup', 380, N'Cleaning and waste removal after work.', N'Cleaning and waste removal after construction work.');

IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Mini excavator')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Mini excavator', 900, 2, N'Mini excavator, 3 tons.', N'Compact 3-ton excavator for foundations, trenches and drainage.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Scaffolding')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Scaffolding', 150, 10, N'Scaffolding set, per section.', N'Modular scaffolding rented per section.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Concrete mixer')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Concrete mixer', 120, 4, N'Electric mixer, 160 liters.', N'Electric mixer for mortar and concrete.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Skid steer loader')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Skid steer loader', 850, 2, N'Compact loader for tight spaces.', N'Compact loader for moving soil, gravel and debris.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Telehandler')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Telehandler', 950, 1, N'Telescopic handler, 9 m reach.', N'Telescopic handler for lifting materials to upper floors.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Scissor lift')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Scissor lift', 400, 3, N'Electric lift, 8 m working height.', N'Electric scissor lift for indoor work at height.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Plate compactor')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Plate compactor', 180, 5, N'Compacting gravel and sand.', N'Compacts gravel, sand and crushed stone.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Jackhammer')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Jackhammer', 160, 4, N'Electric breaker, 20 kg.', N'Electric breaker for concrete, asphalt and masonry.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Generator 5 kW')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Generator 5 kW', 140, 3, N'Petrol generator for sites.', N'5 kW petrol generator for tools and lighting.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Air compressor')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Air compressor', 130, 3, N'Portable compressor with hose.', N'Portable compressor for nail guns and impact wrenches.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Tile cutter')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Tile cutter', 90, 6, N'Wet tile saw.', N'Wet tile saw for ceramic, porcelain and stone.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Floor sander')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Floor sander', 110, 2, N'Belt sander for wooden floors.', N'Belt sander for renewing wooden floors.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Wall saw')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Wall saw', 300, 1, N'Concrete wall saw.', N'Rail-guided saw for door and window openings.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Dump trailer')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Dump trailer', 200, 3, N'Tipping trailer, 2 tons.', N'Trailer for moving soil, gravel and waste.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Pressure washer')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Pressure washer', 100, 5, N'Hot water pressure washer.', N'Pressure washer for facades and equipment.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Site fence panels')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Site fence panels', 30, 40, N'Temporary fence panel, 3.5 m.', N'Temporary fence panels for securing building sites.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Construction heater')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Construction heater', 120, 4, N'Electric heater, 9 kW.', N'Electric heater for keeping sites warm.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Dehumidifier')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Dehumidifier', 80, 6, N'Drying after water damage.', N'Dehumidifier for drying rooms after water damage.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Laser level')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Laser level', 60, 5, N'Rotating laser with tripod.', N'Rotating laser level with tripod and receiver.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Trench roller')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Trench roller', 350, 1, N'Compaction in narrow trenches.', N'Roller for compaction in narrow trenches.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Core drill')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Core drill', 170, 2, N'Diamond core drill rig.', N'Diamond core drill rig for concrete and brick.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Mobile crane')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Mobile crane', 1100, 1, N'Truck crane, 10 tons.', N'Truck-mounted crane for heavy lifts.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Work platform')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Work platform', 70, 8, N'Mobile work platform.', N'Mobile work platform for reaching walls and ceilings.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Pallet truck')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Pallet truck', 40, 6, N'Manual pallet truck, 2.5 tons.', N'Manual pallet truck for moving heavy materials.');
IF NOT EXISTS (SELECT 1 FROM for_Rents WHERE Name = N'Dumpster 10 m³')
    INSERT INTO for_Rents (Name, HourlyRate, Amount, Description, DetailedDescription) VALUES (N'Dumpster 10 m³', 60, 10, N'Open container for waste.', N'Open 10 m³ container for construction waste.');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM services WHERE Name IN (N'Roof renovation', N'Bathroom renovation', N'Painting', N'Kitchen renovation', N'Flooring', N'Tiling', N'Plumbing', N'Electrical work', N'Window installation', N'Door installation', N'Facade renovation', N'Insulation', N'Drywall', N'Carpentry', N'Deck building', N'Fence installation', N'Demolition', N'Foundation work', N'Concrete work', N'Masonry', N'Gutter installation', N'Attic conversion', N'Basement finishing', N'Ventilation', N'Site cleanup');
DELETE FROM for_Rents WHERE Name IN (N'Mini excavator', N'Scaffolding', N'Concrete mixer', N'Skid steer loader', N'Telehandler', N'Scissor lift', N'Plate compactor', N'Jackhammer', N'Generator 5 kW', N'Air compressor', N'Tile cutter', N'Floor sander', N'Wall saw', N'Dump trailer', N'Pressure washer', N'Site fence panels', N'Construction heater', N'Dehumidifier', N'Laser level', N'Trench roller', N'Core drill', N'Mobile crane', N'Work platform', N'Pallet truck', N'Dumpster 10 m³');
DELETE FROM departments WHERE Id IN (1, 2, 3);");
        }
    }
}
