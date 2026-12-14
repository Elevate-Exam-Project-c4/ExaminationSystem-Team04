using exam_system.Common.Enums;

namespace exam_system.Features.Analytics.AdminGetAttemptDetail.ViewModels
{
    public class ToGetAdminAttemptViewModel
    {

       public Guid? QuizId { get; set; }
        public Guid? StudentId { get; set; }
        public QuizAttemptStatus? QuizAttemptStatus { get; set; }
        public SortDirection SortDirection { get; set; } = SortDirection.Descending;
            public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}

