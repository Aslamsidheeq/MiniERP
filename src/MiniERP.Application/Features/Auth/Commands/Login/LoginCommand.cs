using MediatR;
using MiniERP.Application.Features.Auth.DTOs;

namespace MiniERP.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;
