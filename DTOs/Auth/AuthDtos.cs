namespace Game.DTOs.Auth;

public record RegisterDto(string Username, string Email, string Password);
public record LoginDto(string EmailOrUsername, string Password);
public record TokenPairDto(string AccessToken, string RefreshToken);
public record RefreshDto(string RefreshToken);