using MediatR;
using ConsignadoPrivado.Identity.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace ConsignadoPrivado.Identity.Application.AuthenticateUser;

public class AuthenticateUserHandler : IRequestHandler<AuthenticateUserCommand, AuthenticateUserResult>
{
    private readonly IUserRepository _repository;
    private readonly ILogger<AuthenticateUserHandler> _logger;

    public AuthenticateUserHandler(IUserRepository repository, ILogger<AuthenticateUserHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<AuthenticateUserResult> Handle(AuthenticateUserCommand command, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByEmailAsync(command.Email, cancellationToken);
        if (user == null)
            throw new UnauthorizedAccessException("Credenciais inválidas");

        if (user.IsLocked())
            throw new UnauthorizedAccessException("Conta bloqueada temporariamente. Tente novamente mais tarde.");

        if (!user.IsActive())
            throw new UnauthorizedAccessException("Conta inativa ou bloqueada");

        var passwordHash = HashPassword(command.Password);
        if (user.PasswordHash != passwordHash)
        {
            user.RecordFailedLogin();
            await _repository.UpdateAsync(user, cancellationToken);
            throw new UnauthorizedAccessException("Credenciais inválidas");
        }

        user.RecordSuccessfulLogin();
        var refreshToken = Guid.NewGuid().ToString("N");
        user.SetRefreshToken(refreshToken, DateTime.UtcNow.AddDays(7));
        await _repository.UpdateAsync(user, cancellationToken);

        _logger.LogInformation("UserAuthenticated: {UserId}, Email: {Email}", user.Id, user.Email);

        return new AuthenticateUserResult
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            AccessToken = GenerateAccessToken(user.Id, user.Email, user.Role.ToString()),
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };
    }

    private static string HashPassword(string password)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private static string GenerateAccessToken(Guid userId, string email, string role)
    {
        var payload = $"{userId}|{email}|{role}|{DateTime.UtcNow.AddHours(1):O}";
        var bytes = System.Text.Encoding.UTF8.GetBytes(payload);
        return Convert.ToBase64String(bytes);
    }
}
