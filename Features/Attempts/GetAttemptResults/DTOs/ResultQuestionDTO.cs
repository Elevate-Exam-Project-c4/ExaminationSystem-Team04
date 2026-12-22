namespace exam_system.Features.Attempts.GetAttemptResults.DTOs;

public class ResultQuestionDTO
{

    public string QuestionText { get; set; }
    public string? Explanation { get; set; }



    public bool IsCorrect { get; set; }

    public List<ResultOptionDTO> resultOptions { get; set; } = [];

}
