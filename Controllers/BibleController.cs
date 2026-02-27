using Microsoft.AspNetCore.Mvc;

namespace BibleApi.Controllers;

[ApiController]
[Route("[controller]")]
public class BibleController : ControllerBase
{
    [HttpGet("characters")]
    public IActionResult GetMockCharacters()
    {
        var characters = new[]
        {
            new { Name = "Moses", Book = "Exodus", Role = "Leader" },
            new { Name = "David", Book = "1 Samuel", Role = "King" },
            new { Name = "Jesus", Book = "Matthew", Role = "Savior" }
        };

        return Ok(characters);
    }
}