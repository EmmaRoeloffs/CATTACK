using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatAttack.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStarterCatIntroductions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CatTypes",
                keyColumn: "Id",
                keyValue: 1001,
                column: "Description",
                value: "A cat that knows the difference between right and wrong. It stands up for the less fortunate.");

            migrationBuilder.UpdateData(
                table: "CatTypes",
                keyColumn: "Id",
                keyValue: 1002,
                column: "Description",
                value: "Shotleg claims he uses the pan for extra protection, but in reality it's to hide his bald spot.");

            migrationBuilder.UpdateData(
                table: "CatTypes",
                keyColumn: "Id",
                keyValue: 1003,
                column: "Description",
                value: "Look out! Here he comes.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CatTypes",
                keyColumn: "Id",
                keyValue: 1001,
                column: "Description",
                value: "A cat who stands up for the less fortunate.");

            migrationBuilder.UpdateData(
                table: "CatTypes",
                keyColumn: "Id",
                keyValue: 1002,
                column: "Description",
                value: "A pan-wielding cat with a closely guarded secret.");

            migrationBuilder.UpdateData(
                table: "CatTypes",
                keyColumn: "Id",
                keyValue: 1003,
                column: "Description",
                value: "A strong cat who is always ready to flex.");
        }
    }
}
