using FirstApplication.Models;
using MediatR;

namespace FirstApplication.Features.Tasks.Queries.GetTaskById
{
    public record GetTaskByIdQuery(int Id) : IRequest<Todo?>;
    
}
