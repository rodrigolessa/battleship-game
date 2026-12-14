using Buseon.Infrastructure.Abstractions;

namespace frm.Infrastructure.Cqrs.Queries;

public interface IQuery<out TResponse> : IMyRequest<TResponse>
{
    
}
