using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HR_Project.Migrations
{
    /// <inheritdoc />
    public partial class collecting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Days",
                table: "AppBalances",
                newName: "TotalDays");

            migrationBuilder.AddColumn<int>(
                name: "RemainingDays",
                table: "AppBalances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "AppBalances",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RemainingDays",
                table: "AppBalances");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "AppBalances");

            migrationBuilder.RenameColumn(
                name: "TotalDays",
                table: "AppBalances",
                newName: "Days");
        }
    }
}
