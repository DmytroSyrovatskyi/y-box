using MediatR;
using y_box.Application.Common.DTOs;
using y_box.Application.Interfaces;

namespace y_box.Application.Users.Commands.DeleteUser;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, StatusResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtValidator _jwtValidator;

    public DeleteUserCommandHandler(IUserRepository userRepository, IJwtValidator tokenValidator)
    {
        _userRepository = userRepository;
        _jwtValidator = tokenValidator;
    }

    public async Task<StatusResult> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Token Validation: Ensures the JWT is structurally sound, not expired, and has a valid signature.
        var isValid = await _jwtValidator.IsValidAsync(request.Token);
        if (!isValid) 
            return StatusResult.Failure("Invalid or expired token");

        // Identity Extraction: Retrieves the unique identifier stored in the token's claims.
        var userId = _jwtValidator.GetUserIdFromToken(request.Token);
        if (userId == null) 
            return StatusResult.Failure("Invalid token data");

        // 2. Resource Deletion: Calls the repository to remove the user record from the database.
        // The repository typically returns the deleted entity or null if the record wasn't found.
        var user = await _userRepository.DeleteAsync(userId.Value);
        if (user == null) 
            return StatusResult.Failure("User not found");

        // 3. Response: Confirms the permanent removal of the account.
        return StatusResult.SuccessResult();
    }
}