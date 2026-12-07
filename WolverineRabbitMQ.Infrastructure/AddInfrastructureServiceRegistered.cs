using Microsoft.Extensions.DependencyInjection;
using WolverineRabbitMQ.Application.Interfaces.Repositories;
using WolverineRabbitMQ.Infrastructure.Repositories;
using WolverineRabbitMQ.Infrastructure.UnitOfWorks;

namespace WolverineRabbitMQ.Infrastructure
{
    public static class AddInfrastructureServiceRegistered
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }
    }
}
