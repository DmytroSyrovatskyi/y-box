using MediatR;
using Microsoft.AspNetCore.Mvc;
using y_box.Application.Users.Commands.LoginRegistrUser;
using y_box.Application.Users.Commands.ChangeEmail;
using y_box.Application.Users.Commands.ChangePassword;
using y_box.Application.Users.Commands.ChangeUserNameOrPhoneNumber;
using y_box.Application.Users.Commands.DeleteUser;
using y_box.Application.Users.Commands.UserData;
using y_box.Application.Users.Commands;
using y_box.Application.Orders.Commands;
using y_box.Application.Interfaces;
using y_box.Application.Users.DTOs;

namespace y_box.Server.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IJwtValidator _tokenValidator;

    public UsersController(IMediator mediator, IJwtValidator tokenValidator)
    {
        _mediator = mediator;
        _tokenValidator = tokenValidator;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
    {
        // Authentication entry point: returns a JWT token if credentials are valid
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Registr([FromBody] RegisterUserCommand command)
    {
        // Account creation logic: delegates validation and storage to the Mediator handler
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders()
    {
        var token = GetTokenFromHeader();
        if (string.IsNullOrEmpty(token)) return Unauthorized("Token is missing");

        // Identity Verification: Ensures the session is still active before fetching sensitive order history
        if (!await _tokenValidator.IsValidAsync(token))
            return Unauthorized("Invalid token");

        var command = new OrdersUserCommand { Token = token };
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var token = GetTokenFromHeader();
        if (string.IsNullOrEmpty(token)) return Unauthorized("Token is missing");

        // Fetches comprehensive user profile data based on the unique ID embedded in the token
        var command = new UserDataCommand { Token = token };
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("createOrder")]
    public async Task<IActionResult> CreateOrder([FromBody] AddOrdersCommand command)
    {
        // Transaction safety: attaches the user's identity from the header to the order command
        command.Token = GetTokenFromHeader();
        if (string.IsNullOrEmpty(command.Token)) return Unauthorized("Token is missing");

        var result = await _mediator.Send(command);
        return Ok(result);
    }


    [HttpDelete("deleteUser")]
    public async Task<IActionResult> DeleteUser()
    {
        var token = GetTokenFromHeader();
        if (string.IsNullOrEmpty(token)) return Unauthorized("Token is missing");

        // Destructive action: permanently removes user records based on the validated token
        var command = new DeleteUserCommand { Token = token };
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("changePassword")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
    {
        command.Token = GetTokenFromHeader();
        Console.WriteLine("START CHANGE PASSWORD");
        if (string.IsNullOrEmpty(command.Token)) return Unauthorized("Token is missing");

        // Sensitive operation: updates security credentials; returns BadRequest on validation failure
        var result = await _mediator.Send(command);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("changeEmail")]
    public async Task<IActionResult> ChangeEmail([FromBody] ChangeEmailCommand command)
    {
        command.Token = GetTokenFromHeader();
        if (string.IsNullOrEmpty(command.Token)) return Unauthorized("Token is missing");

        var result = await _mediator.Send(command);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("changeInfo")]
    public async Task<IActionResult> ChangeNameNumber([FromBody] ChangeNameNumberCommand command)
    {
        // Profile update: allows modification of non-sensitive information like name or phone
        command.Token = GetTokenFromHeader();
        if (string.IsNullOrEmpty(command.Token)) return Unauthorized("Token is missing");

        var result = await _mediator.Send(command);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // Encapsulation: Common logic for extracting and cleaning the JWT from the Authorization header
    private string? GetTokenFromHeader()
    {
        var authHeader = Request.Headers["Authorization"].ToString();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            return null;

        return authHeader.Substring("Bearer ".Length).Trim();
    }
}