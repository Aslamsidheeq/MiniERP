using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.Json;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Sales.Commands.CreateSale;

public sealed class CreateSaleCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<CreateSaleCommand, CreateSaleResult>
{
    public async Task<CreateSaleResult> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
        {
            throw new InvalidOperationException("At least one sale item is required.");
        }

        if (request.Items.Any(x => x.Quantity <= 0))
        {
            throw new InvalidOperationException("Quantity must be greater than zero.");
        }

        var itemsJson = JsonSerializer.Serialize(request.Items.Select(x => new
        {
            productId = x.ProductId,
            quantity = x.Quantity
        }));

        var efContext = (Microsoft.EntityFrameworkCore.DbContext)dbContext;
        await using var connection = efContext.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        await using var command = connection.CreateCommand();
        command.CommandText = "CALL usp_CreateSaleWithItems(@p_customer_id, @p_items_json);";

        var customerParam = command.CreateParameter();
        customerParam.ParameterName = "@p_customer_id";
        customerParam.Value = request.CustomerId;
        command.Parameters.Add(customerParam);

        var itemsJsonParam = command.CreateParameter();
        itemsJsonParam.ParameterName = "@p_items_json";
        itemsJsonParam.Value = itemsJson;
        command.Parameters.Add(itemsJsonParam);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Sale insertion failed.");
        }

        return new CreateSaleResult
        {
            Id = Convert.ToInt32(reader["SaleId"]),
            InvoiceNumber = Convert.ToString(reader["InvoiceNumber"]) ?? string.Empty,
            TotalAmount = Convert.ToDecimal(reader["TotalAmount"])
        };
    }
}
