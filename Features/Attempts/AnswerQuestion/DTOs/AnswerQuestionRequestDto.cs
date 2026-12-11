namespace exam_system.Features.Attempts.AnswerQuestion.DTOs;


public class AnswerQuestionRequestDto
{
    public Guid QuestionId { get; set; }

    public Guid? SelectedOptionId { get; set; }

    public int NavigationRevision { get; set; }

    public int AnswerRevision { get; set; }
}
a