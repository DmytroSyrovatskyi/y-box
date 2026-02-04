using Moq;
using FluentAssertions;
using Xunit;
using y_box.Application.Products.Commands;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Application.Products.Queries;

namespace Application.UnitTests.Products.Queries;

public class GetProductsByCategoryHandlerTests
{
    private readonly Mock<IProductRepository> _productRepoMock = new();
    private readonly Mock<IProcessorRepository> _procRepoMock = new();
    private readonly Mock<IPersonalComputerRepository> _pcRepoMock = new();
    private readonly Mock<IVideoCardRepository> _videoRepoMock = new();
    private readonly Mock<IRAMRepository> _ramRepoMock = new();
    private readonly Mock<IDiskRepository> _diskRepoMock = new();
    private readonly Mock<ICaseRepository> _caseRepoMock = new();
    private readonly Mock<IChargerRepository> _chargerRepoMock = new();
    private readonly Mock<IMotherboardRepository> _motherboardRepoMock = new();
    private readonly Mock<ICoolingRepository> _coolingRepoMock = new();
    
    private readonly GetProductsByCategoryHandler _handler;

    public GetProductsByCategoryHandlerTests()
    {
        _handler = new GetProductsByCategoryHandler(
            _productRepoMock.Object, 
            _procRepoMock.Object, 
            _pcRepoMock.Object,
            _videoRepoMock.Object, 
            _ramRepoMock.Object,
            _diskRepoMock.Object,
            _caseRepoMock.Object,
            _chargerRepoMock.Object,
            _motherboardRepoMock.Object,
            _coolingRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnCoolingProducts_WhenCategoryIsCooling()
    {
        // Arrange
        var products = new List<Product> 
        { 
            new() { Id = 10, Title = "Arctic Freezer", Price = 1500, ImgPath = "cool.jpg" },
            new() { Id = 11, Title = "Wrong Category", Price = 100 }
        };
        
        var coolingItems = new List<Cooling> { new() { IdProduct = 10 } };

        _productRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(products);
        _coolingRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(coolingItems);

        var query = new GetProductsByCategoryQuery { Category = "cooling" };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(1);
        result.Data[0].ProductName.Should().Be("Arctic Freezer");
        result.Data[0].ProductId.Should().Be(10);
    }

    [Fact]
    public async Task Handle_ShouldReturnMotherboardProducts_WhenCategoryIsMotherboard()
    {
        // Arrange
        var products = new List<Product> { new() { Id = 5, Title = "MSI B550", Price = 3000 } };
        var motherboards = new List<Motherboard> { new() { IdProduct = 5 } };

        _productRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(products);
        _motherboardRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(motherboards);

        var query = new GetProductsByCategoryQuery { Category = "motherboard" };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().ContainSingle(p => p.ProductName == "MSI B550");
    }

    [Fact]
    public async Task Handle_ShouldReturnPowerSupplyProducts_WhenCategoryIsPowerSupply()
    {
        // Arrange
        var products = new List<Product> { new() { Id = 7, Title = "Be Quiet! 750W", Price = 4000 } };
        var chargers = new List<Charger> { new() { IdProduct = 7 } };

        _productRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(products);
        _chargerRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(chargers);

        var query = new GetProductsByCategoryQuery { Category = "powersupply" };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data[0].ProductName.Should().Be("Be Quiet! 750W");
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenCategoryExistsButNoJoinedData()
    {
        // Arrange
        var products = new List<Product> { new() { Id = 1, Title = "CPU" } };
        var emptyProcessors = new List<Processor>();

        _productRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(products);
        _procRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(emptyProcessors);

        var query = new GetProductsByCategoryQuery { Category = "processor" };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenCategoryIsInvalid()
    {
        // Arrange
        var query = new GetProductsByCategoryQuery { Category = "unknown_item" };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("not found"));
    }
}