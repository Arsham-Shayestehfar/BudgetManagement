using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SazmanYar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccessGroup",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CreditPlace",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditPlace", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentMethod",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Request",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Request", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CreditPlaceAccessGroup",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreditPlaceId = table.Column<long>(type: "bigint", nullable: false),
                    AccessGroupId = table.Column<long>(type: "bigint", nullable: false),
                    Register = table.Column<bool>(type: "bit", nullable: false),
                    Look = table.Column<bool>(type: "bit", nullable: false),
                    Edit = table.Column<bool>(type: "bit", nullable: false),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditPlaceAccessGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreditPlaceAccessGroup_AccessGroup_AccessGroupId",
                        column: x => x.AccessGroupId,
                        principalTable: "AccessGroup",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CreditPlaceAccessGroup_CreditPlace_CreditPlaceId",
                        column: x => x.CreditPlaceId,
                        principalTable: "CreditPlace",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DepartmentAccessGroup",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: false),
                    AccessGroupId = table.Column<long>(type: "bigint", nullable: false),
                    Register = table.Column<bool>(type: "bit", nullable: false),
                    Look = table.Column<bool>(type: "bit", nullable: false),
                    Edit = table.Column<bool>(type: "bit", nullable: false),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentAccessGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepartmentAccessGroup_AccessGroup_AccessGroupId",
                        column: x => x.AccessGroupId,
                        principalTable: "AccessGroup",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DepartmentAccessGroup_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BudgetRequest",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SazmanUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: false),
                    CreditPlaceId = table.Column<long>(type: "bigint", nullable: false),
                    RequestTypeId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BudgetRequest_CreditPlace_CreditPlaceId",
                        column: x => x.CreditPlaceId,
                        principalTable: "CreditPlace",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BudgetRequest_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BudgetRequest_Request_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "Request",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RequestTypeAccessGroup",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestTypeId = table.Column<long>(type: "bigint", nullable: false),
                    AccessGroupId = table.Column<long>(type: "bigint", nullable: false),
                    Register = table.Column<bool>(type: "bit", nullable: false),
                    Look = table.Column<bool>(type: "bit", nullable: false),
                    Edit = table.Column<bool>(type: "bit", nullable: false),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTypeAccessGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestTypeAccessGroup_AccessGroup_AccessGroupId",
                        column: x => x.AccessGroupId,
                        principalTable: "AccessGroup",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestTypeAccessGroup_Request_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "Request",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserAccessGroup",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccessGroupId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccessGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAccessGroup_AccessGroup_AccessGroupId",
                        column: x => x.AccessGroupId,
                        principalTable: "AccessGroup",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserAccessGroup_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserAccessGroup_User_UserId1",
                        column: x => x.UserId1,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BudgetActions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YearMonthAndCost = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BudgetRequestId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BudgetActions_BudgetRequest_BudgetRequestId",
                        column: x => x.BudgetRequestId,
                        principalTable: "BudgetRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BudgetAssignment",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalCost = table.Column<long>(type: "bigint", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActionTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BudgetRequestId = table.Column<long>(type: "bigint", nullable: false),
                    SazmanUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetAssignment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BudgetAssignment_BudgetRequest_BudgetRequestId",
                        column: x => x.BudgetRequestId,
                        principalTable: "BudgetRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BudgetActionAssignments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignPrice = table.Column<long>(type: "bigint", nullable: false),
                    PriceTillNow = table.Column<long>(type: "bigint", nullable: false),
                    BudgetActionId = table.Column<long>(type: "bigint", nullable: false),
                    BudgetAssignmentId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetActionAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BudgetActionAssignments_BudgetActions_BudgetActionId",
                        column: x => x.BudgetActionId,
                        principalTable: "BudgetActions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BudgetActionAssignments_BudgetAssignment_BudgetAssignmentId",
                        column: x => x.BudgetAssignmentId,
                        principalTable: "BudgetAssignment",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BudgetPayment2222",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<long>(type: "bigint", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BudgetAssignmentId = table.Column<long>(type: "bigint", nullable: false),
                    PaymentMethodId = table.Column<long>(type: "bigint", nullable: false),
                    SazmanUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetPayment2222", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BudgetPayment2222_BudgetAssignment_BudgetAssignmentId",
                        column: x => x.BudgetAssignmentId,
                        principalTable: "BudgetAssignment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BudgetPayment2222_PaymentMethod_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalTable: "PaymentMethod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BudgetActionAssignments_BudgetActionId",
                table: "BudgetActionAssignments",
                column: "BudgetActionId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetActionAssignments_BudgetAssignmentId",
                table: "BudgetActionAssignments",
                column: "BudgetAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetActions_BudgetRequestId",
                table: "BudgetActions",
                column: "BudgetRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetAssignment_BudgetRequestId",
                table: "BudgetAssignment",
                column: "BudgetRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetPayment2222_BudgetAssignmentId",
                table: "BudgetPayment2222",
                column: "BudgetAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetPayment2222_PaymentMethodId",
                table: "BudgetPayment2222",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetRequest_CreditPlaceId",
                table: "BudgetRequest",
                column: "CreditPlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetRequest_DepartmentId",
                table: "BudgetRequest",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetRequest_RequestTypeId",
                table: "BudgetRequest",
                column: "RequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditPlaceAccessGroup_AccessGroupId",
                table: "CreditPlaceAccessGroup",
                column: "AccessGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditPlaceAccessGroup_CreditPlaceId",
                table: "CreditPlaceAccessGroup",
                column: "CreditPlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentAccessGroup_AccessGroupId",
                table: "DepartmentAccessGroup",
                column: "AccessGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentAccessGroup_DepartmentId",
                table: "DepartmentAccessGroup",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestTypeAccessGroup_AccessGroupId",
                table: "RequestTypeAccessGroup",
                column: "AccessGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestTypeAccessGroup_RequestTypeId",
                table: "RequestTypeAccessGroup",
                column: "RequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccessGroup_AccessGroupId",
                table: "UserAccessGroup",
                column: "AccessGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccessGroup_UserId",
                table: "UserAccessGroup",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccessGroup_UserId1",
                table: "UserAccessGroup",
                column: "UserId1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BudgetActionAssignments");

            migrationBuilder.DropTable(
                name: "BudgetPayment2222");

            migrationBuilder.DropTable(
                name: "CreditPlaceAccessGroup");

            migrationBuilder.DropTable(
                name: "DepartmentAccessGroup");

            migrationBuilder.DropTable(
                name: "RequestTypeAccessGroup");

            migrationBuilder.DropTable(
                name: "UserAccessGroup");

            migrationBuilder.DropTable(
                name: "BudgetActions");

            migrationBuilder.DropTable(
                name: "BudgetAssignment");

            migrationBuilder.DropTable(
                name: "PaymentMethod");

            migrationBuilder.DropTable(
                name: "AccessGroup");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "BudgetRequest");

            migrationBuilder.DropTable(
                name: "CreditPlace");

            migrationBuilder.DropTable(
                name: "Department");

            migrationBuilder.DropTable(
                name: "Request");
        }
    }
}
