namespace WolverineRabbitMQ.Domain.Abstractions
{
    public abstract class Entity
    {
        public Entity() { }

        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
