using Moq;
using FluentAssertions;
using Xunit;
using y_box.Application.Users.Commands.DeleteUser;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Application.Users.DTOs;

namespace Application.UnitTests.Users.Commands;

public class DeleteUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IJwtValidator> _jwtValidatorMock;
    private readonly DeleteUserCommandHandler _handler;

    public DeleteUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtValidatorMock = new Mock<IJwtValidator>();
        _handler = new DeleteUserCommandHandler(_userRepositoryMock.Object, _jwtValidatorMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenTokenIsInvalid()
    {
        // Arrange
        var token = "bad_token";
        _jwtValidatorMock.Setup(x => x.IsValidAsync(token)).ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(new DeleteUserCommand { Token = token }, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Invalid or expired token");
        _userRepositoryMock.Verify(x => x.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenUserIsDeleted()
    {
        // Arrange
        var userId = 77;
        var token = "good_token";
        var user = new User { Id = userId, Username = "ToByDeleted" };

        _jwtValidatorMock.Setup(x => x.IsValidAsync(token)).ReturnsAsync(true);
        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(token)).Returns(userId);
        _userRepositoryMock.Setup(x => x.DeleteAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(new DeleteUserCommand { Token = token }, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        _userRepositoryMock.Verify(x => x.DeleteAsync(userId), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = 99;
        _jwtValidatorMock.Setup(x => x.IsValidAsync(It.IsAny<string>())).ReturnsAsync(true);
        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(It.IsAny<string>())).Returns(userId);
        
        _userRepositoryMock.Setup(x => x.DeleteAsync(userId)).ReturnsAsync((User)null!);

        // Act
        var result = await _handler.Handle(new DeleteUserCommand { Token = "token" }, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("User not found");
    }
}