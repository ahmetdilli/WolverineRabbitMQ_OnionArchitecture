using WolverineRabbitMQ.Application.Dtos;
using WolverineRabbitMQ.Application.Users;
using WolverineRabbitMQ.Domain.Models;

namespace WolverineRabbitMQ.API.Interfaces
{
    public interface IUserService
    {
        Task<List<User>> GetUsers();
        Task<Guid> AddUser(UserCreateCommand userCreate);
    }
}
