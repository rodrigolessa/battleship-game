using Buseon.Infrastructure.Exceptions;
using FluentValidation;
using frm.Infrastructure.Cqrs.Commands;
using frm.Infrastructure.Cqrs.Queries;
using Buseon.Infrastructure.Abstractions;

namespace BattleshipGame.Infrastructure.PipelineBehaviors;

public class RequestValidationBehavior<TRequest, TResponse> : IMyPipelineBehavior<TRequest, TResponse>
    where TRequest : class, IMyRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public RequestValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> HandleAsync(TRequest request, MyRequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);
        // TODO: Replace WhenAll for another with a best performance
        var validationResults =
            await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
        var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null);

        if (!failures.Any()) return await next();

        throw request switch
        {
            IBaseCommand => new FrustratedCommandExecutionException(failures),
            IQuery<TResponse> => new FrustratedQueryExecutionException(failures),
            _ => new ValidationException(failures)
        };
    }
}
