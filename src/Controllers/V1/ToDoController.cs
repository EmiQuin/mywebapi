using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;

namespace mywebapi.Controllers.V1;

[ApiController]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class ToDoController : ControllerBase
{
    [HttpGet]
    [Route("GetNextItem")]
    public ActionResult<ToDoItem> GetNextItem()
    {
        return NotFound();
    }
}