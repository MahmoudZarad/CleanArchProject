using CleanArchProject.Application.Common.Features.Products.Commands.CreateProduct;
using CleanArchProject.Application.Common.Features.Products.Queries.GetProductById;
using CleanArchProject.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchProject.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateProductCommand command)
        => await _mediator.Send(command);

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> Get(int id)
        => await _mediator.Send(new GetProductByIdQuery(id));
}