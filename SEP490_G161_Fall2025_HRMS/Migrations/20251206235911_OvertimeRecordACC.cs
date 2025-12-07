using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class OvertimeRecordACC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "OvertimeRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedBy",
                table: "OvertimeRecords",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OvertimeRecords_UpdatedBy",
                table: "OvertimeRecords",
                column: "UpdatedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_OvertimeRecords_Employees_UpdatedBy",
                table: "OvertimeRecords",
                column: "UpdatedBy",
                principalTable: "Employees",
                principalColumn: "EmpID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OvertimeRecords_Employees_UpdatedBy",
                table: "OvertimeRecords");

            migrationBuilder.DropIndex(
                name: "IX_OvertimeRecords_UpdatedBy",
                table: "OvertimeRecords");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "OvertimeRecords");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "OvertimeRecords");
        }
    }
}
