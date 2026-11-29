using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project5ApiSoccer.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSportmonksTeamId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SportmonksId",
                table: "Teams",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teams_SportmonksId",
                table: "Teams",
                column: "SportmonksId",
                unique: true,
                filter: "[SportmonksId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Teams_SportmonksId",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "SportmonksId",
                table: "Teams");
        }
    }
}
