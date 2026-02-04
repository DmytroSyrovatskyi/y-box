using Moq;
using FluentAssertions;
using Xunit;
using y_box.Application.Users.Commands.ChangeUserNameOrPhoneNumber;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;

namespace Application.UnitTests.Users.Commands;

public class ChangeNameNumberCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IJwtValidator> _jwtValidatorMock;
    private readonly ChangeNameNumberCommandHandler _handler;

    public ChangeNameNumberCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtValidatorMock = new Mock<IJwtValidator>();
        _handler = new ChangeNameNumberCommandHandler(
            _userRepositoryMock.Object, 
            _jwtValidatorMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenTokenIsInvalid()
    {
        // Arrange
        var command = new ChangeNameNumberCommand 
        { 
            Token = "bad_token", 
            Username = "NewName", 
            PhoneNumber = "123456" 
        };

        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(command.Token))
            .Returns((int?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Invalid or expired token");
        _userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldUpdateUserNameAndNumber_WhenRequestIsValid()
    {
        // Arrange
        var userId = 0;
        var newUsername = "Bohdan_New";
        var newPhone = "+380991112233";
        
        var command = new ChangeNameNumberCommand 
        { 
            Token = "valid_token", 
            Username = newUsername, 
            PhoneNumber = newPhone 
        };

        var user = new User 
        { 
            Id = userId, 
            Username = "Bohdan_New", 
            PhoneNumber = "+380991112233" 
        };

        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(command.Token))
            .Returns(userId);
            
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        user.Username.Should().Be(newUsername);
        user.PhoneNumber.Should().Be(newPhone);

        _userRepositoryMock.Verify(x => x.UpdateAsync(It.Is<User>(u => 
            u.Id == userId && 
            u.Username == newUsername && 
            u.PhoneNumber == newPhone)), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserNotFoundInDb()
    {
        // Arrange
        var userId = 1;
        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(It.IsAny<string>()))
            .Returns(userId);
            
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User)null!);

        var command = new ChangeNameNumberCommand { Token = "token", Username = "Name" };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("User not found");
    }
}