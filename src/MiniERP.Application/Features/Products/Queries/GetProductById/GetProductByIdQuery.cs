using MediatR;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(int Id) : IRequest<Product>;

public sealed class GetProductByIdQueryHandler(MiniERP.Application.Abstractions.Persistence.IApplicationDbContext dbContext) : IRequestHandler<GetProductByIdQuery, Product>
{
    public async Task<Product> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Products.FindAsync([request.Id], cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        return entity;
    }
}
