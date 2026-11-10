using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoniOfficeSpaces.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGoogleMapsUrlToProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GoogleMapsUrl",
                table: "properties",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoogleMapsUrl",
                table: "properties");
        }
    }
}
