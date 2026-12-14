using BattleshipGame.WebApi.Contracts.v1.Responses;
using Buseon.Infrastructure.Abstractions;

namespace BattleshipGame.WebApi.Contracts.v1.Requests.InitGame;

public interface IInitGameRequestHandler : IMyRequestHandler<InitGameRequest, NewGameInfoResponse>
{
    
}
