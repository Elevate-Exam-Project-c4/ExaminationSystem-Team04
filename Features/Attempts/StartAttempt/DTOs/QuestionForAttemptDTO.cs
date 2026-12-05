namespace exam_system.Features.Attempts.StartAttempt.DTOs
{
    public class QuestionForAttemptDTO
    {
        public QuestionForAttemptDTO(Guid questionId, string text, string? explaination, int orderIndex, object value)
        {
            QuestionId = questionId;
            Text = text;
            Explaination = explaination;
            OrderIndex = orderIndex;
            Value = value;
        }

        public  Guid QuestionId { get; set; }
   public string QuestionText { get; set; } = string.Empty;
   public string? Explanation { get; set; }
    public int OrderIndex {  get; set; }
        public List<OptionForAttemptDTO> Options { get; set; } = [];
        public string Text { get; }
        public string? Explaination { get; }
        public object Value { get; }
    }
}
