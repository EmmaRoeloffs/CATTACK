using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatAttack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayerStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE SQL SECURITY INVOKER VIEW `PlayerStats` AS
                SELECT users.`Id` AS `UserId`, users.`Username`,
                       COUNT(CASE WHEN battles.`Status` = 'Won' THEN 1 END) AS `Wins`,
                       COUNT(CASE WHEN battles.`Status` = 'Lost' THEN 1 END) AS `Losses`,
                       CAST(SUM(battles.`XpEarned`) AS SIGNED) AS `Experience`
                FROM `Users` AS users
                JOIN `Cats` AS cats ON cats.`UserId` = users.`Id`
                JOIN `Battles` AS battles ON battles.`CatId` = cats.`Id`
                WHERE battles.`Status` IN ('Won', 'Lost')
                GROUP BY users.`Id`, users.`Username`;
                """);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS `PlayerStats`;");

        }
    }
}
