using Wolverine;
using WolverineRabbitMQ.Application.Interfaces.Repositories;
using WolverineRabbitMQ.Domain.Models;

namespace WolverineRabbitMQ.Application.Users
{
    public sealed record UserCreateCommand(string FirstName, string LastName, string Email);

    public sealed class UserCreateCommandHandler(IUserRepository userRepository, IMessageBus messageBus, IUnitOfWork unitOfWork)
    {

        public async Task<Guid> Handle(UserCreateCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email
            };

            await userRepository.AddAsync(user, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            //Burada wolverine ile araya girip bu mesajı RabbitMQ ya iletiyoruz Daha sonrada buradaki que yu dinleyip hemen onu mail olarak iletiyoruz!
            await messageBus.PublishAsync(new UserRegistered(request.Email));


            return user.Id;

        }

    }
}
