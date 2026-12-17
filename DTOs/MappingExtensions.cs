using Game.DTOs.Game;
using Game.DTOs.Move;
using Game.DTOs.User;
using Game.Models;

using UserModel = Game.Models.User;
using MoveModel = Game.Models.Move;

namespace Game.DTOs;

public static class MappingExtensions
{
    public static UserDto ToDto(this UserModel u) =>
        new(u.Id, u.Username, u.Email, u.Wins, u.Losses, u.Draws);

    public static GameDto ToDto(this Games g) =>
        new(g.Id,
            g.PlayerXId,
            g.PlayerOId,
            g.PlayerX?.Username ?? "Игрок X",
            g.PlayerO?.Username,          
            g.Board,
            g.CurrentTurn,
            g.Status,
            g.WinnerId,
            g.CreatedAt,
            g.FinishedAt);

    public static MoveResponseDto ToDto(this MoveModel m) =>
        new(m.Id, m.GameId, m.PlayerId, m.Position, m.Symbol, m.CreatedAt);
}