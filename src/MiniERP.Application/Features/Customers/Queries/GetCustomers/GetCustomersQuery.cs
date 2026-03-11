using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery : IRequest<List<Customer>>;

public sealed class GetCustomersQueryHandler(IApplicationDbContext dbContext) : IRequestHandler<GetCustomersQuery, List<Customer>>
{
    public Task<List<Customer>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        return dbContext.Customers.OrderBy(x => x.Name).ToListAsync(cancellationToken);
    }
}
