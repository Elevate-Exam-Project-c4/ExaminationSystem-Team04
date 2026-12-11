using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_system.Migrations
{
    /// <inheritdoc />
    public partial class AddProperyReleasedAtInQuizAttempt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Stage the column as nullable so existing attempts are never
            // initialized with DateTime.MinValue (which releases reviews early).
            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewReleaseAt",
                table: "QuizAttempts",
                type: "datetime2",
                nullable: true);

            // Preserve the previous release policy for legacy attempts using
            // the quiz end date and duration. The attempt's stored timing
            // provides a consistency check; inconsistent records fail closed.
            migrationBuilder.Sql("""
                DECLARE @UnknownRelease datetime2(7) =
                    CONVERT(datetime2(7), '9999-12-31T23:59:59.9999999');

                UPDATE a
                SET [ReviewReleaseAt] =
                    CASE
                        WHEN q.[Id] IS NOT NULL
                            AND q.[DurationMintues] > 0
                            AND q.[EndDate] > a.[AttemptStartDate]
                            AND a.[AttemptDeadline] > a.[AttemptStartDate]
                            AND DATEDIFF_BIG(MINUTE, a.[AttemptStartDate], a.[AttemptDeadline])
                                = q.[DurationMintues]
                            AND q.[DurationMintues] <=
                                DATEDIFF_BIG(MINUTE, q.[EndDate], @UnknownRelease)
                        THEN DATEADD(MINUTE, q.[DurationMintues], q.[EndDate])
                        ELSE @UnknownRelease
                    END
                FROM [QuizAttempts] AS a
                LEFT JOIN [Quizzes] AS q ON q.[Id] = a.[QuizId];

                -- A legacy timestamp cannot be considered valid if it is
                -- earlier than any stored personal deadline for that quiz.
                -- Hold review release until the inconsistent history is reconciled.
                UPDATE a
                SET [ReviewReleaseAt] = @UnknownRelease
                FROM [QuizAttempts] AS a
                WHERE a.[ReviewReleaseAt] < a.[AttemptDeadline]
                   OR EXISTS (
                       SELECT 1
                       FROM [QuizAttempts] AS otherAttempt
                       WHERE otherAttempt.[QuizId] = a.[QuizId]
                         AND (otherAttempt.[ReviewReleaseAt] = @UnknownRelease
                              OR otherAttempt.[AttemptDeadline] > a.[ReviewReleaseAt])
                   );
                """);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReviewReleaseAt",
                table: "QuizAttempts",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReviewReleaseAt",
                table: "QuizAttempts");
        }
    }
}
