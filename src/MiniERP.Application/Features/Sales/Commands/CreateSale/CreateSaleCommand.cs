using MediatR;
using MiniERP.Application.Features.Sales.DTOs;

namespace MiniERP.Application.Features.Sales.Commands.CreateSale;

public sealed record CreateSaleCommand(
    int CustomerId,
    ICollection<CreateSaleItemDto> Items,
    string PerformedBy) : IRequest<CreateSaleResult>;

public sealed class CreateSaleResult
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}
