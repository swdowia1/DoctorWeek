using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorPraca.Migrations
{
    /// <inheritdoc />
    public partial class unikalnyszablon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkSchedules_WorkplaceId",
                table: "WorkSchedules");

            migrationBuilder.CreateIndex(
                name: "IX_WorkSchedules_WorkplaceId_DayOfWeek_RateTypeId",
                table: "WorkSchedules",
                columns: new[] { "WorkplaceId", "DayOfWeek", "RateTypeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkSchedules_WorkplaceId_DayOfWeek_RateTypeId",
                table: "WorkSchedules");

            migrationBuilder.CreateIndex(
                name: "IX_WorkSchedules_WorkplaceId",
                table: "WorkSchedules",
                column: "WorkplaceId");
        }
    }
}
