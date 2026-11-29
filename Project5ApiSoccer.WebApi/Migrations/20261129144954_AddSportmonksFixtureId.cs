using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project5ApiSoccer.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSportmonksFixtureId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SportmonksId",
                table: "Fixtures",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fixtures_SportmonksId",
                table: "Fixtures",
                column: "SportmonksId",
                unique: true,
                filter: "[SportmonksId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Fixtures_SportmonksId",
                table: "Fixtures");

            migrationBuilder.DropColumn(
                name: "SportmonksId",
                table: "Fixtures");
        }
    }
}
