using WolverineRabbitMQ.Domain.Abstractions;

namespace WolverineRabbitMQ.Domain.Models
{
    public sealed class User : Entity
    {
        public User()
        {
            Id = Guid.CreateVersion7();
        }
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
