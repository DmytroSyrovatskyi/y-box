using MediatR;
using Microsoft.AspNetCore.Mvc;
using y_box.Application.Products.Queries;

namespace y_box.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductPageController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductPageController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Changed to GET to follow RESTful principles for data retrieval
        [HttpGet] 
        public async Task<IActionResult> GetProductDetails(
            [FromQuery] string category,
            [FromQuery] int IdPage
        )
        {
            // Debugging: Temporary console output to verify incoming query parameters
            Console.WriteLine($"Fetching Details: Category={category}, Id={IdPage}");

            // Domain Logic: Resolves the specific product using its unique ID and category context
            var result = await _mediator.Send(new GetProductByIdQuery
            {
                Category = category,
                Id = IdPage.ToString()
            });

            // Error Handling: Returns a 404 status if the product is missing or the category is invalid
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}