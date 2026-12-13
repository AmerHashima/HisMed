using System.ComponentModel.DataAnnotations;
using FluentValidation;
using HIS.Contracts;
using HIS.Contracts.Localization;

namespace HIS.Infrastructure.Common.Web;

/// <summary>
/// Validates a minimal endpoint's body with its data annotations and FluentValidation validators, and returns
/// the same 400 envelope that MVC model validation produces for controllers.
/// </summary>
internal sealed class ValidationEndpointFilter<TRequest> : IEndpointFilter
    where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;

        if (context.Arguments.OfType<TRequest>().FirstOrDefault() is { } request)
        {
            var annotationResults = new List<ValidationResult>();
            Validator.TryValidateObject(request, new ValidationContext(request), annotationResults, validateAllProperties: true);
            var failures = annotationResults
                .SelectMany(result => result.MemberNames.DefaultIfEmpty(string.Empty), (result, member) => (Member: member, Message: result.ErrorMessage ?? string.Empty))
                .ToList();

            foreach (var validator in http.RequestServices.GetServices<IValidator<TRequest>>())
            {
                var result = await validator.ValidateAsync(request, http.RequestAborted);
                failures.AddRange(result.Errors.Select(error => (error.PropertyName, error.ErrorMessage)));
            }

            var errors = failures
                .GroupBy(failure => failure.Member, failure => failure.Message)
                .ToDictionary(group => group.Key, group => group.Distinct().ToArray());

            if (errors.Count != 0)
            {
                var localizer = http.RequestServices.GetRequiredService<IApiLocalizer>();
                return Results.BadRequest(
                    ApiResponse.Fail(localizer["ValidationFailed"], errors) with { TraceId = http.TraceIdentifier });
            }
        }

        return await next(context);
    }
}

public static class ValidationEndpointFilterExtensions
{
    public static RouteHandlerBuilder ValidateBody<TRequest>(this RouteHandlerBuilder builder)
        where TRequest : class =>
        builder.AddEndpointFilter(new ValidationEndpointFilter<TRequest>());
}
