using MediatR;
using MiniERP.Application.Features.Auth.DTOs;

namespace MiniERP.Application.Features.Auth.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string Token) : IRequest<AuthResponseDto>;
