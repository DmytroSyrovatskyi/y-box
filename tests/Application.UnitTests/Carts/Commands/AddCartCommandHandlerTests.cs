using Moq;
using FluentAssertions;
using Xunit;
using System.Text.Json;
using y_box.Application.Carts.Command;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Application.Carts.DTOs;

namespace Application.UnitTests.Carts.Commands;

public class AddCartCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IJwtValidator> _jwtValidatorMock;
    private readonly Mock<ICartRepository> _cartRepositoryMock;
    private readonly AddCartCommandHendler _handler;

    public AddCartCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtValidatorMock = new Mock<IJwtValidator>();
        _cartRepositoryMock = new Mock<ICartRepository>();
        _handler = new AddCartCommandHendler(
            _userRepositoryMock.Object, 
            _jwtValidatorMock.Object, 
            _cartRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenTokenIsInvalid()
    {
        // Arrange
        var command = new AddCartCommand { token = "bad_token", idPage = 101 };
        _jwtValidatorMock.Setup(x => x.IsValidAsync(command.token)).ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Invalid or expired token");
        _cartRepositoryMock.Verify(x => x.CreateCartAsync(It.IsAny<Cart>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldCreateNewCart_WhenCartDoesNotExist()
    {
        // Arrange
        var userId = 1;
        var productId = 101;
        var command = new AddCartCommand { token = "valid_token", idPage = productId };
        var user = new User { Id = userId, Username = "Bohdan" };

        _jwtValidatorMock.Setup(x => x.IsValidAsync(command.token)).ReturnsAsync(true);
        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(command.token)).Returns(userId);
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);
        _cartRepositoryMock.Setup(x => x.GetCartByUserIdAsync(userId)).ReturnsAsync((Cart)null!);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        _cartRepositoryMock.Verify(x => x.CreateCartAsync(It.Is<Cart>(c => 
            c.IdUser == userId && c.JsonProduct.Contains(productId.ToString()))), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldUpdateExistingCart_WhenCartExists()
    {
        // Arrange
        var userId = 1;
        var existingProductId = 50;
        var newProductId = 101;
        var command = new AddCartCommand { token = "valid_token", idPage = newProductId };
        var user = new User { Id = userId, Username = "Bohdan" };
        var existingCart = new Cart 
        { 
            IdUser = userId, 
            JsonProduct = JsonSerializer.Serialize(new List<int> { existingProductId }) 
        };

        _jwtValidatorMock.Setup(x => x.IsValidAsync(command.token)).ReturnsAsync(true);
        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(command.token)).Returns(userId);
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);
        _cartRepositoryMock.Setup(x => x.GetCartByUserIdAsync(userId)).ReturnsAsync(existingCart);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        
        // Verify that the JSON now contains both IDs
        var updatedIds = JsonSerializer.Deserialize<List<int>>(existingCart.JsonProduct);
        updatedIds.Should().Contain(existingProductId);
        updatedIds.Should().Contain(newProductId);
        
        _cartRepositoryMock.Verify(x => x.UpdateCartAsync(existingCart), Times.Once);
    }
}