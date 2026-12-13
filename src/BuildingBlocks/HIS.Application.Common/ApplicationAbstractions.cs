using FluentValidation;
using HIS.SharedKernel;
using MediatR;

namespace HIS.Application.Common;

public interface ICommand : IRequest<Result>;
public interface ICommand<T> : IRequest<Result<T>>;
public interface IQuery<T> : IRequest<Result<T>>;

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var applicableValidators = validators as IValidator<TRequest>[] ?? validators.ToArray();
        if (applicableValidators.Length == 0)
            return await next(cancellationToken);

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(
            applicableValidators.Select(validator => validator.ValidateAsync(context, cancellationToken)));
        var failures = results.SelectMany(result => result.Errors).Where(failure => failure is not null).ToArray();

        if (failures.Length != 0)
            throw new Exceptions.ValidationException(failures);

        return await next(cancellationToken);
    }
}
