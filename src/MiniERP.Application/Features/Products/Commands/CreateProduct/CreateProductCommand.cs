using MediatR;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Sku,
    decimal UnitPrice,
    bool IsActive,
    string PerformedBy) : IRequest<Product>;
