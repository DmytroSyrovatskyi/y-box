using Moq;
using FluentAssertions;
using Xunit;
using y_box.Application.Users.Commands.LoginRegistrUser;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Application.Users.DTOs;

namespace Application.UnitTests.Users.Commands;

public class LoginUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly LoginUserCommandHandler _handler;

    public LoginUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtServiceMock = new Mock<IJwtService>();
        _handler = new LoginUserCommandHandler(
            _userRepositoryMock.Object, 
            _jwtServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenCredentialsAreValid()
    {
        // Arrange
        var userEmail = "test@example.com";
        var password = "SafePassword123";
        var expectedToken = "valid_jwt_token";
        var userName = "Bohdan";
        var userRole = "USER";
        
        // Arrange user with hashed password and role
        var user = new User 
        { 
            Id = 1, 
            Email = userEmail, 
            Username = userName,
            Role = userRole,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password) 
        };

        var command = new LoginUserCommand 
        { 
            Email = "TEST@example.com", // Testing case-insensitivity
            Password = password 
        };

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(userEmail))
            .ReturnsAsync(user);
        
        // Updated to match the handler's call including Role
        _jwtServiceMock.Setup(x => x.GenerateToken(user.Id, user.Email, user.Role))
            .Returns(expectedToken);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Token.Should().Be(expectedToken);
        result.UserName.Should().Be(userName);
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserDoesNotExist()
    {
        // Arrange
        _userRepositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((User)null!);

        var command = new LoginUserCommand { Email = "none@test.com", Password = "any" };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Invalid credentials");
        result.Token.Should().BeNull();
        
        // Verify token was never generated
        _jwtServiceMock.Verify(x => x.GenerateToken(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenPasswordIsIncorrect()
    {
        // Arrange
        var userEmail = "test@test.com";
        var user = new User 
        { 
            Id = 1, 
            Email = userEmail, 
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPassword") 
        };

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(userEmail))
            .ReturnsAsync(user);

        var command = new LoginUserCommand { Email = userEmail, Password = "WrongPassword" };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Invalid credentials");
        result.Token.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldWorkCorrectly_ForAdminUser()
    {
        // Arrange
        var userEmail = "admin@ybox.com";
        var password = "AdminPassword";
        var expectedToken = "admin_jwt_token";
        
        var user = new User 
        { 
            Id = 99, 
            Email = userEmail, 
            Username = "Admin",
            Role = "ADMIN",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password) 
        };

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(userEmail))
            .ReturnsAsync(user);
        
        _jwtServiceMock.Setup(x => x.GenerateToken(user.Id, user.Email, "ADMIN"))
            .Returns(expectedToken);

        var command = new LoginUserCommand { Email = userEmail, Password = password };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Token.Should().Be(expectedToken);
        _jwtServiceMock.Verify(x => x.GenerateToken(user.Id, user.Email, "ADMIN"), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenRepositoryFails()
    {
        // Arrange
        _userRepositoryMock.Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ThrowsAsync(new System.Exception("Database connection failed"));

        var command = new LoginUserCommand { Email = "fail@test.com", Password = "123" };

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => _handler.Handle(command, CancellationToken.None));
    }
}