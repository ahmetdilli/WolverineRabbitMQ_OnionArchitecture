using Wolverine;
using WolverineRabbitMQ.API.Interfaces;
using WolverineRabbitMQ.Application.Dtos;
using WolverineRabbitMQ.Application.Interfaces.Repositories;
using WolverineRabbitMQ.Application.Users;
using WolverineRabbitMQ.Domain.Models;

namespace WolverineRabbitMQ.API.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public IMessageBus _messageBus { get; }

        public UserService(IUnitOfWork unitOfWork, IMessageBus messageBus)
        {
            _unitOfWork = unitOfWork;
            _messageBus = messageBus;
        }

        public async Task<List<User>> GetUsers() 
        {
            var userList = await _unitOfWork.Repository<User>().GetAllAsync();

            return userList;
        }
        
        public async Task<Guid> AddUser(UserCreateCommand userCreate) 
        {
            var res = await _messageBus.InvokeAsync<Guid>(userCreate, new CancellationToken());

            return res;
        }
    }
}
