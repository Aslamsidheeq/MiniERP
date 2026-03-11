using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Insights.Queries.GetRevenueByDateRange;

public sealed record GetRevenueByDateRangeQuery(DateTime FromUtc, DateTime ToUtc) : IRequest<List<RevenueByDateResult>>;

public sealed class RevenueByDateResult
{
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
}

public sealed class GetRevenueByDateRangeQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetRevenueByDateRangeQuery, List<RevenueByDateResult>>
{
    public Task<List<RevenueByDateResult>> Handle(GetRevenueByDateRangeQuery request, CancellationToken cancellationToken)
    {
        return dbContext.Sales
            .Where(x => x.SaleDateUtc >= request.FromUtc && x.SaleDateUtc <= request.ToUtc)
            .GroupBy(x => x.SaleDateUtc.Date)
            .Select(x => new RevenueByDateResult { Date = x.Key, Revenue = x.Sum(s => s.TotalAmount) })
            .OrderBy(x => x.Date)
            .ToListAsync(cancellationToken);
    }
}
