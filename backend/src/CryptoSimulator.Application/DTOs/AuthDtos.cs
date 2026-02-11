namespace CryptoSimulator.Application.DTOs;

// Data Transfer Objects for authentication operations.

public record LoginRequest(string Email, string Password);

public record RegisterRequest(string Email, string Password, string DisplayName);

public record RefreshRequest(string RefreshToken);

public record AuthResponse(
    string AccessToken, 
    string RefreshToken, 
    DateTimeOffset ExpiresAt, 
    UserDto User);

public record UserDto(string Id, string Email, string DisplayName);
