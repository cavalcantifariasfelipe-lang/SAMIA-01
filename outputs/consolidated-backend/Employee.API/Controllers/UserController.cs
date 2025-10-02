using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Employee.Application.Users.Models;
using Employee.Application.Users.Services;
using Employee.Domain.SeedWork;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService, INotification notification) : base(notification)
        {
            _userService = userService;
        }

        // GET: api/user
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Response(await _userService.GetAsync());
        }

        // GET: api/user/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            return Response(await _userService.GetAsync(id));
        }

        // POST: api/user
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserRequest userRequest)
        {
            return Response(await _userService.AddAsync(userRequest));
        }

        // PUT: api/user/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UserRequest userRequest)
        {
            return Response(await _userService.UpdateAsync(id, userRequest));
        }

        // DELETE: api/user/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Response(await _userService.DeleteAsync(id));
        }
    }
}
