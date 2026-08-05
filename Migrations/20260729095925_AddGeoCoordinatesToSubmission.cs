using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FormBuilderApp.Migrations
{
    /// <inheritdoc />
    public partial class AddGeoCoordinatesToSubmission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                table: "FormSubmissions",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                table: "FormSubmissions",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "FormSubmissions");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "FormSubmissions");
        }
    }
}
