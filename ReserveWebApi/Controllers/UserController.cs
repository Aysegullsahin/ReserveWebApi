using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reservation.Api.Functions;
using Reservation.BLL.Service.Abstract;
using Reservation.Model.DTO;
using Reservation.Model.Enums;
using Reservation.Model.Models;
using System.Security.Claims;

namespace Reservation.Api.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpPost]
        public async Task<IActionResult> LoginAsync([FromBody] RequestLogin user)
        {
            return GeneralFunctions.StatusCodeResult(this, await _userService.Login(user));
        }


        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] User user)
        {
            return GeneralFunctions.StatusCodeResult(this, await _userService.AddAsync(user));
        }

        [HttpGet]
        [TokenAuthorize]
        public async Task<IActionResult> GetAsync([FromQuery] int id)
        {
            return Ok();
         //   return GeneralFunctions.StatusCodeResult(this, await _userService.AddAsync(user));
        }

    }
}
