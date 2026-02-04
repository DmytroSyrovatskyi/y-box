using MediatR;
using y_box.Application.Interfaces;
using y_box.Application.Common.DTOs;

namespace y_box.Application.Users.Commands.ChangePassword;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, StatusResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtValidator _jwtValidator;

    public ChangePasswordCommandHandler(IUserRepository userRepository, IJwtValidator jwtValidator)
    {
        _userRepository = userRepository;
        _jwtValidator = jwtValidator;
    }

    public async Task<StatusResult> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        // 1. Identity Identification: Extracting the unique User ID from the JWT claims to ensure the request is personalized
        var userId = _jwtValidator.GetUserIdFromToken(request.Token);
        if (userId == null) return StatusResult.Failure("Invalid token");

        // 2. State Retrieval: Loading the full user entity from the database to access the stored password hash
        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null) return StatusResult.Failure("User not found");

        // 3. Cryptographic Verification: Using BCrypt to safely compare the provided plain-text old password 
        // with the salted hash stored in the database. This prevents plain-text password exposure.
        if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, user.PasswordHash))
        {
            return StatusResult.Failure("Incorrect old password");
        }

        // 4. Domain-Driven Design (DDD) Approach: Instead of manually setting properties, 
        // we call a domain method 'UpdatePassword' which may contain internal validation or hashing logic.
        user.UpdatePassword(request.NewPassword);
        
        // Persistence: Synchronizing the modified state of the User entity back to the data store
        await _userRepository.UpdateAsync(user);

        return StatusResult.SuccessResult();
    }
}