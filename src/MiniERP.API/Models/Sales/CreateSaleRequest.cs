namespace MiniERP.API.Models.Sales;

public sealed class CreateSaleRequest
{
    public int CustomerId { get; set; }
    public ICollection<CreateSaleItemRequest> Items { get; set; } = new List<CreateSaleItemRequest>();
}

public sealed class CreateSaleItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
}
