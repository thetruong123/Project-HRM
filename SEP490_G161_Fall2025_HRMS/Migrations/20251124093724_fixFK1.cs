using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class fixFK1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeEmpId",
                table: "DepartmentSummaryWorkUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentSummaryWorkUnits_EmployeeEmpId",
                table: "DepartmentSummaryWorkUnits",
                column: "EmployeeEmpId");

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentSummaryWorkUnits_Employees_EmployeeEmpId",
                table: "DepartmentSummaryWorkUnits",
                column: "EmployeeEmpId",
                principalTable: "Employees",
                principalColumn: "EmpID");
        }
    }
}
