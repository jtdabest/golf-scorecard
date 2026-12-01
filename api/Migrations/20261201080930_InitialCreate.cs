using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GolfScorecard.Api.Migrations;

/// <inheritdoc />
public partial class _20261201080930_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Courses",
            columns: table => new
            {
                CourseId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Location = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courses", x => x.CourseId);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                UserId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Email = table.Column<string>(type: "text", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.UserId);
            });

        migrationBuilder.CreateTable(
            name: "Holes",
            columns: table => new
            {
                HoleId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CourseId = table.Column<int>(type: "integer", nullable: false),
                HoleNumber = table.Column<int>(type: "integer", nullable: false),
                Par = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Holes", x => x.HoleId);
                table.CheckConstraint("CK_Hole_Par", "\"Par\" BETWEEN 3 AND 5");
                table.ForeignKey(
                    name: "FK_Holes_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "CourseId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Rounds",
            columns: table => new
            {
                RoundId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<int>(type: "integer", nullable: false),
                CourseId = table.Column<int>(type: "integer", nullable: false),
                DatePlayed = table.Column<DateOnly>(type: "date", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rounds", x => x.RoundId);
                table.ForeignKey(
                    name: "FK_Rounds_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "CourseId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Rounds_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "HoleScores",
            columns: table => new
            {
                HoleScoreId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RoundId = table.Column<int>(type: "integer", nullable: false),
                HoleId = table.Column<int>(type: "integer", nullable: false),
                Strokes = table.Column<int>(type: "integer", nullable: false),
                Putts = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HoleScores", x => x.HoleScoreId);
                table.CheckConstraint("CK_HoleScore_Putts", "\"Putts\" IS NULL OR \"Putts\" >= 0");
                table.CheckConstraint("CK_HoleScore_Strokes", "\"Strokes\" >= 1");
                table.ForeignKey(
                    name: "FK_HoleScores_Holes_HoleId",
                    column: x => x.HoleId,
                    principalTable: "Holes",
                    principalColumn: "HoleId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HoleScores_Rounds_RoundId",
                    column: x => x.RoundId,
                    principalTable: "Rounds",
                    principalColumn: "RoundId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Holes_CourseId_HoleNumber",
            table: "Holes",
            columns: new[] { "CourseId", "HoleNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_HoleScores_HoleId",
            table: "HoleScores",
            column: "HoleId");

        migrationBuilder.CreateIndex(
            name: "IX_HoleScores_RoundId_HoleId",
            table: "HoleScores",
            columns: new[] { "RoundId", "HoleId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Rounds_CourseId",
            table: "Rounds",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_Rounds_UserId",
            table: "Rounds",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "HoleScores");

        migrationBuilder.DropTable(
            name: "Holes");

        migrationBuilder.DropTable(
            name: "Rounds");

        migrationBuilder.DropTable(
            name: "Courses");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
