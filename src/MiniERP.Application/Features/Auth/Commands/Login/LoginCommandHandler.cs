using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Authentication;
using MiniERP.Application.Abstractions.Persistence;
using MiniERP.Application.Features.Auth.DTOs;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler(
    IApplicationDbContext dbContext,
    IJwtTokenService jwtTokenService,
    IRefreshTokenService refreshTokenService,
    IPasswordHasher passwordHasher) : IRequestHandler<LoginCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .Include(x => x.Role)
            .SingleOrDefaultAsync(x => x.Email == request.Email, cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return await IssueTokensAsync(user, cancellationToken);
    }

    private async Task<AuthResponseDto> IssueTokensAsync(User user, CancellationToken cancellationToken)
    {
        const int accessTokenExpiryMinutes = 15;
        const int refreshTokenExpiryDays = 7;

        var accessToken = jwtTokenService.GenerateAccessToken(user.Id, user.Email, user.Role?.Name ?? "User");
        var refreshTokenValue = refreshTokenService.GenerateRefreshToken();
        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(refreshTokenExpiryDays);

        dbContext.RefreshTokens.Add(new MiniERP.Domain.Entities.RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAtUtc = refreshTokenExpiresAt,
            CreatedAtUtc = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = DateTime.UtcNow.AddMinutes(accessTokenExpiryMinutes),
            RefreshToken = refreshTokenValue,
            RefreshTokenExpiresAtUtc = refreshTokenExpiresAt
        };
    }
}
