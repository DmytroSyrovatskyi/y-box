using FluentAssertions;
using Xunit;
using y_box.Application.Users.Commands.ChangePassword;

namespace Application.UnitTests.Users.Commands;

public class ChangePasswordCommandValidatorTests
{
    private readonly ChangePasswordCommandValidator _validator;

    public ChangePasswordCommandValidatorTests()
    {
        _validator = new ChangePasswordCommandValidator();
    }

    [Fact]
    public void Validator_ShouldHaveError_WhenPasswordsDoNotMatch()
    {
        // Arrange
        var command = new ChangePasswordCommand 
        { 
            NewPassword = "Password123", 
            ConfirmPassword = "DifferentPassword" 
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.ErrorMessage == "Passwords do not match");
    }

    [Fact]
    public void Validator_ShouldHaveError_WhenPasswordIsTooShort()
    {
        // Arrange
        var command = new ChangePasswordCommand { NewPassword = "123", ConfirmPassword = "123" };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "NewPassword");
    }
}