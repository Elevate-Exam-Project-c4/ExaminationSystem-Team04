namespace exam_system.Features.Attempts.AnswerQuestion.DTOs;

public class AnswerTargetDto
{
    public int OrderIndex { get; set; }
    public List<Guid> OptionIds { get; set; } = [];
}

