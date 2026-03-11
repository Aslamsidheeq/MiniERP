namespace MiniERP.API.Models.Stock;

public sealed class StockInRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
}
