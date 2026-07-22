namespace Application.DTOs;

public record RegisterDto(string Username, string Email, string Password);
public record LoginDto(string Username, string Password);
public record TokenDto(string AccessToken, string RefreshToken);
public record RefreshTokenDto(string AccessToken, string RefreshToken);
