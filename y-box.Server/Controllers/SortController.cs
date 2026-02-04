using MediatR;
using Microsoft.AspNetCore.Mvc;
using y_box.Application.Products.Queries;

[ApiController]
// Explicit routing to match the frontend expectations for filtering operations
[Route("api/sort")] 
public class SortController : ControllerBase
{
    private readonly IMediator _mediator;

    public SortController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> SortProducts(
        [FromQuery] string category,
        // Using a Dictionary to handle dynamic filter keys (e.g., Brand, Memory) and multiple selected values
        [FromBody] Dictionary<string, List<string>> filters)
    {
        // Coordination: Maps query parameters and JSON body into a single MediatR query for complex processing
        var result = await _mediator.Send(new SortProductsQuery(category, filters));
        
        return Ok(result);
    }
}