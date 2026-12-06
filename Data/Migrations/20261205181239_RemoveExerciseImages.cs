using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KryptonApi_EFCore.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveExerciseImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Carry forward any images seeded into the old table before dropping it -
            // same base-URL prefixing the seeder now applies when writing straight to ExerciseMedia.
            migrationBuilder.Sql(@"
                INSERT INTO ExerciseMedia (ExerciseId, Type, Url, SortOrder, Angle, SourceName, License, IsPrimary, CreatedAt)
                SELECT ExerciseId, 'Image', 'https://raw.githubusercontent.com/yuhonas/free-exercise-db/main/exercises/' + RelativePath, SortOrder, 'Front', 'free-exercise-db', 'Unlicense (public domain)', 0, GETUTCDATE()
                FROM ExerciseImages;
            ");

            migrationBuilder.DropTable(
                name: "ExerciseImages");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExerciseImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExerciseId = table.Column<int>(type: "int", nullable: false),
                    RelativePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExerciseImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExerciseImages_Exercises_ExerciseId",
                        column: x => x.ExerciseId,
                        principalTable: "Exercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseImages_ExerciseId",
                table: "ExerciseImages",
                column: "ExerciseId");
        }
    }
}
