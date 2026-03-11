using MediatR;
using MiniERP.Application.Features.Auth.DTOs;

namespace MiniERP.Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(string FullName, string Email, string Password) : IRequest<AuthResponseDto>;
