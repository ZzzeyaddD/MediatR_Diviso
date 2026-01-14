using FirstApplication.Data;
using FirstApplication.Models;
using MediatR;

namespace FirstApplication.Features.Tasks.Queries.GetTaskById
{
    public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, Todo?>
    {
        private readonly AppDbContext _db;

        public GetTaskByIdQueryHandler(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Todo?> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var todo = await _db.Todos.FindAsync(request.Id);
            return todo;
        }

    }
}
