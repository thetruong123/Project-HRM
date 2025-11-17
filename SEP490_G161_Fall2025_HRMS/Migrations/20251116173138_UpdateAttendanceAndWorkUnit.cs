using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAttendanceAndWorkUnit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CheckedBy",
                table: "Attendance",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "TotalWorkingHours",
                table: "Attendance",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "WorkDayEquivalent",
                table: "Attendance",
                type: "real",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DepartmentSummaryWorkUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeptId = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    TotalWorkUnits = table.Column<float>(type: "real", nullable: false),
                    AcceptedByDirector = table.Column<bool>(type: "bit", nullable: true),
                    EmployeeEmpId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentSummaryWorkUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepartmentSummaryWorkUnits_Departments_DeptId",
                        column: x => x.DeptId,
                        principalTable: "Departments",
                        principalColumn: "DeptID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DepartmentSummaryWorkUnits_Employees_EmployeeEmpId",
                        column: x => x.EmployeeEmpId,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateTable(
                name: "EmployeeSummaryWorkUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    TotalWorkUnits = table.Column<float>(type: "real", nullable: false),
                    AcceptedByManager = table.Column<bool>(type: "bit", nullable: true),
                    AcceptedByDirector = table.Column<bool>(type: "bit", nullable: true),
                    EmployeeEmpId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeSummaryWorkUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeSummaryWorkUnits_Employees_EmpId",
                        column: x => x.EmpId,
                        principalTable: "Employees",
                        principalColumn: "EmpID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeSummaryWorkUnits_Employees_EmployeeEmpId",
                        column: x => x.EmployeeEmpId,
                        principalTable: "Employees",
                        principalColumn: "EmpID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_CheckedBy",
                table: "Attendance",
                column: "CheckedBy");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentSummaryWorkUnits_DeptId",
                table: "DepartmentSummaryWorkUnits",
                column: "DeptId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentSummaryWorkUnits_EmployeeEmpId",
                table: "DepartmentSummaryWorkUnits",
                column: "EmployeeEmpId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSummaryWorkUnits_EmpId",
                table: "EmployeeSummaryWorkUnits",
                column: "EmpId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSummaryWorkUnits_EmployeeEmpId",
                table: "EmployeeSummaryWorkUnits",
                column: "EmployeeEmpId");

            migrationBuilder.AddForeignKey(
                name: "FK__Attendance__CheckedBy",
                table: "Attendance",
                column: "CheckedBy",
                principalTable: "Employees",
                principalColumn: "EmpID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Attendance__CheckedBy",
                table: "Attendance");

            migrationBuilder.DropTable(
                name: "DepartmentSummaryWorkUnits");

            migrationBuilder.DropTable(
                name: "EmployeeSummaryWorkUnits");

            migrationBuilder.DropIndex(
                name: "IX_Attendance_CheckedBy",
                table: "Attendance");

            migrationBuilder.DropColumn(
                name: "CheckedBy",
                table: "Attendance");

            migrationBuilder.DropColumn(
                name: "TotalWorkingHours",
                table: "Attendance");

            migrationBuilder.DropColumn(
                name: "WorkDayEquivalent",
                table: "Attendance");
        }
    }
}
