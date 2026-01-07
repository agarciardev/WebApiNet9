namespace Scholaria.WebApi.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("Demo")]
public class DemoController : ControllerBase
{
    [HttpGet("hello")]
    public IActionResult Hello()
    {
        return Ok("Hello, Scholaria!");
    }
}