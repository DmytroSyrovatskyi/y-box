using MediatR;
using y_box.Domain.Entities;
using y_box.Application.Users.DTOs;
using y_box.Application.Interfaces;

namespace y_box.Application.Users.Commands.UserData;

public class UserDataCommandHandler : IRequestHandler<UserDataCommand, UserDataResult> 
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtValidator _jwtValidator;

    public UserDataCommandHandler(IUserRepository userRepository, IJwtValidator jwtValidator)
    {
        _userRepository = userRepository;
        _jwtValidator = jwtValidator;
    }

    public async Task<UserDataResult> Handle(UserDataCommand request, CancellationToken cancellationToken)
    {
        // 1. Identity Recovery: Extract user ID from JWT claims
        int? userId = _jwtValidator.GetUserIdFromToken(request.Token);

        if (!userId.HasValue)
            return UserDataResult.Failure("Invalid or expired token");

        // 2. Data Retrieval: Fetch full user entity from DB
        var user = await _userRepository.GetByIdAsync(userId.Value);

        if (user == null)
            return UserDataResult.Failure("User not found");

        // 3. Transformation: Map domain entity to a safe DTO to avoid exposing sensitive fields like PasswordHash
        var dto = new UserDataDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber
        };

        return UserDataResult.SuccessResult(dto);
    }
}