using MediatR;
using Microsoft.AspNetCore.Mvc;
using y_box.Application.Interfaces;
using y_box.Application.Products.Queries;
using y_box.Domain.Entities;
using y_box.Application.Admin.Commands.Products;
using y_box.Application.Common.DTOs;
using y_box.Application.Admin.Commands.Users.Commands.Orders;

namespace y_box.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IJwtValidator _tokenValidator;

    public AdminController(IMediator mediator, IJwtValidator tokenValidator)
    {
        _mediator = mediator;
        _tokenValidator = tokenValidator;
    }
    
    // Verifies if the current user has administrative privileges via JWT roles
    [HttpGet("verify-admin")]
    public async Task<IActionResult> VerifyAdmin()
    {
        var authHeader = Request.Headers["Authorization"].ToString();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            return Unauthorized(new { message = "Token missing" });

        var token = authHeader.Replace("Bearer ", "");

        // Validate token lifetime and signature integrity
        if (!await _tokenValidator.IsValidAsync(token))
            return Unauthorized(new { message = "Invalid token" });

        // Extract and check role from JWT claims
        var role = _tokenValidator.GetRoleFromToken(token);
        return string.Equals(role, "ADMIN", StringComparison.OrdinalIgnoreCase) 
            ? Ok(new { isAdmin = true }) 
            : Forbid();
    }

    // Retrieves products filtered by category using MediatR Query
    [HttpGet("products")]
    public async Task<IActionResult> GetProducts([FromQuery] string category)
    {
        if (string.IsNullOrEmpty(category))
            return BadRequest(new { message = "Category required" });

        var result = await _mediator.Send(new GetProductsByCategoryQuery { Category = category.ToLower() });
        return Ok(result);
    }

    // Deletes a product; authorization is handled by AdminAuthorizationBehavior via Token property
    [HttpDelete("products/{id}")]
    public async Task<IActionResult> DeleteProduct(int id, [FromQuery] string category)
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var result = await _mediator.Send(new DeleteProductCommand(id, category, token));

        return result.Success ? Ok(result) : BadRequest(result);
    }

    // Updates existing product details after validating ID consistency
    [HttpPut("update-product/{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
    {
        // Validate that the ID in the URL matches the object ID
        if (id != product.Id) return BadRequest(StatusResult.Failure("ID mismatch"));

        // Extract token from Authorization header
        var authHeader = Request.Headers["Authorization"].ToString();
        var token = authHeader.Replace("Bearer ", "");

        // Pass both the product and the token to the command
        var result = await _mediator.Send(new UpdateProductCommand(product, token));

        return result.Success ? Ok(result) : BadRequest(result);
    }

    // Creates a new product with images; uses pipeline behavior for admin check
    [HttpPost("add-product")]
    public async Task<IActionResult> AddProduct(
        [FromForm] string productName,
        [FromForm] decimal price,
        [FromForm] int stock,
        [FromForm] string category,
        [FromForm] string specifications,
        [FromForm] string description,
        List<IFormFile> images)
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

        // Mapping form data and token to the command object
        var command = new AddProductCommand(
            productName, 
            price, 
            stock, 
            category, 
            specifications,
            description, 
            token, 
            images
        );

        var result = await _mediator.Send(command);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // Fetches all system orders for administrative review
    [HttpGet("orders")]
    public async Task<IActionResult> GetAllOrders()
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var result = await _mediator.Send(new AdminGetOrdersCommand { Token = token });

        return result.Success ? Ok(result.Data) : Unauthorized(result);
    }

    // Updates order status (e.g., Pending to Shipped)
    [HttpPatch("orders/{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var result = await _mediator.Send(new AdminUpdateOrderCommand 
        { 
            Token = token, OrderId = id, Status = request.Status 
        });

        return result.Success ? Ok(result) : BadRequest(result);
    }

    public class UpdateStatusRequest { public int Status { get; set; } }
}