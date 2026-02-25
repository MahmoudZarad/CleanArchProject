using AutoMapper;
using CleanArchProject.Application.Common.Features.Products.Queries.GetProductById;
using CleanArchProject.Application.Features.Products.Queries.GetProductById;
using CleanArchProject.Application.Mappings;
using CleanArchProject.Domain.Entities;
using CleanArchProject.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace CleanArchProject.UnitTests.Features.Products.Queries;

public class GetProductByIdHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;

    public GetProductByIdHandlerTests()
    {
        _mockUow = new Mock<IUnitOfWork>();

        _cache = new MemoryCache(new MemoryCacheOptions());

        var configurationProvider = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        _mapper = configurationProvider.CreateMapper();
    }

    [Fact]
    public async Task Handle_ExistingId_ShouldReturnProductDto()
    {
        // Arrange
        var productId = 1;
        var product = new Product { Id = productId, Name = "Test" };
        _mockUow.Setup(u => u.Products.GetByIdAsync(productId)).ReturnsAsync(product);

        var handler = new GetProductByIdHandler(_mockUow.Object, _mapper);

        // Act
        var result = await handler.Handle(new GetProductByIdQuery(productId), CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Test");
        result.Id.Should().Be(productId);
    }
}