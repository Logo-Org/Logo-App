using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogoAppBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddTherapyPlanAuthor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisorderId",
                table: "TherapyPlan");

            migrationBuilder.DropColumn(
                name: "TherapyStageId",
                table: "TherapyPlan");

            migrationBuilder.DropColumn(
                name: "TherapyTaskId",
                table: "TherapyPlan");

            migrationBuilder.AddColumn<long>(
                name: "AuthorId",
                table: "TherapyPlan",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_TherapyPlan_AuthorId",
                table: "TherapyPlan",
                column: "AuthorId");

            migrationBuilder.AddForeignKey(
                name: "FK_TherapyPlan_Person_AuthorId",
                table: "TherapyPlan",
                column: "AuthorId",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TherapyPlan_Person_AuthorId",
                table: "TherapyPlan");

            migrationBuilder.DropIndex(
                name: "IX_TherapyPlan_AuthorId",
                table: "TherapyPlan");

            migrationBuilder.DropColumn(
                name: "AuthorId",
                table: "TherapyPlan");

            migrationBuilder.AddColumn<long>(
                name: "TherapyTaskId",
                table: "TherapyPlan",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "DisorderId",
                table: "TherapyPlan",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "TherapyStageId",
                table: "TherapyPlan",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
