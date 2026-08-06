using WebApi.DTOs;

namespace WebApi.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto login, CancellationToken cancellationToken);
}