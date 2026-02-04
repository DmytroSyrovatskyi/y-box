using Moq;
using FluentAssertions;
using Xunit;
using y_box.Application.Users.Commands.ChangeEmail;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Application.Common.DTOs;

namespace Application.UnitTests.Users.Commands;

public class ChangeEmailCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IJwtValidator> _jwtValidatorMock;
    private readonly ChangeEmailCommandHandler _handler;

    public ChangeEmailCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtValidatorMock = new Mock<IJwtValidator>();
        _handler = new ChangeEmailCommandHandler(_userRepositoryMock.Object, _jwtValidatorMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenTokenIsInvalid()
    {
        // Arrange
        var command = new ChangeEmailCommand { Token = "invalid_token", NewEmail = "new@test.com" };
        
        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(command.Token)).Returns((int?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Invalid or expired token");
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenEmailIsAlreadyInUseByAnotherUser()
    {
        // Arrange
        var currentUserId = 1;
        var anotherUserId = 2;
        var newEmail = "taken@test.com";
        
        var command = new ChangeEmailCommand { Token = "valid_token", NewEmail = newEmail };
        var anotherUser = new User { Id = anotherUserId, Email = newEmail };

        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(command.Token)).Returns(currentUserId);
        
        _userRepositoryMock.Setup(x => x.GetByEmailAsync(newEmail)).ReturnsAsync(anotherUser);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("This email is already in use");
        _userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldUpdateEmail_WhenEverythingIsValid()
    {
        // Arrange
        var userId = 1;
        var newEmail = "fresh@test.com";
        var command = new ChangeEmailCommand { Token = "valid_token", NewEmail = newEmail };
        var user = new User { Id = userId, Email = "old@test.com" };

        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(command.Token)).Returns(userId);
        _userRepositoryMock.Setup(x => x.GetByEmailAsync(newEmail)).ReturnsAsync((User)null!);
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        user.Email.Should().Be(newEmail.ToLowerInvariant());
        
        _userRepositoryMock.Verify(x => x.UpdateAsync(It.Is<User>(u => u.Id == userId && u.Email == newEmail.ToLowerInvariant())), Times.Once);
    }
}