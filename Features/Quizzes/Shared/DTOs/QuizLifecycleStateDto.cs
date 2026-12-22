using exam_system.Common.Enums;

namespace exam_system.Features.Quizzes.Shared.DTOs;

public sealed record QuizLifecycleStateDto(QuizStatus Status, bool HasInProgressAttempts);
