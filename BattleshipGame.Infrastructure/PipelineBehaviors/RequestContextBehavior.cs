using BattleshipGame.Infrastructure.RequestsContext;
using Buseon.Infrastructure.Abstractions;

namespace BattleshipGame.Infrastructure.PipelineBehaviors;

/// <summary>
/// Pipeline Behavior to Enrich Commands
/// </summary>
public class RequestContextBehavior<TRequest, TResponse> : IMyPipelineBehavior<TRequest, TResponse>
    where TRequest : class
{
    private readonly IRequestContextBundle _contextBundle;

    public RequestContextBehavior(IRequestContextBundle contextBundle)
    {
        _contextBundle = contextBundle;
    }

    public async Task<TResponse> HandleAsync(TRequest request, MyRequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is IMyRequestContextProperties baseCommand)
        {
            baseCommand.ClientApplication = _contextBundle.ClientApplication;
            baseCommand.IpAddress = _contextBundle.IpAddress;
            baseCommand.UserEmail = _contextBundle.UserEmail;

            baseCommand.IdempotencyKey = _contextBundle.IdempotencyKey;
            baseCommand.CorrelationKey = _contextBundle.CorrelationKey;
            baseCommand.SagaProcessKey = _contextBundle.SagaProcessKey;
        }

        return await next();
    }
}
