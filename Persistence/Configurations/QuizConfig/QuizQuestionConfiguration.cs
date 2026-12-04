using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.QuizConfig
{
    public class QuizQuestionConfiguration: IEntityTypeConfiguration<QuizQuestion>
        {
            public void Configure(EntityTypeBuilder<QuizQuestion> builder)
            {
                builder.ToTable("QuizQuestions", table =>
                {
                    table.HasCheckConstraint(
                        "CK_QuizQuestions_OrderIndex",
                        "[OrderIndex] >= 0"
                    );
                });

                // Composite Primary Key
                builder.HasKey(x => new { x.QuizId, x.QuestionId });

                builder.Property(x => x.OrderIndex)
                    .IsRequired();

                builder.Property(x => x.CreatedAt)
                    .IsRequired();

                builder.Property(x => x.UpdatedAt)
                    .IsRequired();

                builder.Property(x => x.IsDeleted)
                    .HasDefaultValue(false)
                    .IsRequired();

                builder.Property(x => x.DeletedAt)
                    .IsRequired(false);

                // Quiz - QuizQuestion
                builder.HasOne(x => x.Quiz)
                    .WithMany(x => x.QuizQuestions)
                    .HasForeignKey(x => x.QuizId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Question - QuizQuestion
                builder.HasOne(x => x.Question)
                    .WithMany(x => x.QuizQuestions)
                    .HasForeignKey(x => x.QuestionId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Unique active order inside each quiz
                builder.HasIndex(x => new { x.QuizId, x.OrderIndex })
                    .IsUnique()
                    .HasFilter("[IsDeleted] = 0");

                // Find active quiz links for a question
                builder.HasIndex(x => new { x.QuestionId, x.IsDeleted });
            }
        }
    }

