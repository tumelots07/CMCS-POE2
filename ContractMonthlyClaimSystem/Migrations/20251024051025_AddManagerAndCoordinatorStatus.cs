using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractMonthlyClaimSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddManagerAndCoordinatorStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Claims",
                newName: "ManagerStatus");

            migrationBuilder.AddColumn<string>(
                name: "CoordinatorStatus",
                table: "Claims",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoordinatorStatus",
                table: "Claims");

            migrationBuilder.RenameColumn(
                name: "ManagerStatus",
                table: "Claims",
                newName: "Status");
        }
    }
}
