using exam_system.Features.Diplomas.DTOs;
using exam_system.Features.Diplomas.ViewModels;

namespace exam_system.Features.Diplomas;

public static class DiplomaViewModelMapper
{
    public static DiplomaRequestDto ToDto(DiplomaRequestViewModel viewModel)
    {
        return new DiplomaRequestDto
        {
            Title = viewModel.Title,
            Description = viewModel.Description
        };
    }

    public static DiplomaViewModel ToViewModel(DiplomaDto dto)
    {
        return new DiplomaViewModel { Id = dto.Id, Title = dto.Title, Description = dto.Description };
    }

    public static StudentQuizViewModel ToViewModel(StudentQuizDto dto)
    {
        return new StudentQuizViewModel
        {
            Id = dto.Id, Title = dto.Title, Instructions = dto.Instructions,
            StartDate = dto.StartDate, EndDate = dto.EndDate, DurationMinutes = dto.DurationMinutes,
            PassScore = dto.PassScore, MaxAttempts = dto.MaxAttempts,
            TotalQuestionCount = dto.TotalQuestionCount, IsEnrolled = dto.IsEnrolled,
            BestFinalizedScore = dto.BestFinalizedScore, RemainingAttempts = dto.RemainingAttempts,
            Availability = dto.Availability, CanStart = dto.CanStart, CanResume = dto.CanResume,
            StartBlockedReason = dto.StartBlockedReason
        };
    }

    public static StudentDiplomaDetailViewModel ToViewModel(StudentDiplomaDetailDto dto)
    {
        return new StudentDiplomaDetailViewModel { Id = dto.Id, Title = dto.Title, Description = dto.Description,
            Quizzes = dto.Quizzes.Select(ToViewModel).ToList() };
    }
}
