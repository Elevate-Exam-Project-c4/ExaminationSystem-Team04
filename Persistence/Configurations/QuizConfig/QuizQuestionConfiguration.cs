using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.QuizConfig;

public sealed class QuizQuestionConfiguration : IEntityTypeConfiguration<QuizQuestion>
{
    public void Configure(EntityTypeBuilder<QuizQuestion> builder)
    {
        // Retain the existing table and entity key for compatibility with master.
        builder.ToTable("QuizQuestion", table => table.HasCheckConstraint(
            "CK_QuizQuestion_OrderIndex", "[OrderIndex] >= 0"));
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Quiz).WithMany(x => x.QuizQuestions)
            .HasForeignKey(x => x.QuizId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Question).WithMany(x => x.QuizQuestions)
            .HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.QuestionId);
        builder.HasIndex(x => x.QuizId);
        builder.HasIndex(x => new { x.QuizId, x.QuestionId }).IsUnique();
        builder.HasIndex(x => new { x.QuizId, x.OrderIndex })
            .IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(x => new { x.QuestionId, x.IsDeleted });
    }
}
