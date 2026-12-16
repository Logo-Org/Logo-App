using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogoAppBackend.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTherapyTaskIdFromExercise : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TherapyTaskId",
                table: "Exercise");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "TherapyTaskId",
                table: "Exercise",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
