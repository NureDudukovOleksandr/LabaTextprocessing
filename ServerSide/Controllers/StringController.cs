using Microsoft.AspNetCore.Mvc;
using StringLibrary; 

namespace ServerSide.Controllers;

[ApiController]
[Route("[controller]")]
public class StringController : ControllerBase
{
    
    private readonly StringClass _logic;

    public StringController(StringClass logic)
    {
        _logic = logic;
    }

    [HttpGet]
    public IActionResult Get(string value)
    {
        
        var result = _logic.ProcessHex(value);
        return Ok(result);
    }
}