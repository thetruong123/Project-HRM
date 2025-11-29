using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class RemoveShadowcolumn2 : Migration
    {
        /// <inheritdoc />''
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentSummaryWorkUnits_Departments_DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits");
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentSummaryWorkUnits_Employees_EmployeeEmpId",
                table: "DepartmentSummaryWorkUnits");
            migrationBuilder.DropIndex(
                name: "IX_DepartmentSummaryWorkUnits_DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits");
            migrationBuilder.DropIndex(
                name: "IX_DepartmentSummaryWorkUnits_EmployeeEmpId",
                table: "DepartmentSummaryWorkUnits");

            migrationBuilder.DropColumn(
                name: "DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits");
            migrationBuilder.DropColumn(
                name: "EmployeeEmpId",
                table: "DepartmentSummaryWorkUnits");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentSummaryWorkUnits_DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits",
                column: "DepartmentDeptId");

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentSummaryWorkUnits_Departments_DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits",
                column: "DepartmentDeptId",
                principalTable: "Departments",
                principalColumn: "DeptID");
        }
    }
}
