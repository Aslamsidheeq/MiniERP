namespace MiniERP.Application.Abstractions.Authentication;

public interface IJwtTokenService
{
    string GenerateAccessToken(int userId, string email, string role);
}
