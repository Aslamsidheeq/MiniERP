using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Auth.Commands.RevokeToken;

public sealed class RevokeTokenCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<RevokeTokenCommand, Unit>
{
    public async Task<Unit> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
    {
        var token = await dbContext.RefreshTokens
            .SingleOrDefaultAsync(x => x.Token == request.Token, cancellationToken);

        if (token is null)
        {
            throw new KeyNotFoundException("Refresh token not found.");
        }

        token.IsRevoked = true;
        token.RevokedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
