
namespace exam_system.Features.Attempts.StartAttempt.DTOs
{
    public class QuestionForAttemptDTO
    {
        public Guid QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string? Explanation { get; set; }
        public int OrderIndex { get; set; }
        public List<OptionForAttemptDTO> Options { get; set; }

        public QuestionForAttemptDTO(
            Guid questionId,
            string questionText,
            string? explanation,
            int orderIndex,
            List<OptionForAttemptDTO> options)
        {
            QuestionId = questionId;
            QuestionText = questionText;
            Explanation = explanation;
            OrderIndex = orderIndex;
            Options = options;
        }
    }
}
