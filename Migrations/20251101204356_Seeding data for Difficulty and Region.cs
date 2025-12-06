using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalksS.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedingdataforDifficultyandRegion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficultyes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("08485109-dc55-4401-a6e8-62506eb32306"), "Hard" },
                    { new Guid("b6e0652c-d883-44ea-a10f-3e2008fcb713"), "Medium" },
                    { new Guid("b70a0309-d8b2-45f1-be24-019b03d025d5"), "Easy" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImgUrl" },
                values: new object[,]
                {
                    { new Guid("4b97e935-4b41-45a6-b1ec-47c5a4a9a37e"), "BOP", "Bay of Planty", null },
                    { new Guid("644c0845-86c6-4e88-9431-62390811a94b"), "AKL", "Auckland", null },
                    { new Guid("949d74b6-3e6d-43d5-9fa8-4e5d41cfb496"), "STL", "SouthLand", null },
                    { new Guid("9cff4236-a927-4a41-bba4-0214a60afebb"), "AKL", "Auckland", "https://images" },
                    { new Guid("d8836804-4a29-4b51-91b2-f15bcb773c16"), "WGN", "wellington", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficultyes",
                keyColumn: "Id",
                keyValue: new Guid("08485109-dc55-4401-a6e8-62506eb32306"));

            migrationBuilder.DeleteData(
                table: "Difficultyes",
                keyColumn: "Id",
                keyValue: new Guid("b6e0652c-d883-44ea-a10f-3e2008fcb713"));

            migrationBuilder.DeleteData(
                table: "Difficultyes",
                keyColumn: "Id",
                keyValue: new Guid("b70a0309-d8b2-45f1-be24-019b03d025d5"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("4b97e935-4b41-45a6-b1ec-47c5a4a9a37e"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("644c0845-86c6-4e88-9431-62390811a94b"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("949d74b6-3e6d-43d5-9fa8-4e5d41cfb496"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("9cff4236-a927-4a41-bba4-0214a60afebb"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("d8836804-4a29-4b51-91b2-f15bcb773c16"));
        }
    }
}
