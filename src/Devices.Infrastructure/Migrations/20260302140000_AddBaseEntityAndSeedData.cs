using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Devices.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBaseEntityAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Devices",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Devices",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Devices",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Devices",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Devices",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "Devices",
                columns: new[] { "Id", "Brand", "CreatedAt", "CreatedBy", "IsActive", "IsDeleted", "Name", "State" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111101"), "Acme", new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), "seed", true, false, "Laptop Pro", "Available" },
                    { new Guid("11111111-1111-1111-1111-111111111102"), "Acme", new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc), "seed", true, false, "Tablet X", "InUse" },
                    { new Guid("11111111-1111-1111-1111-111111111103"), "VendorB", new DateTime(2025, 1, 3, 0, 0, 0, DateTimeKind.Utc), "seed", true, false, "Monitor 27", "Available" },
                    { new Guid("11111111-1111-1111-1111-111111111104"), "VendorB", new DateTime(2025, 1, 4, 0, 0, 0, DateTimeKind.Utc), "seed", true, false, "Keyboard Wireless", "Inactive" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Devices",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    new Guid("11111111-1111-1111-1111-111111111101"),
                    new Guid("11111111-1111-1111-1111-111111111102"),
                    new Guid("11111111-1111-1111-1111-111111111103"),
                    new Guid("11111111-1111-1111-1111-111111111104")
                });

            migrationBuilder.DropColumn(name: "CreatedBy", table: "Devices");
            migrationBuilder.DropColumn(name: "UpdatedAt", table: "Devices");
            migrationBuilder.DropColumn(name: "UpdatedBy", table: "Devices");
            migrationBuilder.DropColumn(name: "IsActive", table: "Devices");
            migrationBuilder.DropColumn(name: "IsDeleted", table: "Devices");
        }
    }
}
