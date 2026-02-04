using FluentValidation;

namespace y_box.Application.Users.Commands.ChangePassword;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
        
        RuleFor(x => x.OldPassword).NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty().MinimumLength(6).WithMessage("Password must contain an uppercase letter");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword)
            .WithMessage("Passwords do not match");
    }
}