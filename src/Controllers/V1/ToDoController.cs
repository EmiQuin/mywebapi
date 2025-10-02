using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using mywebapi.Models;
using mywebapi.Database;

namespace mywebapi.Controllers.V1;

[ApiController]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class ToDoController : ControllerBase
{
    private ToDoContext _context;
    public ToDoController(ToDoContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Route("GetNextItem")]
    public async Task<ActionResult<ToDoItem>> GetNextTask()
    {
        await Task.Delay(10);

        if (_context.ToDoItems == null || _context.ToDoItems.Count() == 0)
        {
            return NotFound("No to do items found.");
        }

        return Ok(_context.ToDoItems.First());
    }

    [HttpPost]
    [Route("AddToDo")]
    public async Task<ActionResult<ToDoItem>> AddNewTask(ToDoItem toDoItem)
    {
        _context.ToDoItems.Add(toDoItem);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetNextTask), new { id = toDoItem.Title }, toDoItem);
    }
}