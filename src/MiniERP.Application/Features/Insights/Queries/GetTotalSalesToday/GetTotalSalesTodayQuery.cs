using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Insights.Queries.GetTotalSalesToday;

public sealed record GetTotalSalesTodayQuery : IRequest<decimal>;

public sealed class GetTotalSalesTodayQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetTotalSalesTodayQuery, decimal>
{
    public async Task<decimal> Handle(GetTotalSalesTodayQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        return await dbContext.Sales
            .Where(x => x.SaleDateUtc >= today)
            .SumAsync(x => (decimal?)x.TotalAmount, cancellationToken) ?? 0m;
    }
}
