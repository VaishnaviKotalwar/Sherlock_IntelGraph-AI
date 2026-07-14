using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Sherlock_IntelGraph_AI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cases",
                columns: table => new
                {
                    CaseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OpenedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClosedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cases", x => x.CaseId);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    LocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    ObservedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.LocationId);
                    table.ForeignKey(
                        name: "FK_Locations_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "CaseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    PersonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Alias = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    GovernmentId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsPersonOfInterest = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.PersonId);
                    table.ForeignKey(
                        name: "FK_Persons_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "CaseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Phones",
                columns: table => new
                {
                    PhoneId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Imei = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Imsi = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Carrier = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsBurner = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Phones", x => x.PhoneId);
                    table.ForeignKey(
                        name: "FK_Phones_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "CaseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    VehicleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    PlateNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Vin = table.Column<string>(type: "nvarchar(17)", maxLength: 17, nullable: true),
                    Make = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Year = table.Column<short>(type: "smallint", nullable: true),
                    IsStolen = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.VehicleId);
                    table.ForeignKey(
                        name: "FK_Vehicles_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "CaseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Relationships",
                columns: table => new
                {
                    RelationshipId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    RelationshipType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ConfidenceScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    DetectedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SourcePersonId = table.Column<int>(type: "int", nullable: true),
                    SourceVehicleId = table.Column<int>(type: "int", nullable: true),
                    SourcePhoneId = table.Column<int>(type: "int", nullable: true),
                    SourceLocationId = table.Column<int>(type: "int", nullable: true),
                    TargetPersonId = table.Column<int>(type: "int", nullable: true),
                    TargetVehicleId = table.Column<int>(type: "int", nullable: true),
                    TargetPhoneId = table.Column<int>(type: "int", nullable: true),
                    TargetLocationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Relationships", x => x.RelationshipId);
                    table.CheckConstraint("CK_Relationship_SourceEntity", "[SourcePersonId] IS NOT NULL OR [SourceVehicleId] IS NOT NULL OR [SourcePhoneId] IS NOT NULL OR [SourceLocationId] IS NOT NULL");
                    table.CheckConstraint("CK_Relationship_TargetEntity", "[TargetPersonId] IS NOT NULL OR [TargetVehicleId] IS NOT NULL OR [TargetPhoneId] IS NOT NULL OR [TargetLocationId] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_Relationships_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "CaseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Relationships_Locations_SourceLocationId",
                        column: x => x.SourceLocationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Relationships_Locations_TargetLocationId",
                        column: x => x.TargetLocationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Relationships_Persons_SourcePersonId",
                        column: x => x.SourcePersonId,
                        principalTable: "Persons",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Relationships_Persons_TargetPersonId",
                        column: x => x.TargetPersonId,
                        principalTable: "Persons",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Relationships_Phones_SourcePhoneId",
                        column: x => x.SourcePhoneId,
                        principalTable: "Phones",
                        principalColumn: "PhoneId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Relationships_Phones_TargetPhoneId",
                        column: x => x.TargetPhoneId,
                        principalTable: "Phones",
                        principalColumn: "PhoneId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Relationships_Vehicles_SourceVehicleId",
                        column: x => x.SourceVehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Relationships_Vehicles_TargetVehicleId",
                        column: x => x.TargetVehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Cases",
                columns: new[] { "CaseId", "CaseNumber", "ClosedOn", "Description", "OpenedOn", "Status", "Title" },
                values: new object[,]
                {
                    { 1, "PSJ-2025-0001", null, "Late-night pharmacy burglary via rear alley entry.", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "South District Pharmacy Burglary" },
                    { 2, "PSJ-2025-0002", null, "Coordinated distraction theft near ticket kiosks.", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Transit Hub Pickpocket Ring" },
                    { 3, "PSJ-2025-0003", null, "Targeted nighttime metal theft from industrial lots.", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Warehouse Copper Theft" },
                    { 4, "PSJ-2025-0004", null, "Portable skimmer deployment on suburban ATMs.", new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "ATM Skimming Cluster" },
                    { 5, "PSJ-2025-0005", null, "Short-duration curbside handoffs near schools.", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "School Zone Narcotics Delivery" },
                    { 6, "PSJ-2025-0006", null, "Late-night pharmacy burglary via rear alley entry.", new DateTime(2025, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Northside Pharmacy Burglary" },
                    { 7, "PSJ-2025-0007", null, "Impersonation of licensed towing operators.", new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Fraudulent Tow Truck Activity" },
                    { 8, "PSJ-2025-0008", null, "Fast grab-and-run theft near nightlife zones.", new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Mobile Phone Snatch Pattern" },
                    { 9, "PSJ-2025-0009", null, "Ignition accelerants placed at service entrances.", new DateTime(2025, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Commercial Arson Attempt" },
                    { 10, "PSJ-2025-0010", null, "VIN swapping and resale of stripped vehicles.", new DateTime(2025, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Auto Parts Chop Shop" },
                    { 11, "PSJ-2025-0011", null, "Card data theft from unattended pumps.", new DateTime(2025, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Card Cloning at Fuel Stations" },
                    { 12, "PSJ-2025-0012", null, "Late-night pharmacy burglary via rear alley entry.", new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "West End Pharmacy Burglary" },
                    { 13, "PSJ-2025-0013", null, "Surveillance of cash pickups before interception.", new DateTime(2025, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Payroll Robbery Crew" },
                    { 14, "PSJ-2025-0014", null, "Threat messaging backed by doxxed personal data.", new DateTime(2025, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Online Extortion Cell" },
                    { 15, "PSJ-2025-0015", null, "Container tampering and manifest manipulation.", new DateTime(2025, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Open", "Port Cargo Diversion" }
                });

            migrationBuilder.InsertData(
                table: "Locations",
                columns: new[] { "LocationId", "Address", "CaseId", "Latitude", "Longitude", "Name", "ObservedAt" },
                values: new object[,]
                {
                    { 1, "412 Hillcrest Ave", 1, 29.760421m, -95.369804m, "Hillcrest Pharmacy", new DateTime(2025, 1, 4, 23, 40, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "1200 Union St", 2, 29.755500m, -95.362100m, "Central Transit Hub", new DateTime(2025, 1, 8, 18, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "88 Dockside Rd", 3, 29.732200m, -95.329900m, "Bayline Warehouse 7", new DateTime(2025, 1, 13, 2, 10, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "905 Maple Dr", 4, 29.811200m, -95.401100m, "Maple ATM Plaza", new DateTime(2025, 1, 21, 20, 5, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "77 Oakridge Blvd", 5, 29.702300m, -95.450800m, "Oakridge High Perimeter", new DateTime(2025, 1, 31, 16, 20, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "990 North Main", 6, 29.821200m, -95.355200m, "Northside Care Pharmacy", new DateTime(2025, 2, 7, 23, 58, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "450 Beltway S", 7, 29.665200m, -95.322200m, "Interstate Lot C", new DateTime(2025, 2, 14, 11, 35, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "33 Lantern Row", 8, 29.748500m, -95.358700m, "Riverwalk Night District", new DateTime(2025, 2, 19, 22, 45, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "610 Fulton St", 9, 29.773600m, -95.347500m, "Fulton Auto Center", new DateTime(2025, 2, 24, 3, 25, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "1401 Cargo Way", 10, 29.690200m, -95.280300m, "Eastline Salvage Yard", new DateTime(2025, 3, 1, 1, 50, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "1990 I-45 Service Rd", 11, 29.842100m, -95.374300m, "North Fuel Stop", new DateTime(2025, 3, 8, 4, 10, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "2400 Briar St", 12, 29.739100m, -95.422900m, "West End Pharmacy", new DateTime(2025, 3, 14, 23, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 13, "501 Treasury Ln", 13, 29.757700m, -95.365200m, "Civic Payroll Office", new DateTime(2025, 3, 21, 9, 10, 0, 0, DateTimeKind.Unspecified) },
                    { 14, "275 Code Ave", 14, 29.742200m, -95.390700m, "Midtown Co-Work Suite", new DateTime(2025, 3, 27, 13, 5, 0, 0, DateTimeKind.Unspecified) },
                    { 15, "1 Harbor Point", 15, 29.715400m, -95.267600m, "Port Gate 4", new DateTime(2025, 4, 3, 5, 45, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Persons",
                columns: new[] { "PersonId", "Alias", "CaseId", "DateOfBirth", "FirstName", "GovernmentId", "IsPersonOfInterest", "LastName" },
                values: new object[,]
                {
                    { 1, "Lockpick", 1, new DateOnly(1991, 4, 13), "Darius", "TX-491-22-7781", true, "Mills" },
                    { 2, "CrowdFox", 2, new DateOnly(1994, 8, 9), "Elena", "TX-332-54-9103", true, "Ruiz" },
                    { 3, "Copper Jack", 3, new DateOnly(1988, 2, 20), "Mason", "TX-774-10-2674", true, "Doyle" },
                    { 4, "Patch", 4, new DateOnly(1990, 12, 17), "Priya", "TX-668-08-5145", true, "Nair" },
                    { 5, "Coach", 5, new DateOnly(1986, 11, 2), "Troy", "TX-510-90-6112", true, "Bennett" },
                    { 6, "Rear Door", 6, new DateOnly(1992, 6, 27), "Kellan", "TX-918-33-2004", true, "Shaw" },
                    { 7, "Tow Queen", 7, new DateOnly(1989, 9, 4), "Renee", "TX-204-73-9910", true, "Park" },
                    { 8, "Runner J", 8, new DateOnly(1998, 1, 12), "Jalen", "TX-602-71-1448", true, "Ibarra" },
                    { 9, "Spark", 9, new DateOnly(1987, 7, 5), "Noah", "TX-720-66-4330", true, "Vega" },
                    { 10, "VIN Doc", 10, new DateOnly(1985, 3, 14), "Brent", "TX-310-77-8820", true, "Kim" },
                    { 11, "PumpGhost", 11, new DateOnly(1993, 5, 30), "Sofia", "TX-808-20-7406", true, "Lane" },
                    { 12, "Alley Key", 12, new DateOnly(1991, 10, 18), "Mikhail", "TX-453-21-6613", true, "Orlov" },
                    { 13, "Ledger", 13, new DateOnly(1988, 4, 22), "Dana", "TX-167-49-5201", true, "Cole" },
                    { 14, "Cipher", 14, new DateOnly(1995, 2, 8), "Isaac", "TX-902-02-3399", true, "Moore" },
                    { 15, "Manifest", 15, new DateOnly(1990, 1, 25), "Leah", "TX-285-39-1108", true, "Tran" }
                });

            migrationBuilder.InsertData(
                table: "Phones",
                columns: new[] { "PhoneId", "Carrier", "CaseId", "Imei", "Imsi", "IsBurner", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "MetroNet", 1, "356938035643809", "310150123450001", true, "+1-555-0131" },
                    { 2, "MetroNet", 2, "353490067821194", "310150123450002", true, "+1-555-0199" },
                    { 3, "AmeriCell", 3, "861181042775431", "310150123450003", false, "+1-555-0173" },
                    { 4, "AmeriCell", 4, "356996104221578", "310150123450004", true, "+1-555-0128" },
                    { 5, "SkyMobile", 5, "354120090045672", "310150123450005", true, "+1-555-0186" },
                    { 6, "MetroNet", 6, "356938035643809", "310150123450006", true, "+1-555-0131" },
                    { 7, "SkyMobile", 7, "353918051006314", "310150123450007", false, "+1-555-0144" },
                    { 8, "MetroNet", 8, "353490067821194", "310150123450008", true, "+1-555-0199" },
                    { 9, "AmeriCell", 9, "860924054199005", "310150123450009", false, "+1-555-0167" },
                    { 10, "MetroNet", 10, "355764090223511", "310150123450010", false, "+1-555-0112" },
                    { 11, "SkyMobile", 11, "353490061112507", "310150123450011", true, "+1-555-0179" },
                    { 12, "MetroNet", 12, "356938035643809", "310150123450012", true, "+1-555-0131" },
                    { 13, "AmeriCell", 13, "359875106023590", "310150123450013", false, "+1-555-0155" },
                    { 14, "MetroNet", 14, "353490067821194", "310150123450014", true, "+1-555-0199" },
                    { 15, "SkyMobile", 15, "356789109921440", "310150123450015", false, "+1-555-0103" }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "VehicleId", "CaseId", "Color", "IsStolen", "Make", "Model", "PlateNumber", "Vin", "Year" },
                values: new object[,]
                {
                    { 1, 1, "White", false, "Ford", "Transit", "TX-LM2-7714", "1FTNE2CM1FKA12101", (short)2019 },
                    { 2, 2, "Gray", false, "Nissan", "Sentra", "TX-QR8-1193", "3N1AB7AP4HY287661", (short)2017 },
                    { 3, 3, "Black", true, "Jeep", "Grand Cherokee", "TX-JD3-9045", "1C4RJFCG8KC617253", (short)2019 },
                    { 4, 4, "Blue", false, "Toyota", "Corolla", "TX-AG1-4438", "2T1BURHE0JC041215", (short)2018 },
                    { 5, 5, "Black", false, "Chevrolet", "Tahoe", "TX-KN6-2209", "1GNSKCKC8GR402114", (short)2016 },
                    { 6, 6, "White", false, "Ford", "Transit", "TX-LM2-7714", "1FTNE2CM1FKA12101", (short)2019 },
                    { 7, 7, "White", false, "Ford", "F-450", "TX-TW5-3321", "1FDXF46S12EC58321", (short)2020 },
                    { 8, 8, "Red", false, "Honda", "Civic", "TX-NP7-5610", "2HGFC2F68JH550201", (short)2018 },
                    { 9, 9, "Silver", false, "GMC", "Yukon", "TX-HR4-7318", "1GKS2HKJ0GR179155", (short)2016 },
                    { 10, 10, "Black", true, "Ram", "1500", "TX-VC9-6488", "1C6RR7LT7HS808431", (short)2017 },
                    { 11, 11, "White", false, "Nissan", "Altima", "TX-PM2-8840", "1N4AL3AP5GC205410", (short)2016 },
                    { 12, 12, "White", false, "Ford", "Transit", "TX-LM2-7714", "1FTNE2CM1FKA12101", (short)2019 },
                    { 13, 13, "Gray", false, "Hyundai", "Sonata", "TX-RB3-1407", "5NPE34AF6FH182340", (short)2015 },
                    { 14, 14, "Black", false, "Honda", "Accord", "TX-EX1-2569", "1HGCR2F56FA145601", (short)2015 },
                    { 15, 15, "Blue", false, "Peterbilt", "579", "TX-CG4-9902", "1XPWD49X7DD182265", (short)2021 }
                });

            migrationBuilder.InsertData(
                table: "Relationships",
                columns: new[] { "RelationshipId", "CaseId", "ConfidenceScore", "Description", "DetectedOn", "RelationshipType", "SourceLocationId", "SourcePersonId", "SourcePhoneId", "SourceVehicleId", "TargetLocationId", "TargetPersonId", "TargetPhoneId", "TargetVehicleId" },
                values: new object[,]
                {
                    { 1, 1, 91.20m, "Suspect observed driving white van.", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 1, null, null, null, null, null, 1 },
                    { 2, 1, 89.10m, "Burner phone active during burglary window.", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 1, null, null, null, null, 1, null },
                    { 3, 2, 84.50m, "Driver circles transit exits repeatedly.", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 2, null, null, null, null, null, 2 },
                    { 4, 2, 86.40m, "Shared pickup coordination number.", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 2, null, null, null, null, 2, null },
                    { 5, 3, 88.00m, "SUV used for tool transport.", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 3, null, null, null, null, null, 3 },
                    { 6, 3, 82.70m, "Primary coordination device seized.", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 3, null, null, null, null, 3, null },
                    { 7, 4, 90.25m, "Sedan parked near skimming target ATM.", new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 4, null, null, null, null, null, 4 },
                    { 8, 4, 85.80m, "Device setup instructions via disposable line.", new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 4, null, null, null, null, 4, null },
                    { 9, 5, 87.95m, "SUV seen in three delivery stops.", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 5, null, null, null, null, null, 5 },
                    { 10, 5, 92.60m, "Encrypted messages from burner line.", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 5, null, null, null, null, 5, null },
                    { 11, 6, 94.10m, "Same van pattern as case PSJ-2025-0001.", new DateTime(2025, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 6, null, null, null, null, null, 6 },
                    { 12, 6, 93.75m, "Phone matches prior burglary contact list.", new DateTime(2025, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 6, null, null, null, null, 6, null },
                    { 13, 7, 89.90m, "Tow truck used in unauthorized removals.", new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 7, null, null, null, null, null, 7 },
                    { 14, 7, 84.90m, "Dispatch impersonation calls traced.", new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 7, null, null, null, null, 7, null },
                    { 15, 8, 86.20m, "Escape vehicle seen near nightlife strip.", new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 8, null, null, null, null, null, 8 },
                    { 16, 8, 91.85m, "Phone number overlaps transit ring case.", new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 8, null, null, null, null, 8, null },
                    { 17, 9, 80.40m, "SUV recorded circling targeted site.", new DateTime(2025, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 9, null, null, null, null, null, 9 },
                    { 18, 9, 83.15m, "Call records align with ignition timeline.", new DateTime(2025, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 9, null, null, null, null, 9, null },
                    { 19, 10, 90.60m, "Pickup used to move stripped parts.", new DateTime(2025, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 10, null, null, null, null, null, 10 },
                    { 20, 10, 88.15m, "Phone active at chop shop overnight.", new DateTime(2025, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 10, null, null, null, null, 10, null },
                    { 21, 11, 87.00m, "Sedan at multiple compromised pumps.", new DateTime(2025, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 11, null, null, null, null, null, 11 },
                    { 22, 11, 92.25m, "Frequent SIM swaps from burner line.", new DateTime(2025, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 11, null, null, null, null, 11, null },
                    { 23, 12, 95.10m, "Identical van and route as other pharmacy burglaries.", new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 12, null, null, null, null, null, 12 },
                    { 24, 12, 96.00m, "Common IMEI with prior burglary events.", new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 12, null, null, null, null, 12, null },
                    { 25, 13, 85.60m, "Sedan tails payroll transport routes.", new DateTime(2025, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 13, null, null, null, null, null, 13 },
                    { 26, 13, 88.90m, "Phone used for look-out timing updates.", new DateTime(2025, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 13, null, null, null, null, 13, null },
                    { 27, 14, 81.10m, "Vehicle linked to SIM purchase locations.", new DateTime(2025, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 14, null, null, null, null, null, 14 },
                    { 28, 14, 94.40m, "Phone number reused from two earlier cases.", new DateTime(2025, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 14, null, null, null, null, 14, null },
                    { 29, 15, 89.35m, "Truck enters restricted cargo lane before diversion.", new DateTime(2025, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Operates", null, 15, null, null, null, null, null, 15 },
                    { 30, 15, 86.75m, "Device tracks shipment interception checkpoints.", new DateTime(2025, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uses", null, 15, null, null, null, null, 15, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cases_CaseNumber",
                table: "Cases",
                column: "CaseNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CaseId",
                table: "Locations",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_CaseId",
                table: "Persons",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_CaseId",
                table: "Phones",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationships_CaseId",
                table: "Relationships",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationships_SourceLocationId",
                table: "Relationships",
                column: "SourceLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationships_SourcePersonId",
                table: "Relationships",
                column: "SourcePersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationships_SourcePhoneId",
                table: "Relationships",
                column: "SourcePhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationships_SourceVehicleId",
                table: "Relationships",
                column: "SourceVehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationships_TargetLocationId",
                table: "Relationships",
                column: "TargetLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationships_TargetPersonId",
                table: "Relationships",
                column: "TargetPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationships_TargetPhoneId",
                table: "Relationships",
                column: "TargetPhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Relationships_TargetVehicleId",
                table: "Relationships",
                column: "TargetVehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_CaseId",
                table: "Vehicles",
                column: "CaseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Relationships");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "Persons");

            migrationBuilder.DropTable(
                name: "Phones");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "Cases");
        }
    }
}
