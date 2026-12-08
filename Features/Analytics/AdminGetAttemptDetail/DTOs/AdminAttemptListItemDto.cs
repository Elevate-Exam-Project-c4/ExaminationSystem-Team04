using exam_system.Common.Enums;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Features.Analytics.AdminGetAttemptDetail.DTOs;

public record AdminAttemptListItemDto(
    Guid AttemptId,
    Guid QuizId,
    string QuizTitle,          //  QuizTitleSnapShot
    Guid StudentId,
    string StudentName,
    DateTime AttemptStartDate,
    DateTime? SubmittedAt,
    decimal? Score,            // null => InProgress
    QuizAttemptStatus Status,
    bool? IsPassed);           // null =/ InProgress