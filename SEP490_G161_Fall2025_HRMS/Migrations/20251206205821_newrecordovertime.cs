using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class newrecordovertime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ApproverEmpId",
                table: "OvertimeRecords",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeRecords_ApproverEmpId",
                table: "OvertimeRecords",
                column: "ApproverEmpId");

            migrationBuilder.AddForeignKey(
                name: "FK_OvertimeRecords_Employees_ApproverEmpId",
                table: "OvertimeRecords",
                column: "ApproverEmpId",
                principalTable: "Employees",
                principalColumn: "EmpID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OvertimeRecords_Employees_ApproverEmpId",
                table: "OvertimeRecords");

            migrationBuilder.DropIndex(
                name: "IX_OvertimeRecords_ApproverEmpId",
                table: "OvertimeRecords");

            migrationBuilder.DropColumn(
                name: "ApproverEmpId",
                table: "OvertimeRecords");
        }
    }
}
