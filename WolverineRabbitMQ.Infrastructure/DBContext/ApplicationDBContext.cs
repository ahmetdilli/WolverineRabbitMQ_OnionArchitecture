using Microsoft.EntityFrameworkCore;
using WolverineRabbitMQ.Domain.Models;

namespace WolverineRabbitMQ.Infrastructure.DBContext
{
    public sealed class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
    }
}
