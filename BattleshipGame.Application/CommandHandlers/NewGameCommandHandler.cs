using BattleshipGame.Application.Commands.NewGame;
using Buseon.Infrastructure.Abstractions;

namespace BattleshipGame.Application.CommandHandlers;

public sealed class NewGameCommandHandler : IMyRequestHandler<NewGameCommand, Unit>
{
    public Task<Unit> HandleAsync(NewGameCommand request, CancellationToken cancellationToken)
    {
        // await _gameCreationService.CreateAsync(request);
        throw new NotImplementedException();
    }
}
