namespace exam_system.Features.Attempts.StartAttempt.DTOs
{
    public class OptionForAttemptDTO
    {
        public OptionForAttemptDTO(Guid optionId, string text, bool isCorrect, int orderIndex)
        {
            OptionId = optionId;
            Text = text;
            IsCorrect = isCorrect;
            OrderIndex = orderIndex;
        }

        public Guid OptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
       public bool IsCorrect { get; set; }
       public  int OrderIndex { get; set; }
        public string Text { get; }
    }
}
