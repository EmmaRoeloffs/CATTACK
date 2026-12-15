using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatAttack.Api.Migrations
{
    /// <inheritdoc />
    public partial class RemovePlayerEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE `Users` DROP INDEX `IX_Users_Email`, DROP COLUMN `Email`;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            // Deleted addresses cannot be recovered. The old schema requires a unique address for each user.
            migrationBuilder.Sql("""
                UPDATE `Users` SET `Email` = CONCAT('player-', `Id`, '@rollback.invalid');
                ALTER TABLE `Users` MODIFY COLUMN `Email` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
                    ADD UNIQUE INDEX `IX_Users_Email` (`Email`);
                """);
        }
    }
}
