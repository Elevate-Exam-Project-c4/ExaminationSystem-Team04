using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_system.Migrations
{
    public partial class AlignQuizQuestionMembership : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey("FK_QuizQuestion_Quizzes_QuizId1", "QuizQuestion");
            migrationBuilder.DropForeignKey("FK_QuizQuestion_Questions_QuestionId", "QuizQuestion");
            migrationBuilder.DropIndex("IX_QuizQuestion_QuizId1", "QuizQuestion");
            migrationBuilder.DropColumn("QuizId1", "QuizQuestion");
            migrationBuilder.AddForeignKey(
                name: "FK_QuizQuestion_Questions_QuestionId", table: "QuizQuestion",
                column: "QuestionId", principalTable: "Questions", principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddCheckConstraint("CK_QuizQuestion_OrderIndex", "QuizQuestion", "[OrderIndex] >= 0");
            migrationBuilder.CreateIndex("IX_QuizQuestion_QuizId_QuestionId", "QuizQuestion",
                new[] { "QuizId", "QuestionId" }, unique: true);
            migrationBuilder.CreateIndex("IX_QuizQuestion_QuizId_OrderIndex", "QuizQuestion",
                new[] { "QuizId", "OrderIndex" }, unique: true, filter: "[IsDeleted] = 0");
            migrationBuilder.CreateIndex("IX_QuizQuestion_QuestionId_IsDeleted", "QuizQuestion",
                new[] { "QuestionId", "IsDeleted" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex("IX_QuizQuestion_QuestionId_IsDeleted", "QuizQuestion");
            migrationBuilder.DropIndex("IX_QuizQuestion_QuizId_OrderIndex", "QuizQuestion");
            migrationBuilder.DropIndex("IX_QuizQuestion_QuizId_QuestionId", "QuizQuestion");
            migrationBuilder.DropCheckConstraint("CK_QuizQuestion_OrderIndex", "QuizQuestion");
            migrationBuilder.DropForeignKey("FK_QuizQuestion_Questions_QuestionId", "QuizQuestion");
            migrationBuilder.AddColumn<Guid>(name: "QuizId1", table: "QuizQuestion",
                type: "uniqueidentifier", nullable: true);
            migrationBuilder.Sql("UPDATE [QuizQuestion] SET [QuizId1] = [QuizId]");
            migrationBuilder.AlterColumn<Guid>(name: "QuizId1", table: "QuizQuestion",
                type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid),
                oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.CreateIndex("IX_QuizQuestion_QuizId1", "QuizQuestion", "QuizId1");
            migrationBuilder.AddForeignKey(
                name: "FK_QuizQuestion_Questions_QuestionId", table: "QuizQuestion",
                column: "QuestionId", principalTable: "Questions", principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
            migrationBuilder.AddForeignKey(
                name: "FK_QuizQuestion_Quizzes_QuizId1", table: "QuizQuestion",
                column: "QuizId1", principalTable: "Quizzes", principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
