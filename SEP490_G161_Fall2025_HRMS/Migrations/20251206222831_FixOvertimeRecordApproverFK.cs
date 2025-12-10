using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class FixOvertimeRecordApproverFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeRecords_ApproveId",
                table: "OvertimeRecords",
                column: "ApproveId");

            migrationBuilder.AddForeignKey(
                name: "FK_OvertimeRecords_Employees_ApproveId",
                table: "OvertimeRecords",
                column: "ApproveId",
                principalTable: "Employees",
                principalColumn: "EmpID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OvertimeRecords_Employees_ApproveId",
                table: "OvertimeRecords");

            migrationBuilder.DropIndex(
                name: "IX_OvertimeRecords_ApproveId",
                table: "OvertimeRecords");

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
    }
}
