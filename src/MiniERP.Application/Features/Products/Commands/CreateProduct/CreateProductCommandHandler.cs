using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<CreateProductCommand, Product>
{
    public async Task<Product> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var exists = await dbContext.Products.AnyAsync(x => x.Sku == request.Sku, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("SKU already exists.");
        }

        var entity = new Product
        {
            Name = request.Name,
            Sku = request.Sku,
            UnitPrice = request.UnitPrice,
            IsActive = request.IsActive,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.PerformedBy
        };

        dbContext.Products.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }
}
