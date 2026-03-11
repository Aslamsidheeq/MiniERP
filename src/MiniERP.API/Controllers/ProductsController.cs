using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.API.Models.Products;
using MiniERP.Application.Common.Models;
using MiniERP.Application.Features.Products.Commands.CreateProduct;
using MiniERP.Application.Features.Products.Commands.DeleteProduct;
using MiniERP.Application.Features.Products.Queries.GetProductById;
using MiniERP.Application.Features.Products.Queries.GetProducts;

namespace MiniERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(IMediator mediator) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetProductsQuery(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetProductByIdQuery(id), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductRequest request, CancellationToken cancellationToken)
    {
        var entity = await mediator.Send(new CreateProductCommand(
            request.Name,
            request.Sku,
            request.UnitPrice,
            request.IsActive,
            User.Identity?.Name ?? "system"), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ApiResponse<object>.Ok(entity, "Product created."));
    }


    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteProductCommand(id), cancellationToken);
        return Ok(ApiResponse<string>.Ok(null, "Product deleted."));
    }
}
