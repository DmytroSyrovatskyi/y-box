using MediatR;
using y_box.Application.Interfaces;
using y_box.Application.Users.Commands;
using y_box.Application.Users.DTOs;
using y_box.Domain.Entities;
using BCrypt.Net;

namespace y_box.Application.Users.Commands.LoginRegistrUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public RegisterUserCommandHandler(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<AuthResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Data Normalization: Converts the email to lowercase to prevent duplicate accounts 
        // with the same address but different casing (e.g., User@Ex.com vs user@ex.com).
        var normalizedEmail = request.Email.ToLowerInvariant();

        // 2. Uniqueness Check: Queries the database to ensure the email isn't already registered, 
        // maintaining the integrity of the user identity system.
        var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (existingUser != null)
            return AuthResult.Failure("User with this email already exists");

        // 3. Security: Hashes the plain-text password using a work-factor based algorithm (BCrypt). 
        // This ensures that even if the database is leaked, the actual passwords remain protected.
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        // 4. Entity Mapping: Transforming the command request data into a domain User entity 
        // and assigning a default "User" role for basic access control.
        var user = new User
        {
            Username = request.Username,
            Email = normalizedEmail,
            PasswordHash = passwordHash,
            PhoneNumber = request.PhoneNumber,
            Role = "User"
        };

        // 5. Persistence: Saving the new user to the data store to generate a unique database ID.
        await _userRepository.AddAsync(user);

        // 6. Seamless Experience: Automatically generates a JWT (JSON Web Token) using the newly created 
        // user details, allowing the user to be logged in immediately after registration without re-entering credentials.
        var token = _jwtService.GenerateToken(user.Id, user.Email,  user.Role);

        return AuthResult.SuccessResult(token, user.Username);
    }
}