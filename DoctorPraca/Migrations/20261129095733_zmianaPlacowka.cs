using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorPraca.Migrations
{
    /// <inheritdoc />
    public partial class zmianaPlacowka : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Workplaces");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Workplaces",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Workplaces");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Workplaces",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
