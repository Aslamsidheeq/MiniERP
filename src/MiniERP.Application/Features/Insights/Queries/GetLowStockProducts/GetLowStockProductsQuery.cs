using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Insights.Queries.GetLowStockProducts;

public sealed record GetLowStockProductsQuery(decimal Threshold = 10m) : IRequest<List<LowStockProductResult>>;

public sealed class LowStockProductResult
{
    public int ProductId { get; set; }
    public decimal CurrentStock { get; set; }
}

public sealed class GetLowStockProductsQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetLowStockProductsQuery, List<LowStockProductResult>>
{
    public Task<List<LowStockProductResult>> Handle(GetLowStockProductsQuery request, CancellationToken cancellationToken)
    {
        return dbContext.StockLedgers
            .GroupBy(x => x.ProductId)
            .Select(x => new LowStockProductResult
            {
                ProductId = x.Key,
                CurrentStock = x.Sum(s => s.QuantityIn - s.QuantityOut)
            })
            .Where(x => x.CurrentStock <= request.Threshold)
            .OrderBy(x => x.CurrentStock)
            .ToListAsync(cancellationToken);
    }
}
