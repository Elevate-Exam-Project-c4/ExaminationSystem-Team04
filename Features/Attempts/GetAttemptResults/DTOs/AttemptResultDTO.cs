namespace exam_system.Features.Attempts.GetAttemptResults.DTOs;

public class AttemptResultDTO
{

     public decimal Score { get; set; }
    public bool  IsSuccess{ get; set; }
   

    public decimal? BestScore { get; set; }

    public DateTime ReviewReleaseAt { get; set; }

    public List<ResultQuestionDTO> resultQuestions { get; set; } = [];

}
