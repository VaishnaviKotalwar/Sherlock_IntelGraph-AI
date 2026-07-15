using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Sherlock_IntelGraph_AI.Migrations
{
    /// <inheritdoc />
    public partial class ConvertToManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Cases_CaseId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Persons_Cases_CaseId",
                table: "Persons");

            migrationBuilder.DropForeignKey(
                name: "FK_Phones_Cases_CaseId",
                table: "Phones");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_Cases_CaseId",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_CaseId",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Phones_CaseId",
                table: "Phones");

            migrationBuilder.DropIndex(
                name: "IX_Persons_CaseId",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Locations_CaseId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "CaseId",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "CaseId",
                table: "Phones");

            migrationBuilder.DropColumn(
                name: "CaseId",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "CaseId",
                table: "Locations");

            migrationBuilder.CreateTable(
                name: "CaseLocations",
                columns: table => new
                {
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    CaseRole = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ConfidenceScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseLocations", x => new { x.CaseId, x.LocationId });
                    table.ForeignKey(
                        name: "FK_CaseLocations_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "CaseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseLocations_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CasePersons",
                columns: table => new
                {
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    CaseRole = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ConfidenceScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasePersons", x => new { x.CaseId, x.PersonId });
                    table.ForeignKey(
                        name: "FK_CasePersons_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "CaseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CasePersons_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CasePhones",
                columns: table => new
                {
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    PhoneId = table.Column<int>(type: "int", nullable: false),
                    CaseRole = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ConfidenceScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasePhones", x => new { x.CaseId, x.PhoneId });
                    table.ForeignKey(
                        name: "FK_CasePhones_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "CaseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CasePhones_Phones_PhoneId",
                        column: x => x.PhoneId,
                        principalTable: "Phones",
                        principalColumn: "PhoneId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaseVehicles",
                columns: table => new
                {
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    CaseRole = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ConfidenceScore = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseVehicles", x => new { x.CaseId, x.VehicleId });
                    table.ForeignKey(
                        name: "FK_CaseVehicles_Cases_CaseId",
                        column: x => x.CaseId,
                        principalTable: "Cases",
                        principalColumn: "CaseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseVehicles_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CaseLocations",
                columns: new[] { "CaseId", "LocationId", "CaseRole", "ConfidenceScore" },
                values: new object[,]
                {
                    { 1, 1, "PrimaryScene", 97.00m },
                    { 1, 6, "LinkedScene", 76.80m },
                    { 2, 2, "PrimaryScene", 90.15m },
                    { 2, 8, "LinkedScene", 71.40m },
                    { 3, 3, "PrimaryScene", 92.60m },
                    { 4, 4, "PrimaryScene", 89.55m },
                    { 5, 5, "PrimaryScene", 94.25m },
                    { 6, 6, "PrimaryScene", 96.10m },
                    { 7, 7, "PrimaryScene", 88.30m },
                    { 8, 2, "LinkedScene", 68.20m },
                    { 8, 8, "PrimaryScene", 87.45m },
                    { 9, 9, "PrimaryScene", 84.90m },
                    { 10, 10, "PrimaryScene", 91.75m },
                    { 11, 11, "PrimaryScene", 90.40m },
                    { 12, 1, "LinkedScene", 79.60m },
                    { 12, 12, "PrimaryScene", 97.35m },
                    { 13, 13, "PrimaryScene", 86.55m },
                    { 14, 14, "PrimaryScene", 93.80m },
                    { 15, 15, "PrimaryScene", 89.10m }
                });

            migrationBuilder.InsertData(
                table: "CasePersons",
                columns: new[] { "CaseId", "PersonId", "CaseRole", "ConfidenceScore" },
                values: new object[,]
                {
                    { 1, 1, "Suspect", 96.40m },
                    { 1, 6, "Accomplice", 81.25m },
                    { 2, 2, "Suspect", 92.10m },
                    { 2, 8, "Witness", 63.50m },
                    { 3, 3, "Suspect", 90.30m },
                    { 3, 10, "Associate", 72.80m },
                    { 4, 4, "Suspect", 88.00m },
                    { 4, 11, "PersonOfInterest", 69.40m },
                    { 5, 5, "Suspect", 94.10m },
                    { 6, 1, "Associate", 84.75m },
                    { 6, 6, "Suspect", 95.60m },
                    { 7, 7, "Suspect", 91.10m },
                    { 8, 2, "Associate", 70.95m },
                    { 8, 8, "Suspect", 86.20m },
                    { 9, 9, "Suspect", 89.45m },
                    { 10, 10, "Suspect", 90.85m },
                    { 11, 11, "Suspect", 93.15m },
                    { 12, 1, "Associate", 80.30m },
                    { 12, 12, "Suspect", 96.75m },
                    { 13, 13, "Suspect", 87.55m },
                    { 14, 2, "Associate", 74.00m },
                    { 14, 14, "Suspect", 92.90m },
                    { 15, 15, "Suspect", 89.95m }
                });

            migrationBuilder.InsertData(
                table: "CasePhones",
                columns: new[] { "CaseId", "PhoneId", "CaseRole", "ConfidenceScore" },
                values: new object[,]
                {
                    { 1, 1, "Coordinator", 94.60m },
                    { 2, 2, "Coordinator", 89.30m },
                    { 3, 3, "Coordinator", 84.25m },
                    { 4, 4, "Coordinator", 86.70m },
                    { 5, 5, "Coordinator", 93.20m },
                    { 6, 1, "Coordinator", 95.90m },
                    { 7, 7, "Coordinator", 82.55m },
                    { 8, 2, "Coordinator", 91.05m },
                    { 9, 9, "Coordinator", 80.35m },
                    { 10, 10, "Coordinator", 87.10m },
                    { 11, 11, "Coordinator", 91.40m },
                    { 12, 1, "Coordinator", 96.20m },
                    { 13, 13, "Coordinator", 86.45m },
                    { 14, 2, "Coordinator", 94.15m },
                    { 15, 15, "Coordinator", 85.95m }
                });

            migrationBuilder.InsertData(
                table: "CaseVehicles",
                columns: new[] { "CaseId", "VehicleId", "CaseRole", "ConfidenceScore" },
                values: new object[,]
                {
                    { 1, 1, "Getaway", 95.10m },
                    { 2, 2, "Primary", 88.45m },
                    { 3, 3, "Primary", 90.20m },
                    { 4, 4, "Primary", 87.75m },
                    { 5, 5, "Distribution", 91.35m },
                    { 6, 1, "Getaway", 96.00m },
                    { 7, 7, "Primary", 92.65m },
                    { 8, 8, "Primary", 85.15m },
                    { 9, 9, "Primary", 83.95m },
                    { 10, 10, "Primary", 89.80m },
                    { 11, 11, "Primary", 88.90m },
                    { 12, 1, "Getaway", 96.85m },
                    { 13, 13, "Primary", 84.70m },
                    { 14, 14, "Primary", 82.25m },
                    { 15, 15, "Primary", 90.55m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CaseLocations_LocationId",
                table: "CaseLocations",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_CasePersons_PersonId",
                table: "CasePersons",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_CasePhones_PhoneId",
                table: "CasePhones",
                column: "PhoneId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseVehicles_VehicleId",
                table: "CaseVehicles",
                column: "VehicleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CaseLocations");

            migrationBuilder.DropTable(
                name: "CasePersons");

            migrationBuilder.DropTable(
                name: "CasePhones");

            migrationBuilder.DropTable(
                name: "CaseVehicles");

            migrationBuilder.AddColumn<int>(
                name: "CaseId",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CaseId",
                table: "Phones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CaseId",
                table: "Persons",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CaseId",
                table: "Locations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 1,
                column: "CaseId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 2,
                column: "CaseId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 3,
                column: "CaseId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 4,
                column: "CaseId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 5,
                column: "CaseId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 6,
                column: "CaseId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 7,
                column: "CaseId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 8,
                column: "CaseId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 9,
                column: "CaseId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 10,
                column: "CaseId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 11,
                column: "CaseId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 12,
                column: "CaseId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 13,
                column: "CaseId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 14,
                column: "CaseId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "LocationId",
                keyValue: 15,
                column: "CaseId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1,
                column: "CaseId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 2,
                column: "CaseId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 3,
                column: "CaseId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 4,
                column: "CaseId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 5,
                column: "CaseId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 6,
                column: "CaseId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 7,
                column: "CaseId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 8,
                column: "CaseId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 9,
                column: "CaseId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 10,
                column: "CaseId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 11,
                column: "CaseId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 12,
                column: "CaseId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 13,
                column: "CaseId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 14,
                column: "CaseId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 15,
                column: "CaseId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 1,
                column: "CaseId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 2,
                column: "CaseId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 3,
                column: "CaseId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 4,
                column: "CaseId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 5,
                column: "CaseId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 6,
                column: "CaseId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 7,
                column: "CaseId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 8,
                column: "CaseId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 9,
                column: "CaseId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 10,
                column: "CaseId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 11,
                column: "CaseId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 12,
                column: "CaseId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 13,
                column: "CaseId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 14,
                column: "CaseId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Phones",
                keyColumn: "PhoneId",
                keyValue: 15,
                column: "CaseId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 1,
                column: "CaseId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 2,
                column: "CaseId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 3,
                column: "CaseId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 4,
                column: "CaseId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 5,
                column: "CaseId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 6,
                column: "CaseId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 7,
                column: "CaseId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 8,
                column: "CaseId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 9,
                column: "CaseId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 10,
                column: "CaseId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 11,
                column: "CaseId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 12,
                column: "CaseId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 13,
                column: "CaseId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 14,
                column: "CaseId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: 15,
                column: "CaseId",
                value: 15);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_CaseId",
                table: "Vehicles",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_CaseId",
                table: "Phones",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_CaseId",
                table: "Persons",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CaseId",
                table: "Locations",
                column: "CaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Cases_CaseId",
                table: "Locations",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "CaseId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_Cases_CaseId",
                table: "Persons",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "CaseId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Phones_Cases_CaseId",
                table: "Phones",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "CaseId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Cases_CaseId",
                table: "Vehicles",
                column: "CaseId",
                principalTable: "Cases",
                principalColumn: "CaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
