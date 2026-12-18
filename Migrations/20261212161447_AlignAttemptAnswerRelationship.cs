using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_system.Migrations
{
    /// <inheritdoc />
    public partial class AlignAttemptAnswerRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Preserve historical answers: AttemptId is the authoritative relationship.
            // Refuse to discard conflicting legacy navigation links silently.
            migrationBuilder.Sql(
                "EXEC(N'IF EXISTS (SELECT 1 FROM [AttemptAnswers] WHERE [QuizAttemptId] IS NOT NULL AND [QuizAttemptId] <> [AttemptId]) THROW 51000, ''Conflicting legacy AttemptAnswer relationship. Reconcile before migrating.'', 1;');");
            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_QuizAttempts_QuizAttemptId",
                table: "AttemptAnswers");

            migrationBuilder.DropIndex(
                name: "IX_AttemptAnswers_QuizAttemptId",
                table: "AttemptAnswers");

            migrationBuilder.DropColumn(
                name: "QuizAttemptId",
                table: "AttemptAnswers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "QuizAttemptId",
                table: "AttemptAnswers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswers_QuizAttemptId",
                table: "AttemptAnswers",
                column: "QuizAttemptId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_QuizAttempts_QuizAttemptId",
                table: "AttemptAnswers",
                column: "QuizAttemptId",
                principalTable: "QuizAttempts",
                principalColumn: "Id");
        }
    }
}
