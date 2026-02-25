using AutoMapper;
using CleanArchProject.Application.Common.Features.Products.Queries.GetProductById;
using CleanArchProject.Application.DTOs;
using CleanArchProject.Domain.Interfaces;
using MediatR;

namespace CleanArchProject.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetProductByIdHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _uow.Products.GetByIdAsync(request.Id);
        if (product == null) throw new Exception("Product Not Found");

        return _mapper.Map<ProductDto>(product);
    }
}