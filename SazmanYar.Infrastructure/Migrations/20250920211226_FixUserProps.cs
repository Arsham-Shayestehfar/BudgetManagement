using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SazmanYar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixUserProps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserAccessGroup_User_UserId1",
                table: "UserAccessGroup");

            migrationBuilder.DropIndex(
                name: "IX_UserAccessGroup_UserId1",
                table: "UserAccessGroup");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "UserAccessGroup");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "UserAccessGroup",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_UserAccessGroup_UserId1",
                table: "UserAccessGroup",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_UserAccessGroup_User_UserId1",
                table: "UserAccessGroup",
                column: "UserId1",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
