using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KryptonApi_EFCore.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddExerciseMedia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExerciseMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExerciseId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PosterUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    DurationSeconds = table.Column<int>(type: "int", nullable: true),
                    Angle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SourceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SourceUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    License = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Creator = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExerciseMedia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExerciseMedia_Exercises_ExerciseId",
                        column: x => x.ExerciseId,
                        principalTable: "Exercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseMedia_ExerciseId_Type",
                table: "ExerciseMedia",
                columns: new[] { "ExerciseId", "Type" });

            // Carry forward any existing exercise images as Type = Image media, keeping their order.
            migrationBuilder.Sql(@"
                INSERT INTO ExerciseMedia (ExerciseId, Type, Url, SortOrder, Angle, SourceName, License, IsPrimary, CreatedAt)
                SELECT ExerciseId, 'Image', RelativePath, SortOrder, 'Front', 'free-exercise-db', 'Unlicense (public domain)', 0, GETUTCDATE()
                FROM ExerciseImages;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExerciseMedia");
        }
    }
}
