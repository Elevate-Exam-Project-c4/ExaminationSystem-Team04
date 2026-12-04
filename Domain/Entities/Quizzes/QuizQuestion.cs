using exam_system.Common.Interfaces;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Questions;

namespace exam_system.Domain.Entities.Quizzes
{
    public class QuizQuestion : ISoftDeletable
    {
        public int OrderIndex { get; set; }
        public Question Question { get; set; } = null!;
        public Quiz Quiz { get; set; } = null!;
        public Guid QuestionId {get;set;}
        public Guid QuizId { get;set;}

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
