namespace MiniERP.API.Models.Auth;

public sealed class RevokeTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}
