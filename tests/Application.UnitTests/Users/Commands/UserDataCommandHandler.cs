using Moq;
using FluentAssertions;
using Xunit;
using y_box.Application.Users.Commands.UserData;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Application.Users.DTOs;

namespace Application.UnitTests.Users.Commands;

public class UserDataCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IJwtValidator> _jwtValidatorMock;
    private readonly UserDataCommandHandler _handler;

    public UserDataCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtValidatorMock = new Mock<IJwtValidator>();
        _handler = new UserDataCommandHandler(_userRepositoryMock.Object, _jwtValidatorMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnUserData_WhenTokenIsValid()
    {
        // Arrange
        var userId = 42;
        var token = "valid_token";
        var user = new User 
        { 
            Id = userId, 
            Username = "Bohdan", 
            Email = "bohdan@test.com", 
            PhoneNumber = "12345" 
        };

        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(token)).Returns(userId);
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(new UserDataCommand { Token = token }, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Username.Should().Be("Bohdan");
        result.Data.Email.Should().Be("bohdan@test.com");
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenTokenIsInvalid()
    {
        // Arrange
        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(It.IsAny<string>())).Returns((int?)null);

        // Act
        var result = await _handler.Handle(new UserDataCommand { Token = "invalid" }, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Invalid or expired token");
        result.Data.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserDoesNotExist()
    {
        // Arrange
        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(It.IsAny<string>())).Returns(1);
        _userRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((User)null!);

        // Act
        var result = await _handler.Handle(new UserDataCommand { Token = "token" }, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("User not found");
    }
}