using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Authentication;
using MiniERP.Application.Abstractions.Persistence;
using MiniERP.Application.Features.Auth.DTOs;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandHandler(
    IApplicationDbContext dbContext,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IRefreshTokenService refreshTokenService) : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new InvalidOperationException("Full name, email and password are required.");
        }

        var exists = await dbContext.Users.AnyAsync(x => x.Email == request.Email, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        var userRole = await dbContext.Roles.FirstOrDefaultAsync(x => x.Name == "User", cancellationToken);
        if (userRole is null)
        {
            throw new InvalidOperationException("User role is not configured.");
        }

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = passwordHasher.Hash(request.Password),
            RoleId = userRole.Id,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "self"
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        const int accessTokenExpiryMinutes = 15;
        const int refreshTokenExpiryDays = 7;

        var accessToken = jwtTokenService.GenerateAccessToken(user.Id, user.Email, userRole.Name);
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
