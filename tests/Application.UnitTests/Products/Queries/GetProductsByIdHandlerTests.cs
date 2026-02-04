using FluentAssertions;
using Moq;
using Xunit;
using y_box.Application.Interfaces;
using y_box.Application.Products.Commands;
using y_box.Application.Products.DTOs;
using y_box.Application.Products.Queries;
using y_box.Domain.Entities;

namespace Application.UnitTests.Products.Commands;

public class GetProductsByIdHandlerTests
{
    private readonly Mock<IProductRepository> _productRepoMock;
    private readonly Mock<IProcessorRepository> _processorRepoMock;
    private readonly Mock<IPersonalComputerRepository> _pcRepoMock;
    private readonly Mock<IVideoCardRepository> _videoCardRepoMock;
    private readonly Mock<IRAMRepository> _ramRepoMock;
    private readonly Mock<IDiskRepository> _diskRepoMock;
    private readonly Mock<ICaseRepository> _caseRepoMock;
    private readonly Mock<IChargerRepository> _chargerRepoMock;
    private readonly Mock<IMotherboardRepository> _motherboardRepoMock;
    private readonly Mock<ICoolingRepository> _coolingRepoMock;
    private readonly GetProductsByIdHandler _handler;

    public GetProductsByIdHandlerTests()
    {
        _productRepoMock = new Mock<IProductRepository>();
        _processorRepoMock = new Mock<IProcessorRepository>();
        _pcRepoMock = new Mock<IPersonalComputerRepository>();
        _videoCardRepoMock = new Mock<IVideoCardRepository>();
        _ramRepoMock = new Mock<IRAMRepository>();
        _diskRepoMock = new Mock<IDiskRepository>();
        _caseRepoMock = new Mock<ICaseRepository>();
        _chargerRepoMock = new Mock<IChargerRepository>();
        _motherboardRepoMock = new Mock<IMotherboardRepository>();
        _coolingRepoMock = new Mock<ICoolingRepository>();

        _handler = new GetProductsByIdHandler(
            _productRepoMock.Object,
            _processorRepoMock.Object,
            _pcRepoMock.Object,
            _videoCardRepoMock.Object,
            _ramRepoMock.Object,
            _diskRepoMock.Object,
            _caseRepoMock.Object,
            _chargerRepoMock.Object,
            _motherboardRepoMock.Object,
            _coolingRepoMock.Object
        );
    }

    [Fact]
    public async Task Handle_ShouldReturnProcessorDetails_WhenCategoryIsProcessor()
    {
        // Arrange
        int productId = 1;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "processor" };
        var product = new Product { Id = productId, Title = "Intel Core i7", Price = 15000, Description = "Test" };
        var processor = new Processor { model_processora = "i7-13700K", cores = "16" };

        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);
        _processorRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(processor);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        var dto = result.Data!.Object as ProcessorDto;
        dto.Should().NotBeNull();
        dto!.model_processora.Should().Be("i7-13700K");
    }

    [Fact]
    public async Task Handle_ShouldReturnVideoCardDetails_WhenCategoryIsVideoCard()
    {
        // Arrange
        int productId = 2;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "videocard" };
        var product = new Product { Id = productId, Title = "RTX 4070" };
        var videoCard = new VideoCard { model = "Nvidia RTX 4070", memory_config = "12GB" };

        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);
        _videoCardRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(videoCard);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        var dto = result.Data!.Object as VideoCardDto;
        dto!.model.Should().Be("Nvidia RTX 4070");
    }

    [Fact]
    public async Task Handle_ShouldReturnPCDetails_WhenCategoryIsPersonalComputer()
    {
        // Arrange
        int productId = 3;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "personalcomputer" };
        var product = new Product { Id = productId, Title = "Gaming Build v1" };
        var pc = new PC { processor = "Ryzen 5 7600", ram = "32GB" };

        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);
        _pcRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(pc);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        var dto = result.Data!.Object as PersonalComputerDto;
        dto!.processor.Should().Be("Ryzen 5 7600");
    }

    [Fact]
    public async Task Handle_ShouldReturnRAMDetails_WhenCategoryIsRam()
    {
        // Arrange
        int productId = 4;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "ram" };
        var product = new Product { Id = productId, Title = "Corsair Vengeance" };
        var ram = new RAM { memory_type = "DDR5", clock_speed = "5600MHz" };

        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);
        _ramRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(ram);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        var dto = result.Data!.Object as RAMDto;
        dto!.memory_type.Should().Be("DDR5");
    }

    [Fact]
    public async Task Handle_ShouldReturnDiskDetails_WhenCategoryIsDisk()
    {
        // Arrange
        int productId = 5;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "disk" };
        var product = new Product { Id = productId, Title = "Samsung 980" };
        var disk = new Disk { capacity_gb = "1000", type = "SSD" };

        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);
        _diskRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(disk);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        var dto = result.Data!.Object as DiskDto;
        dto!.capacity.Should().Be("1000");
    }

    [Fact]
    public async Task Handle_ShouldReturnCaseDetails_WhenCategoryIsCase()
    {
        // Arrange
        int productId = 6;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "case" };
        var product = new Product { Id = productId, Title = "NZXT H5 Flow" };
        var caseEntity = new Case { CaseType = "Mid Tower", Color = "White" };

        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);
        _caseRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(caseEntity);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        var dto = result.Data!.Object as CaseDto;
        dto!.case_type.Should().Be("Mid Tower");
    }

    [Fact]
    public async Task Handle_ShouldReturnChargerDetails_WhenCategoryIsPowerSupply()
    {
        // Arrange
        int productId = 7;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "powersupply" };
        var product = new Product { Id = productId, Title = "be quiet! Straight Power" };
        var charger = new Charger { Power = "750W", Efficiency = "Gold" };

        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);
        _chargerRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(charger);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        var dto = result.Data!.Object as ChargerDto;
        dto!.power.Should().Be("750W");
    }

    [Fact]
    public async Task Handle_ShouldReturnMotherboardDetails_WhenCategoryIsMotherboard()
    {
        // Arrange
        int productId = 8;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "motherboard" };
        var product = new Product { Id = productId, Title = "MSI B650 Tomahawk" };
        var motherboard = new Motherboard { Socket = "AM5", Chipset = "B650" };

        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);
        _motherboardRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(motherboard);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        var dto = result.Data!.Object as MotherboardDto;
        dto!.socket.Should().Be("AM5");
    }

    [Fact]
    public async Task Handle_ShouldReturnCoolingDetails_WhenCategoryIsCooling()
    {
        // Arrange
        int productId = 9;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "cooling" };
        var product = new Product { Id = productId, Title = "DeepCool AK620" };
        var cooling = new Cooling { Cooling_Type = "Air", Fan_Size = "120mm" };

        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);
        _coolingRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(cooling);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        var dto = result.Data!.Object as CoolingDto;
        dto!.cooling_type.Should().Be("Air");
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenIdIsInvalid()
    {
        // Arrange
        var query = new GetProductByIdQuery { Id = "invalid-id", Category = "processor" };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Invalid product ID format.");
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenProductNotFound()
    {
        // Arrange
        int productId = 99;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "processor" };
        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync((Product)null!);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Product not found.");
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenCategoryIsUnsupported()
    {
        // Arrange
        int productId = 1;
        var query = new GetProductByIdQuery { Id = productId.ToString(), Category = "microwave" };
        var product = new Product { Id = productId, Title = "Not Supported" };
        _productRepoMock.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Contains("unsupported"));
    }
}