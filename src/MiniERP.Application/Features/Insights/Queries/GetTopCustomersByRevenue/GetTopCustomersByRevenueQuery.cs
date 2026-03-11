using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Insights.Queries.GetTopCustomersByRevenue;

public sealed record GetTopCustomersByRevenueQuery(int Take = 5) : IRequest<List<TopCustomersByRevenueResult>>;

public sealed class TopCustomersByRevenueResult
{
    public int CustomerId { get; set; }
    public decimal Revenue { get; set; }
}

public sealed class GetTopCustomersByRevenueQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetTopCustomersByRevenueQuery, List<TopCustomersByRevenueResult>>
{
    public Task<List<TopCustomersByRevenueResult>> Handle(GetTopCustomersByRevenueQuery request, CancellationToken cancellationToken)
    {
        return dbContext.Sales
            .GroupBy(x => x.CustomerId)
            .Select(x => new TopCustomersByRevenueResult { CustomerId = x.Key, Revenue = x.Sum(s => s.TotalAmount) })
            .OrderByDescending(x => x.Revenue)
            .Take(request.Take)
            .ToListAsync(cancellationToken);
    }
}
