using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Products.Queries.GetProducts;

public sealed record GetProductsQuery : IRequest<List<Product>>;

public sealed class GetProductsQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetProductsQuery, List<Product>>
{
    public Task<List<Product>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        return dbContext.Products.OrderBy(x => x.Name).ToListAsync(cancellationToken);
    }
}
