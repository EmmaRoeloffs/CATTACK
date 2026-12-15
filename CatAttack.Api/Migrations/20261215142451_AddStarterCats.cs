using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CatAttack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddStarterCats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StarterCatTypeId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "CatTypes",
                columns: new[] { "Id", "BaseAttack", "BaseDefense", "BaseEnergy", "BaseHealth", "BaseSpeed", "Description", "ImagePath", "IsStarter", "Name", "Rarity" },
                values: new object[,]
                {
                    { 1001, 12, 8, 30, 100, 10, "A cat who stands up for the less fortunate.", "Heros/Robin Cathood/Robin-cat-hero.png", true, "Robin Cathood", "Common" },
                    { 1002, 12, 8, 30, 100, 10, "A pan-wielding cat with a closely guarded secret.", "Heros/Shotleg Leo/Shotleg-Cat_Hero.png", true, "Shotleg Leo", "Common" },
                    { 1003, 12, 8, 30, 100, 10, "A strong cat who is always ready to flex.", "Heros/Purrtein Max/Purrtein_Cat_Hero.png", true, "Purrtein Max", "Common" }
                });

            migrationBuilder.Sql("""
                UPDATE `Users` AS users
                JOIN (
                    SELECT cats.`UserId`, MIN(cats.`CatTypeId`) AS `StarterTypeId`
                    FROM `Cats` AS cats
                    JOIN `CatTypes` AS types ON types.`Id` = cats.`CatTypeId`
                    WHERE types.`IsStarter` = TRUE
                    GROUP BY cats.`UserId`
                ) AS owned ON owned.`UserId` = users.`Id`
                SET users.`StarterCatTypeId` = owned.`StarterTypeId`;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Users_StarterCatTypeId",
                table: "Users",
                column: "StarterCatTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_CatTypes_StarterCatTypeId",
                table: "Users",
                column: "StarterCatTypeId",
                principalTable: "CatTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_CatTypes_StarterCatTypeId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_StarterCatTypeId",
                table: "Users");

            migrationBuilder.DeleteData(
                table: "CatTypes",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "CatTypes",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "CatTypes",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DropColumn(
                name: "StarterCatTypeId",
                table: "Users");
        }
    }
}
