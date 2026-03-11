using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Authentication;
using MiniERP.Application.Abstractions.Persistence;
using MiniERP.Application.Features.Auth.DTOs;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Auth.Commands.RefreshToken;

public sealed class RefreshTokenCommandHandler(
    IApplicationDbContext dbContext,
    IJwtTokenService jwtTokenService,
    IRefreshTokenService refreshTokenService) : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var existingToken = await dbContext.RefreshTokens
            .Include(x => x.User)
            .ThenInclude(x => x!.Role)
            .SingleOrDefaultAsync(x => x.Token == request.Token, cancellationToken);

        if (existingToken is null || existingToken.IsRevoked || existingToken.ExpiresAtUtc <= DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        existingToken.IsRevoked = true;
        existingToken.RevokedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return await IssueTokensAsync(existingToken.User!, cancellationToken);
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
