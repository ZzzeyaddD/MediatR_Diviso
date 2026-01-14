using FirstApplication.Data;
using FirstApplication.Features.Tasks.CreateTask;
using Microsoft.AspNetCore.Mvc;
using FirstApplication.Features.Tasks.Queries.GetAllTasks;
using FirstApplication.Features.Tasks.Queries.GetTaskById;
using FirstApplication.Models;
using MediatR;


namespace FirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class TodosController : ControllerBase
{
    private readonly ISender _sender;
    private readonly AppDbContext _db;

    public TodosController(ISender sender, AppDbContext db)
    {
        _sender = sender;
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<Todo>> Create(CreateTask command)
    {
        var Id = await _sender.Send(command);

        return Ok(Id);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Todo>> GetById(int id)
    {
        var Id = await _sender.Send(new GetTaskByIdQuery(id));
        if (Id == null)
        {
            return NotFound();
        }
        return Ok(Id);
    }
    

    [HttpGet]
    public async Task<ActionResult<List<Todo>>> GetAll()
    {
        var todos = await _sender.Send(new GetTasksQuery());
        return Ok(todos);
    }

    



}