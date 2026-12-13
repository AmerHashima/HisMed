using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HIS.Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBranchArabicNameAndPhone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "HospitalBranches",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "HospitalBranches",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "HospitalBranches");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "HospitalBranches");
        }
    }
}
