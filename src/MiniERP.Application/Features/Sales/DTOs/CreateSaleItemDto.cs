namespace MiniERP.Application.Features.Sales.DTOs;

public sealed class CreateSaleItemDto
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
}
