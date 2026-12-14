using exam_system.Common.Enums;
using exam_system.Features.Analytics.AdminGetAttemptDetail.DTOs;
using exam_system.Features.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace exam_system.Features.Analytics.AdminGetAttemptDetail.Queries;

public record AdminBrowseAttemptsQuery(
    Guid? QuizId, Guid? StudentId, QuizAttemptStatus? QuizAttemptStatus
    , SortDirection SortDirection = SortDirection.Descending, int PageIndex =1, int PageSize = 10)
    : IRequest<RequestResponse<PaginatedResult<AdminAttemptListItemDto>>>;

