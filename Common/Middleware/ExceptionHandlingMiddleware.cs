using exam_system.Features.Shared;
using FluentValidation;

namespace exam_system.Common.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next , ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                if (context.Response.HasStarted)
                    throw;

                var errors = ex.Errors
                             .GroupBy(error => error.PropertyName)
                             .ToDictionary
                             (
                                group => group.Key,
                                group => group.Select(error => error.ErrorMessage).ToArray()
                             );
                var responce = EndpointResponse.Fail(400, "Validation Failed.", errors);
                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                await context.Response.WriteAsJsonAsync(responce, context.RequestAborted);
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                    throw;

                _logger.LogError(
                    ex,
                    "An unexpected error occurred while processing the request."
                );

                var response = EndpointResponse.Fail(
                    500,
                    "An unexpected error occurred."
                );

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                await context.Response.WriteAsJsonAsync(
                    response,
                    context.RequestAborted
                );
            }
        }
    }
}
