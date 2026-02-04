using MediatR;
using y_box.Application.Interfaces;
using y_box.Application.Users.DTOs;

namespace y_box.Application.Users.Commands.LoginRegistrUser;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public LoginUserCommandHandler(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<AuthResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        // Normalize email to ensure consistency during lookup
        var normalizedEmail = request.Email.ToLowerInvariant();

        // 1. Attempt to find the user by email
        var user = await _userRepository.GetByEmailAsync(normalizedEmail);
    
        // If user is not found, return a failed result immediately
        if (user == null)
        {
            return AuthResult.Failure("Invalid credentials");
        }

        // 2. Verify the provided password against the stored hash
        // We use BCrypt to securely compare the plain text password with the hash
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return AuthResult.Failure("Invalid credentials");
        }

        // 3. If credentials are valid, generate a JWT token
        var token = _jwtService.GenerateToken(user.Id, user.Email, user.Role);
    
        // Return a successful result containing the token and username
        return AuthResult.SuccessResult(token, user.Username);
    }
}