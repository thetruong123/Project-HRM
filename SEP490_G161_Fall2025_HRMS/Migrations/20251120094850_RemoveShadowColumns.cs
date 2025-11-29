using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class RemoveShadowColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Departments_DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_EmployeeEmpId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeSummaryWorkUnits_DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropColumn(
                name: "DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.RenameColumn(
                name: "EmployeeEmpId",
                table: "EmployeeSummaryWorkUnits",
                newName: "ReviewerId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeSummaryWorkUnits_EmployeeEmpId",
                table: "EmployeeSummaryWorkUnits",
                newName: "IX_EmployeeSummaryWorkUnits_ReviewerId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_ReviewerId",
                table: "EmployeeSummaryWorkUnits",
                column: "ReviewerId",
                principalTable: "Employees",
                principalColumn: "EmpID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_ReviewerId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.RenameColumn(
                name: "ReviewerId",
                table: "EmployeeSummaryWorkUnits",
                newName: "EmployeeEmpId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeSummaryWorkUnits_ReviewerId",
                table: "EmployeeSummaryWorkUnits",
                newName: "IX_EmployeeSummaryWorkUnits_EmployeeEmpId");

            migrationBuilder.AddColumn<int>(
                name: "DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSummaryWorkUnits_DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits",
                column: "DepartmentDeptId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Departments_DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits",
                column: "DepartmentDeptId",
                principalTable: "Departments",
                principalColumn: "DeptID");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_EmployeeEmpId",
                table: "EmployeeSummaryWorkUnits",
                column: "EmployeeEmpId",
                principalTable: "Employees",
                principalColumn: "EmpID");
        }
    }
}
