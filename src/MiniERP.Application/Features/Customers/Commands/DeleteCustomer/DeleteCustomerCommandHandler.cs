using MediatR;
using MiniERP.Application.Abstractions.Persistence;

namespace MiniERP.Application.Features.Customers.Commands.DeleteCustomer;

public sealed class DeleteCustomerCommandHandler(IApplicationDbContext dbContext) : IRequestHandler<DeleteCustomerCommand, Unit>
{
    public async Task<Unit> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Customers.FindAsync([request.Id], cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException("Customer not found.");
        }

        dbContext.Customers.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
