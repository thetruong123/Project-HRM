using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSummaryWorkUnits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "AcceptedByManager",
                table: "EmployeeSummaryWorkUnits",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "AcceptedByDirector",
                table: "EmployeeSummaryWorkUnits",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeptId",
                table: "EmployeeSummaryWorkUnits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "isLocked",
                table: "EmployeeSummaryWorkUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSummaryWorkUnits_DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits",
                column: "DepartmentDeptId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSummaryWorkUnits_DeptId",
                table: "EmployeeSummaryWorkUnits",
                column: "DeptId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Departments_DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits",
                column: "DepartmentDeptId",
                principalTable: "Departments",
                principalColumn: "DeptID");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Departments_DeptId",
                table: "EmployeeSummaryWorkUnits",
                column: "DeptId",
                principalTable: "Departments",
                principalColumn: "DeptID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentSummaryWorkUnits_Departments_DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Departments_DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Departments_DeptId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeSummaryWorkUnits_DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeSummaryWorkUnits_DeptId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropIndex(
                name: "IX_DepartmentSummaryWorkUnits_DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits");

            migrationBuilder.DropColumn(
                name: "DepartmentDeptId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropColumn(
                name: "DeptId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropColumn(
                name: "isLocked",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropColumn(
                name: "DepartmentDeptId",
                table: "DepartmentSummaryWorkUnits");

            migrationBuilder.AlterColumn<bool>(
                name: "AcceptedByManager",
                table: "EmployeeSummaryWorkUnits",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "AcceptedByDirector",
                table: "EmployeeSummaryWorkUnits",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");
        }
    }
}
