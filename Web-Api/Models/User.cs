namespace WebApi.Models;

public sealed class User
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public required string Role { get; set; }
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
}