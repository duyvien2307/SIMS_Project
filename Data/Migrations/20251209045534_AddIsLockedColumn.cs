using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIMS_Project.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsLockedColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLocked",
                table: "Enrollments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Enrollments");
        }
    }
}
