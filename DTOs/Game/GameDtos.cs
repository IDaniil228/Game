using Game.Models;

namespace Game.DTOs.Game;

public record CreateGameDto();
public record GameDto(
    Guid Id,
    Guid PlayerXId,
    Guid? PlayerOId,
    string PlayerXName,  
    string? PlayerOName, 
    string Board,
    PlayerSymbol CurrentTurn,
    GameStatus Status,
    Guid? WinnerId,
    DateTime CreatedAt,
    DateTime? FinishedAt);

public record MoveDto(int Position);