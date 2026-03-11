using MediatR;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(
    string Name,
    string Email,
    string PhoneNumber,
    string? Address,
    string PerformedBy) : IRequest<Customer>;
