using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorPraca.Migrations
{
    /// <inheritdoc />
    public partial class deleteActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RateTypes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "RateTypes",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
