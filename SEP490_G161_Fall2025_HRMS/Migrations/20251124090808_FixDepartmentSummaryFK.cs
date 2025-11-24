using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class FixDepartmentSummaryFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentSummaryWorkUnits_Departments_DeptId",
                table: "DepartmentSummaryWorkUnits");

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentSummaryWorkUnits_Departments_DeptId",
                table: "DepartmentSummaryWorkUnits",
                column: "DeptId",
                principalTable: "Departments",
                principalColumn: "DeptID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentSummaryWorkUnits_Departments_DeptId",
                table: "DepartmentSummaryWorkUnits");

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentSummaryWorkUnits_Departments_DeptId",
                table: "DepartmentSummaryWorkUnits",
                column: "DeptId",
                principalTable: "Departments",
                principalColumn: "DeptID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
