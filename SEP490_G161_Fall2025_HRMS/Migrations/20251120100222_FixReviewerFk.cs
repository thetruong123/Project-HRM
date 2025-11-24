using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class FixReviewerFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
    name: "FK_EmployeeSummaryWorkUnits_Employees_ReviewerId",
    table: "EmployeeSummaryWorkUnits");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_ReviewerId",
                table: "EmployeeSummaryWorkUnits",
                column: "ReviewerId",
                principalTable: "Employees",
                principalColumn: "EmpID",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
        name: "FK_EmployeeSummaryWorkUnits_Employees_ReviewerId",
        table: "EmployeeSummaryWorkUnits");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeSummaryWorkUnits_Employees_ReviewerId",
                table: "EmployeeSummaryWorkUnits",
                column: "ReviewerId",
                principalTable: "Employees",
                principalColumn: "EmpID"); // hoặc giá trị cũ
        }
    }
}
