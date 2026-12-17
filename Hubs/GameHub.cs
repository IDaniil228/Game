using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Game.DTOs.Game;
using Game.Services;

namespace Game.Hubs;

[Authorize] 
public class GameHub : Hub
{
    private readonly IGameService _games;

    public GameHub(IGameService games) => _games = games;

    private Guid UserId => Guid.Parse(Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<GameDto?> JoinGame(Guid gameId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, gameId.ToString());

        var joined = await _games.JoinAsync(gameId, UserId);

        var game = joined ?? await _games.GetAsync(gameId);

        if (joined != null)
        {
            await Clients.Group(gameId.ToString()).SendAsync("GameUpdated", joined);
        }

        return game;
    }

    public async Task MakeMove(Guid gameId, int position)
    {
        var (game, error) = await _games.MakeMoveAsync(gameId, UserId, position);

        if (error != null)
        {
            await Clients.Caller.SendAsync("Error", error);
            return;
        }

        await Clients.Group(gameId.ToString()).SendAsync("GameUpdated", game);
    }

    public async Task LeaveGame(Guid gameId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, gameId.ToString());
    }
}