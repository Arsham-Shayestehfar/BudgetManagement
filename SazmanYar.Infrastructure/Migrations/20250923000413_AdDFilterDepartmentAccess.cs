using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SazmanYar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdDFilterDepartmentAccess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AssignmentDelete",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AssignmentEdit",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AssignmentLook",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AssignmentRegister",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BudgetRequestDelete",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BudgetRequestEdit",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BudgetRequestLook",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BudgetRequestRegister",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PaymentDelete",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PaymentEdit",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PaymentLook",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PaymentRegister",
                table: "DepartmentAccessGroup",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignmentDelete",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "AssignmentEdit",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "AssignmentLook",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "AssignmentRegister",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "BudgetRequestDelete",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "BudgetRequestEdit",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "BudgetRequestLook",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "BudgetRequestRegister",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "PaymentDelete",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "PaymentEdit",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "PaymentLook",
                table: "DepartmentAccessGroup");

            migrationBuilder.DropColumn(
                name: "PaymentRegister",
                table: "DepartmentAccessGroup");
        }
    }
}
