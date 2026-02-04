using FluentAssertions;
using Moq;
using Xunit;
using y_box.Application.Common.DTOs;
using y_box.Application.Interfaces;
using y_box.Application.Products.Commands;
using y_box.Application.Products.Queries;
using y_box.Application.Products.DTOs;
using y_box.Domain.Entities;

namespace y_box.Application.UnitTests.Products.Queries;

public class SortProductsQueryHandlerTests
{
    private readonly Mock<IProductRepository> _productRepoMock;
    private readonly SortProductsQueryHandler _handler;

    public SortProductsQueryHandlerTests()
    {
        _productRepoMock = new Mock<IProductRepository>();
        _handler = new SortProductsQueryHandler(_productRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessfulResult_WithMappedDtos()
    {
        // Arrange
        var filters = new Dictionary<string, List<string>> 
        { 
            { "Brand", new List<string> { "Asus", "MSI" } } 
        };
        var query = new SortProductsQuery("videocard", filters);

        var productsFromDb = new List<Product>
        {
            new() { Id = 1, Title = "Asus RTX 3060", Price = 1500, ImgPath = "img1.jpg" },
            new() { Id = 2, Title = "MSI RTX 3070", Price = 2500, ImgPath = "img2.jpg" }
        };

        _productRepoMock.Setup(r => r.GetSortedProductsAsync(query.Category, query.Filters))
            .ReturnsAsync(productsFromDb);

    /*
    * 
    */

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data[0].ProductId.Should().Be(1);
        result.Data[0].ProductName.Should().Be("Asus RTX 3060");
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenExceptionOccurs()
    {
        // Arrange
        var query = new SortProductsQuery("cpu", new Dictionary<string, List<string>>());
        
        _productRepoMock.Setup(r => r.GetSortedProductsAsync(It.IsAny<string>(), It.IsAny<Dictionary<string, List<string>>>()))
            .ThrowsAsync(new System.Exception("Database error"));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("An error occurred while sorting products.");
        result.Data.Should().BeEmpty();
    }
}