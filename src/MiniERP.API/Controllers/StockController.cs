using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.API.Models.Stock;
using MiniERP.Application.Common.Models;
using MiniERP.Application.Features.Stock.Commands.AddStockIn;
using MiniERP.Application.Features.Stock.Queries.GetStockSummary;

namespace MiniERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StockController(IMediator mediator) : ControllerBase
{
    [Authorize]
    [HttpPost("in")]
    public async Task<IActionResult> AddStock([FromBody] StockInRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AddStockInCommand(request.ProductId, request.Quantity, request.ReferenceNumber), cancellationToken);
        return Ok(ApiResponse<object>.Ok(result, "Stock updated."));
    }

    [Authorize]
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetStockSummaryQuery(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }
}
