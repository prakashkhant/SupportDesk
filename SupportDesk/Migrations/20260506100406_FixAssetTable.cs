using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupportDesk.Migrations
{
    /// <inheritdoc />
    public partial class FixAssetTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AssetId",
                table: "AssetRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssetRequests_ApprovedBy",
                table: "AssetRequests",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AssetRequests_AssetId",
                table: "AssetRequests",
                column: "AssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetRequests_Assets_AssetId",
                table: "AssetRequests",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "AssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetRequests_Users_ApprovedBy",
                table: "AssetRequests",
                column: "ApprovedBy",
                principalTable: "Users",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetRequests_Assets_AssetId",
                table: "AssetRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetRequests_Users_ApprovedBy",
                table: "AssetRequests");

            migrationBuilder.DropIndex(
                name: "IX_AssetRequests_ApprovedBy",
                table: "AssetRequests");

            migrationBuilder.DropIndex(
                name: "IX_AssetRequests_AssetId",
                table: "AssetRequests");

            migrationBuilder.DropColumn(
                name: "AssetId",
                table: "AssetRequests");
        }
    }
}
