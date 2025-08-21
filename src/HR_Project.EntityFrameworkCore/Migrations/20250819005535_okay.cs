using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HR_Project.Migrations
{
    /// <inheritdoc />
    public partial class okay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RemainingDays",
                table: "AppEmployeeBalances",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RemainingDays",
                table: "AppEmployeeBalances");
        }
    }
}
