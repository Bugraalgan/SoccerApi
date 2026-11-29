using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project5ApiSoccer.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class InitializeSeasons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        INSERT INTO [Seasons] ([SeasonName])
        VALUES (N'Test Sezonu');

        DECLARE @TestSeasonId int =
            CAST(SCOPE_IDENTITY() AS int);

        UPDATE [Fixtures]
        SET [SeasonId] = @TestSeasonId
        WHERE [SeasonId] IS NULL;

        INSERT INTO [Seasons] ([SeasonName])
        VALUES (N'2023/2024');
    ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
