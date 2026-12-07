using WolverineRabbitMQ.Application.Interfaces.Repositories;
using WolverineRabbitMQ.Domain.Models;
using WolverineRabbitMQ.Infrastructure.DBContext;

namespace WolverineRabbitMQ.Infrastructure.Repositories
{
    public sealed class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDBContext context) : base(context)
        {
            
        }
    }
}
