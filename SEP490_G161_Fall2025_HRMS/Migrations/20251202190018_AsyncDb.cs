    using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class AsyncDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<string>(
            //    name: "Status",
            //    table: "DepartmentSummaryWorkUnits",
            //    type: "nvarchar(50)",
            //    maxLength: 50,
            //    nullable: false,
            //    defaultValue: "");

            //migrationBuilder.AddColumn<int>(
            //    name: "LeaveType",
            //    table: "Attendance",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<string>(
            //    name: "Symbol",
            //    table: "Attendance",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.CreateTable(
            //    name: "EmployeeRaw",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        EmpNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
            //        FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //        LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //        Dob = table.Column<DateOnly>(type: "date", nullable: true),
            //        Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
            //        CitizenIdNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
            //        Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
            //        PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
            //        Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
            //        DeptId = table.Column<int>(type: "int", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_EmployeeRaw", x => x.Id);
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "DepartmentSummaryWorkUnits");

            migrationBuilder.DropColumn(
                name: "LeaveType",
                table: "Attendance");

            migrationBuilder.DropColumn(
                name: "Symbol",
                table: "Attendance");
        }
    }
}
