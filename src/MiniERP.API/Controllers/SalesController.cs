using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.API.Models.Sales;
using MiniERP.Application.Common.Models;
using MiniERP.Application.Features.Sales.Commands.CreateSale;
using MiniERP.Application.Features.Sales.DTOs;

namespace MiniERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SalesController(IMediator mediator) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSaleRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateSaleCommand(
            request.CustomerId,
            request.Items.Select(x => new CreateSaleItemDto { ProductId = x.ProductId, Quantity = x.Quantity }).ToList(),
            User.Identity?.Name ?? "system"), cancellationToken);

        return Ok(ApiResponse<object>.Ok(result, "Sale created."));
    }
}
