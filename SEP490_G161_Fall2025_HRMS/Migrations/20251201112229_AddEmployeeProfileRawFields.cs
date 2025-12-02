using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeProfileRawFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EducationLevel",
                table: "EmployeeProfileRaws",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ethnicity",
                table: "EmployeeProfileRaws",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HealthStatus",
                table: "EmployeeProfileRaws",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Major",
                table: "EmployeeProfileRaws",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NativePlace",
                table: "EmployeeProfileRaws",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Religion",
                table: "EmployeeProfileRaws",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainingType",
                table: "EmployeeProfileRaws",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EducationLevel",
                table: "EmployeeProfileRaws");

            migrationBuilder.DropColumn(
                name: "Ethnicity",
                table: "EmployeeProfileRaws");

            migrationBuilder.DropColumn(
                name: "HealthStatus",
                table: "EmployeeProfileRaws");

            migrationBuilder.DropColumn(
                name: "Major",
                table: "EmployeeProfileRaws");

            migrationBuilder.DropColumn(
                name: "NativePlace",
                table: "EmployeeProfileRaws");

            migrationBuilder.DropColumn(
                name: "Religion",
                table: "EmployeeProfileRaws");

            migrationBuilder.DropColumn(
                name: "TrainingType",
                table: "EmployeeProfileRaws");
        }
    }
}
