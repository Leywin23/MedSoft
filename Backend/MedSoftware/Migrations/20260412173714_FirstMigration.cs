using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MedSoftware.Migrations
{
    /// <inheritdoc />
    public partial class FirstMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PatientId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PractitionerName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    IsUrgent = table.Column<bool>(type: "INTEGER", nullable: false),
                    RoomNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    OnlineLink = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsOnline = table.Column<bool>(type: "INTEGER", nullable: false),
                    StatusString = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Pesel = table.Column<string>(type: "TEXT", maxLength: 11, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    PatientType = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    StatusString = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    GuardianName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    GuardianPhone = table.Column<string>(type: "TEXT", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "Date", "IsOnline", "IsUrgent", "Notes", "OnlineLink", "PatientId", "PractitionerName", "RoomNumber", "StatusString" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 5, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), false, false, null, null, new Guid("11111111-1111-1111-1111-111111111111"), "Dr. John Smith", "A-101", "Scheduled" },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 5, 20, 14, 30, 0, 0, DateTimeKind.Unspecified), true, false, null, "https://meet.google.com/abc-defg-hij", new Guid("22222222-2222-2222-2222-222222222222"), "Dr. Anna Kowalski", null, "Scheduled" },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2026, 4, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), false, false, null, null, new Guid("33333333-3333-3333-3333-333333333333"), "Dr. Mark Johnson", "B-205", "Completed" }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "DateOfBirth", "FirstName", "LastName", "PatientType", "Pesel", "StatusString" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateOnly(1990, 1, 1), "John", "Doe", "Adult", "12345678901", "Pending" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateOnly(1985, 5, 15), "Jane", "Smith", "Adult", "10987654321", "Pending" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateOnly(1975, 3, 20), "Alice", "Johnson", "Adult", "11122233344", "Pending" }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "DateOfBirth", "FirstName", "GuardianName", "GuardianPhone", "LastName", "PatientType", "Pesel", "StatusString" },
                values: new object[] { new Guid("44444444-4444-4444-4444-444444444444"), new DateOnly(2015, 6, 10), "Tommy", "Michael Wilson", "+48123456789", "Wilson", "Child", "12345678912", "Pending" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId",
                table: "Appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Pesel",
                table: "Patients",
                column: "Pesel",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Patients");
        }
    }
}
