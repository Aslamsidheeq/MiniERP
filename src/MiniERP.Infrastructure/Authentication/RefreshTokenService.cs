using System.Security.Cryptography;
using MiniERP.Application.Abstractions.Authentication;

namespace MiniERP.Infrastructure.Authentication;

public sealed class RefreshTokenService : IRefreshTokenService
{
    public string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }
}
