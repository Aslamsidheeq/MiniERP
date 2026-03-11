using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.API.Models.Auth;
using MiniERP.Application.Common.Models;
using MiniERP.Application.Features.Auth.Commands.Login;
using MiniERP.Application.Features.Auth.Commands.RefreshToken;
using MiniERP.Application.Features.Auth.Commands.Register;
using MiniERP.Application.Features.Auth.Commands.RevokeToken;

namespace MiniERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RegisterCommand(request.FullName, request.Email, request.Password), cancellationToken);
        return Ok(ApiResponse<object>.Ok(result, "Registration successful."));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LoginCommand(request.Email, request.Password), cancellationToken);
        return Ok(ApiResponse<object>.Ok(result, "Login successful."));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RefreshTokenCommand(request.RefreshToken), cancellationToken);
        return Ok(ApiResponse<object>.Ok(result, "Token refreshed."));
    }

    [Authorize]
    [HttpPost("revoke")]
    public async Task<IActionResult> Revoke([FromBody] RevokeTokenRequest request, CancellationToken cancellationToken)
    {
        await mediator.Send(new RevokeTokenCommand(request.RefreshToken), cancellationToken);
        return Ok(ApiResponse<string>.Ok(null, "Token revoked."));
    }
}
