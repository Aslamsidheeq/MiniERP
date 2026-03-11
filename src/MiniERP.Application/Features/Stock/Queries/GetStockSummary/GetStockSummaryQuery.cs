using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Stock.Queries.GetStockSummary;

public sealed record GetStockSummaryQuery : IRequest<List<StockSummaryResult>>;

public sealed class StockSummaryResult
{
    public int ProductId { get; set; }
    public decimal Stock { get; set; }
}

public sealed class GetStockSummaryQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetStockSummaryQuery, List<StockSummaryResult>>
{
    public Task<List<StockSummaryResult>> Handle(GetStockSummaryQuery request, CancellationToken cancellationToken)
    {
        return dbContext.StockLedgers
            .GroupBy(x => x.ProductId)
            .Select(g => new StockSummaryResult
            {
                ProductId = g.Key,
                Stock = g.Sum(x => x.QuantityIn - x.QuantityOut)
            })
            .OrderBy(x => x.ProductId)
            .ToListAsync(cancellationToken);
    }
}
