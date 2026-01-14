using MediatR;
using FirstApplication.Models;

namespace FirstApplication.Features.Tasks.Queries.GetAllTasks;

public record GetTasksQuery() : IRequest<List<Todo>>;
