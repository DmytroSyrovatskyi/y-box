using Moq;
using FluentAssertions;
using Xunit;
using y_box.Application.Users.Commands.LoginRegistrUser;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Application.Users.DTOs;
using y_box.Application.Users.Commands;

namespace Application.UnitTests.Users.Commands;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtServiceMock = new Mock<IJwtService>();
        _handler = new RegisterUserCommandHandler(
            _userRepositoryMock.Object, 
            _jwtServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldRegisterUser_WhenDataIsValid()
    {
        // Arrange
        var command = new RegisterUserCommand 
        { 
            Username = "NewUser", 
            Email = "NEW@test.com", 
            Password = "SecurePassword123",
            PhoneNumber = "123456789"
        };

        var expectedToken = "new_user_token";
        var normalizedEmail = command.Email.ToLowerInvariant();

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(normalizedEmail))
            .ReturnsAsync((User)null!);

        _jwtServiceMock.Setup(x => x.GenerateToken(
                It.IsAny<int>(), 
                It.IsAny<string>(), 
                It.IsAny<string>()))
            .Returns(expectedToken);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Token.Should().Be(expectedToken);
        result.UserName.Should().Be(command.Username);

        _userRepositoryMock.Verify(x => x.AddAsync(It.Is<User>(u => 
            u.Email == normalizedEmail && 
            u.Username == command.Username &&
            u.Role == "User")), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenEmailAlreadyTaken()
    {
        // Arrange
        var email = "already_exists@test.com";
        var command = new RegisterUserCommand 
        { 
            Email = email, 
            Password = "123", 
            Username = "Any", 
            PhoneNumber = "000" 
        };
        var existingUser = new User { Id = 1, Email = email };

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync(existingUser);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("User with this email already exists");
        
        _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
        
        _jwtServiceMock.Verify(x => x.GenerateToken(
            It.IsAny<int>(), 
            It.IsAny<string>(), 
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldSecurelyHashPassword_BeforeSaving()
    {
        // Arrange
        var rawPassword = "PlainTextPassword123";
        var command = new RegisterUserCommand 
        { 
            Username = "SecurityTest", 
            Email = "secure@test.com", 
            Password = rawPassword,
            PhoneNumber = "111"
        };

        User capturedUser = null;
        _userRepositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((User)null!);

        _userRepositoryMock.Setup(x => x.AddAsync(It.IsAny<User>()))
            .Callback<User>(u => capturedUser = u)
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        capturedUser.Should().NotBeNull();
        BCrypt.Net.BCrypt.Verify(rawPassword, capturedUser.PasswordHash).Should().BeTrue();
        _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
    }
}