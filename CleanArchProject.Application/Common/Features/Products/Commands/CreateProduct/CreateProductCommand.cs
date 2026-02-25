using MediatR;

namespace CleanArchProject.Application.Common.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int Stock) : IRequest<int>;