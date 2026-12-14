using Buseon.Infrastructure.Abstractions;

namespace frm.Infrastructure.Cqrs.Requests;

public interface ICommandRequest<out TResponse> : IMyRequest<TResponse>
{
}
