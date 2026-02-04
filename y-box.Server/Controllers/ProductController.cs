using MediatR;
using Microsoft.AspNetCore.Mvc;
using y_box.Application.Products.Queries;

namespace y_box.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string category)
    {
        try
        {
            //takes a products from the database by category (without pages)
            var result = await _mediator.Send(new GetProductsByCategoryQuery { Category = category });
            return Ok(result);
        }
        catch (NotImplementedException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Internal server error", details = ex.Message });
        }
    }

}