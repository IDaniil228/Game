using Game.Models;

namespace Game.DTOs.Move;

public record MoveResponseDto(
    Guid Id,
    Guid GameId,
    Guid PlayerId,
    int Position,
    PlayerSymbol Symbol,
    DateTime CreatedAt);