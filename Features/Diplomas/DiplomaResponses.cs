using exam_system.Features.Shared;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas;

internal static class DiplomaResponses
{
    public static RequestResponse<T> Invalid<T>(ValidationResult validation)
    {
        return RequestResponse<T>.Failure(ErrorCode.ValidationError,
            validation.Errors.GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
    }

    public static int Status(ErrorCode code)
    {
        switch (code)
        {
            case ErrorCode.ValidationError:
                return StatusCodes.Status400BadRequest;
            case ErrorCode.DiplomaNotFound:
                return StatusCodes.Status404NotFound;
            case ErrorCode.DiplomaHasActiveEnrollments:
            case ErrorCode.AlreadyEnrolled:
                return StatusCodes.Status409Conflict;
            default:
                return StatusCodes.Status500InternalServerError;
        }
    }

    public static EndpointResponse<T> Endpoint<T>(RequestResponse<T> result, int successStatus = 200)
    {
        return new EndpointResponse<T>
        {
            Success = result.IsSuccess,
            StatusCode = result.IsSuccess ? successStatus : Status(result.ErrorCode),
            Data = result.Data,
            ErrorCode = result.ErrorCode,
            Errors = result.Errors
        };
    }

    public static ObjectResult Failure<T>(ControllerBase controller, RequestResponse<T> result)
    {
        var body = Endpoint(result);
        return controller.StatusCode(body.StatusCode, body);
    }
}
