using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class RenameReviewerToCheckedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_ReviewerId",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.RenameColumn(
                name: "ReviewerId",
                table: "EmployeeSummaryWorkUnits",
                newName: "CheckedById");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeSummaryWorkUnits_ReviewerId",
                table: "EmployeeSummaryWorkUnits",
                newName: "IX_EmployeeSummaryWorkUnits_CheckedById");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_CheckedById",
                table: "EmployeeSummaryWorkUnits",
                column: "CheckedById",
                principalTable: "Employees",
                principalColumn: "EmpID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_CheckedById",
                table: "EmployeeSummaryWorkUnits");

            migrationBuilder.RenameColumn(
                name: "CheckedById",
                table: "EmployeeSummaryWorkUnits",
                newName: "ReviewerId");

            migrationBuilder.RenameIndex(
                name: "IX_EmployeeSummaryWorkUnits_CheckedById",
                table: "EmployeeSummaryWorkUnits",
                newName: "IX_EmployeeSummaryWorkUnits_ReviewerId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_ReviewerId",
                table: "EmployeeSummaryWorkUnits",
                column: "ReviewerId",
                principalTable: "Employees",
                principalColumn: "EmpID");
        }
    }
}
