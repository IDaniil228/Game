namespace Game.DTOs.User;

public record UserDto(Guid Id, string Username, string Email, int Wins, int Losses, int Draws);
public record UpdateUserDto(string? Username, string? Email);