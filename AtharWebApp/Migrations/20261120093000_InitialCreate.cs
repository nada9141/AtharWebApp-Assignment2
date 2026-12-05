using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AtharWebApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Opportunities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Organization = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Hours = table.Column<int>(type: "int", nullable: false),
                    Seats = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Opportunities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Volunteers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Interest = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Volunteers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Registrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VolunteerId = table.Column<int>(type: "int", nullable: false),
                    OpportunityId = table.Column<int>(type: "int", nullable: false),
                    RegisteredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Registrations_Opportunities_OpportunityId",
                        column: x => x.OpportunityId,
                        principalTable: "Opportunities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Registrations_Volunteers_VolunteerId",
                        column: x => x.VolunteerId,
                        principalTable: "Volunteers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Opportunities",
                columns: new[] { "Id", "City", "Date", "Description", "Hours", "Organization", "Seats", "Title" },
                values: new object[,]
                {
                    { 1, "Jeddah", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pack and hand out hot meals to families before sunset.", 3, "Al-Birr Association", 5, "Distribute iftar meals" },
                    { 2, "Jeddah", new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Collect plastic and litter along the Corniche beach.", 4, "Our Environment Team", 8, "Beach clean-up" },
                    { 3, "Makkah", new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Read stories with children aged 6 to 9 and help them practise letters.", 2, "Neighborhood Library", 3, "Teach reading to children" },
                    { 4, "Riyadh", new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Set up stands, sort donated books and welcome visitors.", 5, "Insan Association", 6, "Organize the charity book fair" },
                    { 5, "Makkah", new DateTime(2027, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Accompany elderly residents to their clinic appointments.", 3, "Care Home", 2, "Help seniors with appointments" },
                    { 6, "Remote", new DateTime(2027, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Create social media posts that encourage people to volunteer.", 2, "Insan Association", 10, "Design awareness posts" },
                    { 7, "Remote", new DateTime(2027, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Help the charity's staff use the Athar platform and answer volunteer questions.", 4, "Al-Birr Association", 4, "Tech support for the platform" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_OpportunityId",
                table: "Registrations",
                column: "OpportunityId");

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_VolunteerId_OpportunityId",
                table: "Registrations",
                columns: new[] { "VolunteerId", "OpportunityId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Volunteers_Email",
                table: "Volunteers",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Registrations");

            migrationBuilder.DropTable(
                name: "Opportunities");

            migrationBuilder.DropTable(
                name: "Volunteers");
        }
    }
}
