using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertyRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Proposals_PropertyId",
                table: "Proposals",
                column: "PropertyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Proposals_Properties_PropertyId",
                table: "Proposals",
                column: "PropertyId",
                principalTable: "Properties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Proposals_Properties_PropertyId",
                table: "Proposals");

            migrationBuilder.DropIndex(
                name: "IX_Proposals_PropertyId",
                table: "Proposals");
        }
    }
}
