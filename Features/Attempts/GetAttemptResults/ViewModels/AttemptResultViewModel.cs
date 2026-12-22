namespace exam_system.Features.Attempts.GetAttemptResults.ViewModels;

public class AttemptResultViewModel
{
    public decimal Score { get; set; }
    public decimal? BestScore { get; set; }
    public bool IsSuccess { get; set; }
    public DateTime ReviewReleaseAt { get; set; }
    
    public List<ResultQuestionViewModel> Questions { get; set; } = new();
}
