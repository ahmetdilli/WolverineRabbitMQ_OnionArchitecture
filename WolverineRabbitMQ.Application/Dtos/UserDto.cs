using WolverineRabbitMQ.Domain.Abstractions;

namespace WolverineRabbitMQ.Application.Dtos
{
    public class UserDto : Entity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
    }
}
