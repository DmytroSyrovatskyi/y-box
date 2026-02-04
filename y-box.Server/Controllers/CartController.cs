using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.EntityFrameworkCore.Diagnostics;
using y_box.Application.Carts.Command;
using y_box.Application.Interfaces;
using y_box.Application.Carts.DTOs;

namespace y_box.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICartService _cartService;
    private readonly IJwtValidator _tokenValidator;

    public CartController(
        IMediator mediator,
        ICartService cartService,
        IJwtValidator tokenValidator)
    {
        _mediator = mediator;
        _cartService = cartService;
        _tokenValidator = tokenValidator;
    }

    [HttpPost("get-cart")]
    public async Task<IActionResult> GetFullCart([FromBody] CartRequestDto request)
    {
        // Security check: Ensures the user session is active and the token hasn't been tampered with
        if (!await _tokenValidator.IsValidAsync(request.Token))
            return Unauthorized();

        // Business Logic: Retrieves the list of products associated with the user identified by the token
        var products = await _cartService.GetProductsInUserCartAsync(request.Token);
        return Ok(products);
    }

    [HttpPost("remove")]
    public async Task<IActionResult> RemoveFromCart([FromBody] RemoveProductFromCartDto request)
    {
        if (!await _tokenValidator.IsValidAsync(request.Token))
            return Unauthorized();
            
        // Data integrity: Attempts to remove a specific product and returns 404 if the link or item doesn't exist
        var success = await _cartService.RemoveProductFromCartAsync(request.Token, request.IdProduct);
        if (!success)
            return NotFound();

        return Ok();
    }

    [HttpPost("clear")]
    public async Task<IActionResult> ClearCart([FromBody] CartRequestDto command)
    {
        if (!await _tokenValidator.IsValidAsync(command.Token))
            return Unauthorized();

        // Action: Performs a bulk deletion of all items in the specific user's cart
        var success = await _cartService.ClearCartAsync(command.Token);
        if (!success)
            return NotFound();

        return Ok();
    }
    
    [HttpPost("add")]
    public async Task<IActionResult> AddToCart([FromBody] AddCartCommand command)
    {
        // CQRS Pattern: Delegates the complexity of adding items (checking stock, merging duplicates) to a specific handler
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}