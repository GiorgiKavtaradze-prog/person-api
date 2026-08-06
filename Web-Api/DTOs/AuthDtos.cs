namespace WebApi.DTOs;

public sealed record LoginDto
{
    public required string Username { get; init; }
    public required string Password { get; init; }
}

public sealed record AuthResponseDto
{
    public required string Token { get; init; }
    public required string Username { get; init; }
    public required string Role { get; init; }
    public required DateTime ExpiresAt { get; init; }
}