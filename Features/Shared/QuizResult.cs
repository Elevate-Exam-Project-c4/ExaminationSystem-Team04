using exam_system.Common.Enums;
using System.Runtime.CompilerServices;

namespace exam_system.Features.Shared
{
    public class QuizResult<TValue>
    {
        public QuizStatus Status { get; set; }
        public TValue? Value { get; set; }
        public string? Message { get; set; }
        public object? Details { get; set; }
        
        public static QuizResult<TValue> Ok(TValue value) => new QuizResult<TValue>
        {
            Status = QuizStatus.Ok,
            Value = value
        };
        public static QuizResult<TValue> NotFound(string message) => new QuizResult<TValue>
        {
            Status = QuizStatus.NotFound,
            Message = message
        };
        public static QuizResult<TValue> Conflict(string message , object? details = null) => new QuizResult<TValue>
        {
            Status = QuizStatus.Conflict,
            Message = message,
            Details = details
        };

        public static class QuizResultBuilder
        { 
        public static IResult ToHttp<TValue>(QuizResult<TValue> result , Func<TValue , string> valueToUrl)=>result.Status switch
        {
            QuizStatus.Ok => Results.Created(valueToUrl(result.Value!), result.Value),
            QuizStatus.NotFound => Results.NotFound(result.Message),
            QuizStatus.Conflict => Results.Conflict(new { message = result.Message, details = result.Details }),
            _ => Results.StatusCode(500)
        };

        }
    }
}
