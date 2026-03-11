namespace MiniERP.Application.Abstractions.Authentication;

public interface IRefreshTokenService
{
    string GenerateRefreshToken();
}
