using MediatR;

namespace FirstApplication.Features.Tasks.CreateTask
{
    public record CreateTask(String Title, Boolean IsCompleted) :  IRequest<int>;
    
}
