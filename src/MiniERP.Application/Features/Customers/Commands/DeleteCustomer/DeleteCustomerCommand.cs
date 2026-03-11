using MediatR;

namespace MiniERP.Application.Features.Customers.Commands.DeleteCustomer;

public sealed record DeleteCustomerCommand(int Id) : IRequest<Unit>;
