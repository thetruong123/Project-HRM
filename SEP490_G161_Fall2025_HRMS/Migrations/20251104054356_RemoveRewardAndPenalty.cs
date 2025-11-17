using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRewardAndPenalty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Penalties");

            migrationBuilder.DropTable(
                name: "Rewards");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Penalties",
                columns: table => new
                {
                    PenaltyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApprovedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EmpID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PenaltyDate = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Penaltie__567E06E7E03F748A", x => x.PenaltyID);
                    table.ForeignKey(
                        name: "FK__Penalties__Appro__04E4BC85",
                        column: x => x.ApprovedBy,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__Penalties__EmpID__02FC7413",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateTable(
                name: "Rewards",
                columns: table => new
                {
                    RewardID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApprovedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EmpID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RewardDate = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Rewards__8250159947F9D3D7", x => x.RewardID);
                    table.ForeignKey(
                        name: "FK__Rewards__Approve__7F2BE32F",
                        column: x => x.ApprovedBy,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                    table.ForeignKey(
                        name: "FK__Rewards__EmpID__7D439ABD",
                        column: x => x.EmpID,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Penalties_ApprovedBy",
                table: "Penalties",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Penalties_EmpID",
                table: "Penalties",
                column: "EmpID");

            migrationBuilder.CreateIndex(
                name: "IX_Rewards_ApprovedBy",
                table: "Rewards",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Rewards_EmpID",
                table: "Rewards",
                column: "EmpID");
        }
    }
}
