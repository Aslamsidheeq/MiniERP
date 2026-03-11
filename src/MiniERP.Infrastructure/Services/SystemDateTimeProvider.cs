using MiniERP.Application.Abstractions.Services;

namespace MiniERP.Infrastructure.Services;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
