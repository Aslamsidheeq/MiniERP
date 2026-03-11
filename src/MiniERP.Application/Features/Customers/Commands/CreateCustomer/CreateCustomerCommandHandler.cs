using MediatR;
using Microsoft.EntityFrameworkCore;
using MiniERP.Application.Abstractions.Persistence;
using MiniERP.Domain.Entities;

namespace MiniERP.Application.Features.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<CreateCustomerCommand, Customer>
{
    public async Task<Customer> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var exists = await dbContext.Customers.AnyAsync(x => x.Email == request.Email, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Customer email already exists.");
        }

        var entity = new Customer
        {
            Name = request.Name,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.PerformedBy
        };

        dbContext.Customers.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }
}
