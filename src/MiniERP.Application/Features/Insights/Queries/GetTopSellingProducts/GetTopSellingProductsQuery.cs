using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Insights.Queries.GetTopSellingProducts;

public sealed record GetTopSellingProductsQuery(int Take = 5) : IRequest<List<TopSellingProductResult>>;

public sealed class TopSellingProductResult
{
    public int ProductId { get; set; }
    public decimal QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public sealed class GetTopSellingProductsQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetTopSellingProductsQuery, List<TopSellingProductResult>>
{
    public Task<List<TopSellingProductResult>> Handle(GetTopSellingProductsQuery request, CancellationToken cancellationToken)
    {
        return dbContext.SaleItems
            .GroupBy(x => x.ProductId)
            .Select(x => new TopSellingProductResult
            {
                ProductId = x.Key,
                QuantitySold = x.Sum(s => s.Quantity),
                Revenue = x.Sum(s => s.LineTotal)
            })
            .OrderByDescending(x => x.QuantitySold)
            .Take(request.Take)
            .ToListAsync(cancellationToken);
    }
}
