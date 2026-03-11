using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Insights.Queries.GetMonthlySalesTrend;

public sealed record GetMonthlySalesTrendQuery : IRequest<List<MonthlySalesTrendResult>>;

public sealed class MonthlySalesTrendResult
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Revenue { get; set; }
    public int Orders { get; set; }
}

public sealed class GetMonthlySalesTrendQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetMonthlySalesTrendQuery, List<MonthlySalesTrendResult>>
{
    public Task<List<MonthlySalesTrendResult>> Handle(GetMonthlySalesTrendQuery request, CancellationToken cancellationToken)
    {
        return dbContext.Sales
            .GroupBy(x => new { x.SaleDateUtc.Year, x.SaleDateUtc.Month })
            .Select(x => new MonthlySalesTrendResult
            {
                Year = x.Key.Year,
                Month = x.Key.Month,
                Revenue = x.Sum(s => s.TotalAmount),
                Orders = x.Count()
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync(cancellationToken);
    }
}
