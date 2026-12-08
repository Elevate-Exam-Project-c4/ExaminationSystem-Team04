using exam_system.Common.Enums;

namespace exam_system.Features.Analytics.AdminGetAttemptDetail.ViewModels;

public class AdminAttemptListItemViewModel
{

   public Guid AttemptId { get; set; }
  public Guid QuizId { get; set; }
   public string QuizTitle { get; set; }         //  QuizTitleSnapShot
   public Guid StudentId { get; set; }
    public string StudentName { get; set; }
    public DateTime AttemptStartDate { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public decimal? Score { get; set; }            // null => InProgress
    public QuizAttemptStatus Status { get; set; }
    public bool? IsPassed{ get; set; }
}
