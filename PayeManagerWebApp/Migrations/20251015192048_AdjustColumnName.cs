using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayeManagerWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AdjustColumnName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnployeeId",
                table: "PayeComputations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EnployeeId",
                table: "PayeComputations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
