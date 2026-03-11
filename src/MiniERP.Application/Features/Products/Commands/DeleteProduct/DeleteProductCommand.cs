using MediatR;

namespace MiniERP.Application.Features.Products.Commands.DeleteProduct;

public sealed record DeleteProductCommand(int Id) : IRequest<Unit>;
