using Microsoft.AspNetCore.Mvc;
using Employee.Domain.SeedWork;

namespace Employee.API.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected readonly INotification _notification;

        public BaseController(INotification notification)
        {
            _notification = notification;
        }

        protected IActionResult Response<T>(T result)
        {
            if (_notification.PossuiNotificacoes())
            {
                return BadRequest(new { errors = _notification.ObterNotificacoes() });
            }
            return Ok(result);
        }
    }
}
