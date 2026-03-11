using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Sales.Queries.GetSaleById;

public sealed record GetSaleByIdQuery(int Id) : IRequest<Sale>;

public sealed class GetSaleByIdQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetSaleByIdQuery, Sale>
{
    public async Task<Sale> Handle(GetSaleByIdQuery request, CancellationToken cancellationToken)
    {
        var sale = await dbContext.Sales
            .Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (sale is null)
        {
            throw new KeyNotFoundException("Sale not found.");
        }

        return sale;
    }
}
