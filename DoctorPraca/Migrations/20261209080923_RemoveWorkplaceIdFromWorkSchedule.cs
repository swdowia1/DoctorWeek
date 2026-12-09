using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorPraca.Migrations
{
    /// <inheritdoc />
    public partial class RemoveWorkplaceIdFromWorkSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkSchedules_Workplaces_WorkplaceId",
                table: "WorkSchedules");

            migrationBuilder.DropIndex(
                name: "IX_WorkSchedules_WorkplaceId_DayOfWeek_RateTypeId",
                table: "WorkSchedules");

            migrationBuilder.DropColumn(
                name: "WorkplaceId",
                table: "WorkSchedules");

            migrationBuilder.CreateIndex(
                name: "IX_WorkSchedules_DayOfWeek_RateTypeId",
                table: "WorkSchedules",
                columns: new[] { "DayOfWeek", "RateTypeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkSchedules_DayOfWeek_RateTypeId",
                table: "WorkSchedules");

            migrationBuilder.AddColumn<int>(
                name: "WorkplaceId",
                table: "WorkSchedules",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_WorkSchedules_WorkplaceId_DayOfWeek_RateTypeId",
                table: "WorkSchedules",
                columns: new[] { "WorkplaceId", "DayOfWeek", "RateTypeId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkSchedules_Workplaces_WorkplaceId",
                table: "WorkSchedules",
                column: "WorkplaceId",
                principalTable: "Workplaces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
