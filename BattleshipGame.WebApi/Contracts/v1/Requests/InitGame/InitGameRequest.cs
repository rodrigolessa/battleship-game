using BattleshipGame.WebApi.Contracts.v1.Responses;
using Buseon.Infrastructure.Abstractions;

namespace BattleshipGame.WebApi.Contracts.v1.Requests.InitGame;

public class InitGameRequest : MyBaseRequest<NewGameInfoResponse>
{
    public required string Player1 { get; set; }
    public required string Player2 { get; set; }
}
