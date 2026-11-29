using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KryptonApi_EFCore.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSessionExerciseSwaps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SessionExerciseSwaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    OriginalExerciseId = table.Column<int>(type: "int", nullable: false),
                    NewExerciseId = table.Column<int>(type: "int", nullable: false),
                    SwappedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionExerciseSwaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SessionExerciseSwaps_Exercises_NewExerciseId",
                        column: x => x.NewExerciseId,
                        principalTable: "Exercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessionExerciseSwaps_Exercises_OriginalExerciseId",
                        column: x => x.OriginalExerciseId,
                        principalTable: "Exercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessionExerciseSwaps_WorkoutSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "WorkoutSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SessionExerciseSwaps_NewExerciseId",
                table: "SessionExerciseSwaps",
                column: "NewExerciseId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionExerciseSwaps_OriginalExerciseId",
                table: "SessionExerciseSwaps",
                column: "OriginalExerciseId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionExerciseSwaps_SessionId",
                table: "SessionExerciseSwaps",
                column: "SessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SessionExerciseSwaps");
        }
    }
}
