using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OptimaSyncApp.Entityframework.Migrations
{
    /// <inheritdoc />
    public partial class AddCLientIndustryRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Clients_IndustryId",
                table: "Clients",
                column: "IndustryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_Industries_IndustryId",
                table: "Clients",
                column: "IndustryId",
                principalTable: "Industries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_Industries_IndustryId",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Clients_IndustryId",
                table: "Clients");
        }
    }
}
