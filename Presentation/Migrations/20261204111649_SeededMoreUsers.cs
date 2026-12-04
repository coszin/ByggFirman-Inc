using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeededMoreUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkTask = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "for_Rents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DetailedDescription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_for_Rents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "imgs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImgData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageContentType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imgs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DetailedDescription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserPasskeys",
                columns: table => new
                {
                    CredentialId = table.Column<byte[]>(type: "varbinary(1024)", maxLength: 1024, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserPasskeys", x => x.CredentialId);
                    table.ForeignKey(
                        name: "FK_AspNetUserPasskeys_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AspNetUser_Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CompanyID = table.Column<int>(type: "int", nullable: false),
                    Adress = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_customers_AspNetUsers_AspNetUser_Id",
                        column: x => x.AspNetUser_Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_customers_Companies_CompanyID",
                        column: x => x.CompanyID,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AspNetUser_Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HourlyWage = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecrutmentDay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_employees_AspNetUsers_AspNetUser_Id",
                        column: x => x.AspNetUser_Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_employees_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "customerComplaints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsReviewed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Resolved = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customerComplaints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_customerComplaints_customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DOCUMENT_TYPE = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: true),
                    For_RentId = table.Column<int>(type: "int", nullable: true),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Hours = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_documents_employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_documents_for_Rents_For_RentId",
                        column: x => x.For_RentId,
                        principalTable: "for_Rents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_documents_services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "services",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "infos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankInfo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxBracket = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    SocialSecurityNum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VacationDays = table.Column<double>(type: "float", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_infos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_infos_employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lazyWorkers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lazyWorkers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_lazyWorkers_employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "shifts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    PlannedStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlannedEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualEnd = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shifts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_shifts_employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "customerDocuments",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customerDocuments", x => new { x.CustomerId, x.DocumentId });
                    table.ForeignKey(
                        name: "FK_customerDocuments_customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_customerDocuments_documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "departments",
                columns: new[] { "Id", "Name", "WorkTask" },
                values: new object[,]
                {
                    { 1, "Sales", "Sales" },
                    { 2, "HR", "Human Resources" },
                    { 3, "Construction", "Construction" }
                });

            migrationBuilder.InsertData(
                table: "for_Rents",
                columns: new[] { "Id", "Amount", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 3, 2, "Mini excavator, 3 tons.", "A compact 3-ton excavator that fits through narrow gates and works well in gardens and tight building sites. Suitable for digging foundations, trenches and drainage. Operator not included.", 900m, "Mini excavator" },
                    { 4, 10, "Scaffolding set, per section.", "Modular scaffolding rented per section, so you only pay for the length and height you need. Quick to assemble for facade, roof and painting work.", 150m, "Scaffolding" },
                    { 5, 4, "Electric mixer, 160 liters.", "Electric 160-liter mixer for mortar and concrete. Quiet and fume-free, so it can be used indoors or in enclosed areas with a power outlet nearby.", 120m, "Concrete mixer" },
                    { 6, 2, "Compact loader for tight spaces.", "A compact loader that turns on the spot, ideal for moving soil, gravel and debris in tight spaces. Attachments such as pallet forks and buckets can be arranged.", 850m, "Skid steer loader" },
                    { 7, 1, "Telescopic handler, 9 m reach.", "A telescopic handler with a 9 m reach for lifting materials to roofs and upper floors. Combines the work of a forklift and a small crane on uneven ground.", 950m, "Telehandler" },
                    { 8, 3, "Electric lift, 8 m working height.", "Electric scissor lift with an 8 m working height. Quiet and emission-free, suited for indoor ceilings, ventilation work and installations at height.", 400m, "Scissor lift" },
                    { 9, 5, "Compacting gravel and sand.", "Compacts gravel, sand and crushed stone before paving or foundation work. A properly compacted base prevents settling and cracks later on.", 180m, "Plate compactor" },
                    { 10, 4, "Electric breaker, 20 kg.", "A 20 kg electric breaker for concrete, asphalt and masonry. Good for removing floors, walls and foundations. Hearing protection is recommended.", 160m, "Jackhammer" },
                    { 11, 3, "Petrol generator for sites.", "A 5 kW petrol generator that supplies power for tools and lighting where there is no mains electricity. Use outdoors only, with good ventilation.", 140m, "Generator 5 kW" },
                    { 12, 3, "Portable compressor with hose.", "Portable compressor with hose for nail guns, impact wrenches and spray equipment. Easy to move around the site.", 130m, "Air compressor" },
                    { 13, 6, "Wet tile saw.", "Wet tile saw for clean, precise cuts in ceramic, porcelain and natural stone. The water keeps dust down and extends the life of the blade.", 90m, "Tile cutter" },
                    { 14, 2, "Belt sander for wooden floors.", "Belt sander for renewing wooden floors. Removes old finish and levels the surface before oiling or lacquering. Sanding paper is sold separately.", 110m, "Floor sander" },
                    { 15, 1, "Concrete wall saw.", "Rail-guided concrete wall saw for door and window openings in walls. Gives straight, clean edges with little vibration. Requires water and experience to operate.", 300m, "Wall saw" },
                    { 16, 3, "Tipping trailer, 2 tons.", "Tipping trailer with a 2-ton capacity for moving soil, gravel and demolition waste. Tips for fast unloading.", 200m, "Dump trailer" },
                    { 17, 5, "Hot water pressure washer.", "Hot water pressure washer for facades, equipment and terraces. Hot water cleans grease and dirt more efficiently than cold.", 100m, "Pressure washer" },
                    { 18, 40, "Temporary fence panel, 3.5 m.", "Temporary fence panels, 3.5 m each, for securing building sites and keeping the public out. Rented per panel, with stands included.", 30m, "Site fence panels" },
                    { 19, 4, "Electric heater, 9 kW.", "A 9 kW electric heater for keeping sites warm and helping paint, plaster and glue dry in cold weather. Needs a suitable three-phase outlet.", 120m, "Construction heater" },
                    { 20, 6, "Drying after water damage.", "Dehumidifier for drying out rooms after water damage or new plaster and concrete work. Runs continuously and has a drain hose connection.", 80m, "Dehumidifier" },
                    { 21, 5, "Rotating laser with tripod.", "Rotating laser level with tripod and receiver for accurate heights over large areas. Useful for floors, foundations and ceilings.", 60m, "Laser level" },
                    { 22, 1, "Compaction in narrow trenches.", "Compacts soil and gravel in narrow trenches where a plate compactor will not fit. Common for pipe and cable work.", 350m, "Trench roller" },
                    { 23, 2, "Diamond core drill rig.", "Diamond core drill rig for clean, round holes in concrete and brick, for example for pipes, ducts and cables. Used with water cooling.", 170m, "Core drill" },
                    { 24, 1, "Truck crane, 10 tons.", "A truck-mounted crane with a 10-ton capacity for heavy lifts such as beams, prefabricated parts and machinery. Supplied with a certified operator.", 1100m, "Mobile crane" },
                    { 25, 8, "Mobile work platform.", "Mobile work platform on wheels for reaching ceilings and walls safely without ladders. Lockable wheels and guard rails.", 70m, "Work platform" },
                    { 26, 6, "Manual pallet truck, 2.5 tons.", "Manual pallet truck rated for 2.5 tons, for moving heavy materials on level ground around a site or warehouse.", 40m, "Pallet truck" },
                    { 27, 10, "Open container for waste.", "Open 10 m³ container for construction and demolition waste. Placement and pickup can be arranged, and the rate is charged per hour of rental.", 60m, "Dumpster 10 m³" }
                });

            migrationBuilder.InsertData(
                table: "services",
                columns: new[] { "Id", "Description", "DetailedDescription", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 3, "Repair and replacement of roofs.", "We inspect, repair and replace roofs of all types. The price depends on roof size and material, and we always provide a quote before starting.", 650m, "Roof renovation" },
                    { 4, "Complete bathroom remodels.", "Complete bathroom remodels from demolition to finished surfaces, including waterproofing, tiling and fittings. We coordinate the different trades for you.", 700m, "Bathroom renovation" },
                    { 5, "Interior and exterior painting.", "Interior and exterior painting for homes and businesses. Includes preparation, such as scraping, filling and priming, so the finish lasts.", 450m, "Painting" },
                    { 6, "Cabinets, countertops and fittings.", "We install cabinets, countertops, appliances and fittings, and handle the adjustments to plumbing, electricity and walls that a new kitchen needs.", 720m, "Kitchen renovation" },
                    { 7, "Laminate, parquet and vinyl floors.", "Laying of laminate, parquet and vinyl floors, including leveling of the subfloor and finishing with baseboards and thresholds.", 520m, "Flooring" },
                    { 8, "Wall and floor tiles.", "Precise tiling of walls and floors in bathrooms, kitchens and entrances. Works with ceramic, porcelain and natural stone.", 600m, "Tiling" },
                    { 9, "Pipes, taps and drainage.", "Installation and repair of pipes, taps, toilets and drainage. We can also help with leaks and replacing old pipework.", 680m, "Plumbing" },
                    { 10, "Wiring, outlets and lighting.", "Wiring, outlets, fuse boxes and lighting installations carried out by authorized electricians, in new builds and renovations.", 690m, "Electrical work" },
                    { 11, "New windows and frames.", "Replacement and installation of windows and frames, with attention to airtightness, insulation and a neat finish inside and out.", 580m, "Window installation" },
                    { 12, "Interior and exterior doors.", "Installation of interior and exterior doors, including frames, hinges, locks and adjustments so the door opens and closes smoothly.", 560m, "Door installation" },
                    { 13, "Plaster, paint and cladding.", "Renovation of facades with plaster, paint or cladding. We repair damage and moisture problems before finishing the surface.", 640m, "Facade renovation" },
                    { 14, "Walls, attics and floors.", "Insulation of walls, attics and floors to lower heating costs and improve comfort. We help choose a material that suits the building.", 500m, "Insulation" },
                    { 15, "Plasterboard and finishing.", "Mounting of plasterboard walls and ceilings, with filling and sanding so the surface is ready for painting or wallpaper.", 480m, "Drywall" },
                    { 16, "Custom woodwork and framing.", "Custom woodwork such as built-in cabinets, stairs and framing, as well as general carpentry on renovation and building projects.", 590m, "Carpentry" },
                    { 17, "Wooden and composite decks.", "We design and build decks in wood or composite, including railings and stairs. We advise on materials that suit your climate and maintenance wishes.", 610m, "Deck building" },
                    { 18, "Fences and gates.", "Installation of fences and gates in wood, metal or composite. Includes setting posts so the fence stays straight over time.", 470m, "Fence installation" },
                    { 19, "Controlled demolition and removal.", "Controlled demolition of walls, floors and fittings, with sorting and removal of the waste. We protect the parts of the building that remain.", 540m, "Demolition" },
                    { 20, "Foundations and drainage.", "New foundations, repairs and drainage around the base of a building. Proper drainage protects against moisture and damage.", 750m, "Foundation work" },
                    { 21, "Slabs, steps and walls.", "Casting of slabs, steps and walls, including formwork and reinforcement. Suitable for garages, patios and foundations.", 620m, "Concrete work" },
                    { 22, "Brick and stone work.", "Brick and stone work for walls, fireplaces and garden features, including repointing and repair of old masonry.", 630m, "Masonry" },
                    { 23, "Gutters and downpipes.", "Installation and replacement of gutters and downpipes so rainwater is led away from the walls and foundation.", 460m, "Gutter installation" },
                    { 24, "Turn an attic into living space.", "We convert unused attics into bedrooms, offices or other living space, including insulation, windows, stairs and finished surfaces.", 710m, "Attic conversion" },
                    { 25, "Moisture protection and finishing.", "Finishing of basements into usable rooms. We start with moisture protection and insulation before walls, floors and lighting.", 690m, "Basement finishing" },
                    { 26, "Ventilation systems and ducts.", "Installation and adjustment of ventilation systems and ducts for a healthier indoor climate in homes and workplaces.", 570m, "Ventilation" },
                    { 27, "Cleaning and waste removal after work.", "Cleaning and waste removal after construction work, so the site is left tidy. Also available as a separate service.", 380m, "Site cleanup" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserPasskeys_UserId",
                table: "AspNetUserPasskeys",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_customerComplaints_CustomerId",
                table: "customerComplaints",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_customerDocuments_DocumentId",
                table: "customerDocuments",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_customers_AspNetUser_Id",
                table: "customers",
                column: "AspNetUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_customers_CompanyID",
                table: "customers",
                column: "CompanyID");

            migrationBuilder.CreateIndex(
                name: "IX_documents_EmployeeId",
                table: "documents",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_For_RentId",
                table: "documents",
                column: "For_RentId");

            migrationBuilder.CreateIndex(
                name: "IX_documents_ServiceId",
                table: "documents",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_employees_AspNetUser_Id",
                table: "employees",
                column: "AspNetUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_employees_DepartmentId",
                table: "employees",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_infos_EmployeeId",
                table: "infos",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lazyWorkers_EmployeeId",
                table: "lazyWorkers",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_shifts_EmployeeId",
                table: "shifts",
                column: "EmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserPasskeys");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "customerComplaints");

            migrationBuilder.DropTable(
                name: "customerDocuments");

            migrationBuilder.DropTable(
                name: "imgs");

            migrationBuilder.DropTable(
                name: "infos");

            migrationBuilder.DropTable(
                name: "lazyWorkers");

            migrationBuilder.DropTable(
                name: "shifts");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "documents");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "employees");

            migrationBuilder.DropTable(
                name: "for_Rents");

            migrationBuilder.DropTable(
                name: "services");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "departments");
        }
    }
}
