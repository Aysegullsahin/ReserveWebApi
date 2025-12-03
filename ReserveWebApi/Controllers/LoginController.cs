using Microsoft.AspNetCore.Mvc;
using Reservation.Api.Functions;
using Reservation.BLL.Service.Abstract;
using Reservation.Model.DTO;

namespace Reservation.Api.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private IUserService _userService;

        public LoginController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] RequestLogin user)
        {
            return GeneralFunctions.StatusCodeResult(this, await _userService.Login(user));
        }



    }
}
