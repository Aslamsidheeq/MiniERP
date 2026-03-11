using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.API.Models.Customers;
using MiniERP.Application.Common.Models;
using MiniERP.Application.Features.Customers.Commands.CreateCustomer;
using MiniERP.Application.Features.Customers.Commands.DeleteCustomer;
using MiniERP.Application.Features.Customers.Queries.GetCustomerById;
using MiniERP.Application.Features.Customers.Queries.GetCustomers;

namespace MiniERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController(IMediator mediator) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetCustomersQuery(), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GetCustomerByIdQuery(id), cancellationToken);
        return Ok(ApiResponse<object>.Ok(data));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CustomerRequest request, CancellationToken cancellationToken)
    {
        var entity = await mediator.Send(new CreateCustomerCommand(
            request.Name,
            request.Email,
            request.PhoneNumber,
            request.Address,
            User.Identity?.Name ?? "system"), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ApiResponse<object>.Ok(entity, "Customer created."));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCustomerCommand(id), cancellationToken);
        return Ok(ApiResponse<string>.Ok(null, "Customer deleted."));
    }
}
