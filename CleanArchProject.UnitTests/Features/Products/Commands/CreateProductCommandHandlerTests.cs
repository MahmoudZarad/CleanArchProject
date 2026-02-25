using Moq;
using CleanArchProject.Domain.Interfaces;
using CleanArchProject.Domain.Entities;
using FluentAssertions;
using CleanArchProject.Application.Common.Features.Products.Commands.CreateProduct;

namespace CleanArchProject.UnitTests.Features.Products.Commands;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _mockUow = new Mock<IUnitOfWork>();

        _mockRepo = new Mock<IProductRepository>();

        _mockUow.Setup(u => u.Products).Returns(_mockRepo.Object);

        _handler = new CreateProductCommandHandler(_mockUow.Object);
    }

    [Fact]
    public async Task Handle_ValidProduct_ShouldAddToDatabase()
    {
        // Arrange (تجهيز البيانات)
        var command = new CreateProductCommand("Test Product", "Description", 100, 10);
        _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        // Act (التنفيذ)
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert (التحقق)
        _mockUow.Verify(u => u.Products.AddAsync(It.IsAny<Product>()), Times.Once);
        _mockUow.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}