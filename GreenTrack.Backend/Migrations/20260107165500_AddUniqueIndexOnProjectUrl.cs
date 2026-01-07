using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenTrack.Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexOnProjectUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Projects_Url",
                table: "Projects",
                column: "Url",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Projects_Url",
                table: "Projects");
        }
    }
}
