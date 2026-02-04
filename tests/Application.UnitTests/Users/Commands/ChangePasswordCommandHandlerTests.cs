using Moq;
using FluentAssertions;
using Xunit;
using y_box.Application.Users.Commands.ChangePassword;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Application.Users.DTOs;

namespace Application.UnitTests.Users.Commands;

public class ChangePasswordCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IJwtValidator> _jwtValidatorMock;
    private readonly ChangePasswordCommandHandler _handler;

    public ChangePasswordCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtValidatorMock = new Mock<IJwtValidator>();
        _handler = new ChangePasswordCommandHandler(_userRepositoryMock.Object, _jwtValidatorMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenCredentialsAreValid()
    {
        // Arrange
        var userId = 1;
        var oldPassword = "OldPassword123";
        var newPassword = "NewPassword123";
        
        // Створюємо юзера з уже захешованим старим паролем
        var user = new User { Id = userId, PasswordHash = BCrypt.Net.BCrypt.HashPassword(oldPassword) };

        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(It.IsAny<string>())).Returns(userId);
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);

        var command = new ChangePasswordCommand 
        { 
            Token = "valid_token", 
            OldPassword = oldPassword, 
            NewPassword = newPassword 
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        
        // Перевіряємо, що метод Update дійсно був викликаний
        _userRepositoryMock.Verify(x => x.UpdateAsync(It.Is<User>(u => u.Id == userId)), Times.Once);
        
        // Перевіряємо, що пароль у об'єкті user тепер відповідає новому
        BCrypt.Net.BCrypt.Verify(newPassword, user.PasswordHash).Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenOldPasswordIsIncorrect()
    {
        // Arrange
        var userId = 1;
        var user = new User { Id = userId, PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectOldPassword") };

        _jwtValidatorMock.Setup(x => x.GetUserIdFromToken(It.IsAny<string>())).Returns(userId);
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);

        var command = new ChangePasswordCommand 
        { 
            Token = "token", 
            OldPassword = "WrongOldPassword", 
            NewPassword = "NewPassword123" 
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Errors.Should().Contain("Incorrect old password");
        _userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
    }
}