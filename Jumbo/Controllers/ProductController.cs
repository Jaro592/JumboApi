using Microsoft.AspNetCore.Mvc;

namespace Jumbo.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsApiController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        var products = new[]
        {
            new { Id = 1, Name = "Melk", Price = 1.29 },
            new { Id = 2, Name = "Brood", Price = 2.49 },
        };
        return Ok(products);
    }
}