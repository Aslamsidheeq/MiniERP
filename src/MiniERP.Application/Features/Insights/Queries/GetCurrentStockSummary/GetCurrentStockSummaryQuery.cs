using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Insights.Queries.GetCurrentStockSummary;

public sealed record GetCurrentStockSummaryQuery : IRequest<List<CurrentStockSummaryResult>>;

public sealed class CurrentStockSummaryResult
{
    public int ProductId { get; set; }
    public decimal CurrentStock { get; set; }
}

public sealed class GetCurrentStockSummaryQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetCurrentStockSummaryQuery, List<CurrentStockSummaryResult>>
{
    public Task<List<CurrentStockSummaryResult>> Handle(GetCurrentStockSummaryQuery request, CancellationToken cancellationToken)
    {
        return dbContext.StockLedgers
            .GroupBy(x => x.ProductId)
            .Select(x => new CurrentStockSummaryResult
            {
                ProductId = x.Key, // key is the value used for grouping and s is the each stockLegers row
                CurrentStock = x.Sum(s => s.QuantityIn - s.QuantityOut)
            })
            .OrderBy(x => x.ProductId)
            .ToListAsync(cancellationToken);
    }
}
