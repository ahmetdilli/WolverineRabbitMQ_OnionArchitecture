using Microsoft.AspNetCore.Mvc;
using WolverineRabbitMQ.API.Interfaces;
using WolverineRabbitMQ.Application.Users;

namespace WolverineRabbitMQ.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {

            var res = await _userService.GetUsers();

            return Ok(res);
        }
        
        [HttpPost("add")]
        public async Task<IActionResult> AddUser([FromBody] UserCreateCommand request)
        {

            var res = await _userService.AddUser(request);

            return Ok(res);
        }
    }
}
