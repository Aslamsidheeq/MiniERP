using MiniERP.Domain.Common;

namespace MiniERP.Domain.Entities;

public sealed class StockLedger : BaseEntity
{
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public decimal QuantityIn { get; set; }
    public decimal QuantityOut { get; set; }
    public decimal RunningBalance { get; set; }

    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public string ReferenceType { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty;
}

