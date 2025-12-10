using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEmpDetailsAndEmpRaw : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "CitizenIdIssueDate",
                table: "Employees",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CitizenIdIssuePlace",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "PartyEntryDate",
                table: "Employees",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PermanentAddress",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "UnionEntryDate",
                table: "Employees",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CitizenIdIssueDate",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CitizenIdIssuePlace",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentAddress",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EducationLevel",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ethnicity",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HealthStatus",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Major",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NativePlace",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartyEntryDate",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Religion",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainingType",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnionEntryDate",
                table: "EmployeeRaw",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CitizenIdIssueDate",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "CitizenIdIssuePlace",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PartyEntryDate",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PermanentAddress",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "UnionEntryDate",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "CitizenIdIssueDate",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "CitizenIdIssuePlace",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "CurrentAddress",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "Ethnicity",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "HealthStatus",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "Major",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "NativePlace",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "PartyEntryDate",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "Religion",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "TrainingType",
                table: "EmployeeRaw");

            migrationBuilder.DropColumn(
                name: "UnionEntryDate",
                table: "EmployeeRaw");
        }
    }
}
