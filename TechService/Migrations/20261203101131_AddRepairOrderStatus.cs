using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechService.Migrations
{
    /// <inheritdoc />
    public partial class AddRepairOrderStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "RepairOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // true -> Completed (2), false -> Received (0). IsCompleted is intentionally kept.
            migrationBuilder.Sql("UPDATE RepairOrders SET Status = CASE WHEN IsCompleted = 1 THEN 2 ELSE 0 END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "RepairOrders");
        }
    }
}
