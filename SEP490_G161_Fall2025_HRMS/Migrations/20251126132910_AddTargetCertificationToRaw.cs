using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEP490_G161_Fall2025_HRMS.Migrations
{
    /// <inheritdoc />
    public partial class AddTargetCertificationToRaw : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TargetCertificationId",
                table: "EmployeeCertificationRaws",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeCertificationRaws_TargetCertificationId",
                table: "EmployeeCertificationRaws",
                column: "TargetCertificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeCertificationRaws_EmployeeCertification_TargetCertificationId",
                table: "EmployeeCertificationRaws",
                column: "TargetCertificationId",
                principalTable: "EmployeeCertification",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeCertificationRaws_EmployeeCertification_TargetCertificationId",
                table: "EmployeeCertificationRaws");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeCertificationRaws_TargetCertificationId",
                table: "EmployeeCertificationRaws");

            migrationBuilder.DropColumn(
                name: "TargetCertificationId",
                table: "EmployeeCertificationRaws");
        }
    }
}
