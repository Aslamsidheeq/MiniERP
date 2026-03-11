using MiniERP.Domain.Common;

namespace MiniERP.Domain.Entities;

public sealed class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
}
