using exam_system.Features.Shared;
using FluentValidation;
using MediatR;

namespace exam_system.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>
        : IPipelineBehavior<TRequest, TResponse>
            where TRequest : notnull, IRequest<TResponse>
    {
            private readonly IEnumerable<IValidator<TRequest>> _validators;

            public ValidationBehavior(
                IEnumerable<IValidator<TRequest>> validators)
            {
                _validators = validators;
            }

            public async Task<TResponse> Handle(
                TRequest request,
                RequestHandlerDelegate<TResponse> next,
                CancellationToken cancellationToken)
            {
                if (!_validators.Any())
                    return await next();

                var context = new ValidationContext<TRequest>(request);

                var validationResults = await Task.WhenAll(
                    _validators.Select(v =>
                        v.ValidateAsync(context, cancellationToken)));

                var failures = validationResults
                    .SelectMany(result => result.Errors)
                    .Where(error => error != null)
                    .ToList();

                if (failures.Any())
                {
                    var errors = failures
                        .GroupBy(f => f.PropertyName)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Select(f => f.ErrorMessage).ToArray()
                        );

                    var responseType = typeof(TResponse);

                    if (responseType.IsGenericType &&
                        responseType.GetGenericTypeDefinition() == typeof(RequestResponse<>))
                    {
                        var failMethod = responseType.GetMethod(
                            "Fail",
                            new[] { typeof(int), typeof(IDictionary<string, string[]>) });

                        return (TResponse)failMethod!.Invoke(
                            null, new object?[] { 400, errors })!;
                    }

                    if (responseType == typeof(RequestResponse))
                    {
                        return (TResponse)(object)RequestResponse.Fail(400, errors);
                    }

                    throw new ValidationException(failures);
                }

                return await next();
            }
        }
    }



