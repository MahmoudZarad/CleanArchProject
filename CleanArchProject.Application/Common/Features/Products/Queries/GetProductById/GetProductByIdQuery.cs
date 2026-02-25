using CleanArchProject.Application.DTOs;
using CleanArchProject.Application.Interfaces;
using MediatR;

namespace CleanArchProject.Application.Common.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(int Id) : IRequest<ProductDto>, ICachableQuery
{
    public string CacheKey => CacheKeys.ProductKey(Id);
    public TimeSpan? Expiration => TimeSpan.FromMinutes(10);
}