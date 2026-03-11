using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Stock.Commands.AddStockIn;

public sealed record AddStockInCommand(int ProductId, decimal Quantity, string ReferenceNumber) : IRequest<StockLedger>;

public sealed class AddStockInCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<AddStockInCommand, StockLedger>
{
    public async Task<StockLedger> Handle(AddStockInCommand request, CancellationToken cancellationToken)
    {
        if (request.Quantity <= 0)
        {
            throw new InvalidOperationException("Quantity must be greater than zero.");
        }

        var product = await dbContext.Products.FindAsync([request.ProductId], cancellationToken);
        if (product is null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        var currentBalance = await dbContext.StockLedgers
            .Where(x => x.ProductId == request.ProductId)
            .OrderByDescending(x => x.Id)
            .Select(x => (decimal?)x.RunningBalance)
            .FirstOrDefaultAsync(cancellationToken) ?? 0m;

        var entry = new StockLedger
        {
            ProductId = request.ProductId,
            QuantityIn = request.Quantity,
            QuantityOut = 0m,
            RunningBalance = currentBalance + request.Quantity,
            MovementDateUtc = DateTime.UtcNow,
            ReferenceType = "StockIn",
            ReferenceNumber = string.IsNullOrWhiteSpace(request.ReferenceNumber)
                ? $"STK-{DateTime.UtcNow:yyyyMMddHHmmssfff}"
                : request.ReferenceNumber
        };

        dbContext.StockLedgers.Add(entry);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entry;
    }
}
