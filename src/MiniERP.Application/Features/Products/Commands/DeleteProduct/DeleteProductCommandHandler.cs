using MediatR;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Products.Commands.DeleteProduct;

public sealed class DeleteProductCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<DeleteProductCommand, Unit>
{
    public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Products.FindAsync([request.Id], cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        dbContext.Products.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
