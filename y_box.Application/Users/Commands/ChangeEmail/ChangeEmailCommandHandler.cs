using MediatR;
using y_box.Application.Interfaces;
using y_box.Application.Common.DTOs;

namespace y_box.Application.Users.Commands.ChangeEmail;

public class ChangeEmailCommandHandler : IRequestHandler<ChangeEmailCommand, StatusResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtValidator _jwtValidator;

    public ChangeEmailCommandHandler(IUserRepository userRepository, IJwtValidator jwtValidator)
    {
        _userRepository = userRepository;
        _jwtValidator = jwtValidator;
    }

    public async Task<StatusResult> Handle(ChangeEmailCommand request, CancellationToken cancellationToken)
    {
        // 1. Extract User ID from the JWT token
        var userId = _jwtValidator.GetUserIdFromToken(request.Token);
        if (userId == null)
        {
            return new StatusResult 
            { 
                Success = false, 
                Errors = new List<string> { "Invalid or expired token" } 
            };
        }

        // 2. Check if the new email is already taken by another user
        var existingUser = await _userRepository.GetByEmailAsync(request.NewEmail);
        if (existingUser != null && existingUser.Id != userId)
        {
            return new StatusResult 
            { 
                Success = false, 
                Errors = new List<string> { "This email is already in use" } 
            };
        }

        // 3. Retrieve the current user
        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null)
        {
            return new StatusResult 
            { 
                Success = false, 
                Errors = new List<string> { "User not found" } 
            };
        }

        // 4. Update the email address
        user.Email = request.NewEmail.ToLowerInvariant();

        // 5. Save changes to the database
        await _userRepository.UpdateAsync(user);

        return new StatusResult 
        { 
            Success = true,
            Errors = new List<string>() 
        };
    }
}