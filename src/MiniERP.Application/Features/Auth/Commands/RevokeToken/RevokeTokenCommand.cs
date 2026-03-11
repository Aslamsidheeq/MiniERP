using MediatR;

namespace MiniERP.Application.Features.Auth.Commands.RevokeToken;

public sealed record RevokeTokenCommand(string Token) : IRequest<Unit>;
