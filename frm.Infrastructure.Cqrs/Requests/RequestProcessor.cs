using System.Diagnostics.CodeAnalysis;
using Buseon.Infrastructure.Abstractions;

namespace frm.Infrastructure.Cqrs.Requests;

[ExcludeFromCodeCoverage]
public class RequestProcessor : IRequestProcessor
{
    private readonly IMyMediator _mediator;

    public RequestProcessor(IMyMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<TResponse> Process<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken = default)
        where TRequest : IMyRequest<TResponse>
    {
        return _mediator.SendAsync(request, cancellationToken);
    }
}
