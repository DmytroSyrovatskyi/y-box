using MediatR;
using y_box.Application.Interfaces;
using y_box.Application.Common.DTOs;

namespace y_box.Application.Users.Commands.ChangeUserNameOrPhoneNumber;

public class ChangeNameNumberCommandHandler : IRequestHandler<ChangeNameNumberCommand, StatusResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtValidator _jwtValidator;

    public ChangeNameNumberCommandHandler(IUserRepository userRepository, IJwtValidator jwtValidator)
    {
        _userRepository = userRepository;
        _jwtValidator = jwtValidator;
    }

    public async Task<StatusResult> Handle(ChangeNameNumberCommand request, CancellationToken cancellationToken)
    {
        // 1. Extract the User ID from the provided JWT token
        var userId = _jwtValidator.GetUserIdFromToken(request.Token);
        if (userId == null)
        {
            return new StatusResult 
            { 
                Success = false, 
                Errors = new List<string> { "Invalid or expired token" } 
            };
        }

        // 2. Fetch the user entity from the repository
        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null)
        {
            return new StatusResult 
            { 
                Success = false, 
                Errors = new List<string> { "User not found" } 
            };
        }

        // 3. Update the user properties
        user.Username = request.Username; 
        user.PhoneNumber = request.PhoneNumber;

        // 4. Persist changes to the database
        await _userRepository.UpdateAsync(user);

        return new StatusResult 
        { 
            Success = true,
            Errors = new List<string>() 
        };
    }
}