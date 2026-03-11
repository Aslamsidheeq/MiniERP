using MediatR;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Customers.Queries.GetCustomerById;

public sealed record GetCustomerByIdQuery(int Id) : IRequest<Customer>;

public sealed class GetCustomerByIdQueryHandler(MiniERP.Application.Abstractions.Persistence.IApplicationDbContext dbContext) : IRequestHandler<GetCustomerByIdQuery, Customer>
{
    public async Task<Customer> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Customers.FindAsync([request.Id], cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException("Customer not found.");
        }

        return entity;
    }
}
