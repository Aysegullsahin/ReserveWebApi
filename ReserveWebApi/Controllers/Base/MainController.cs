using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reservation.Api.Functions;
using Reservation.BLL.Service.Abstract.Base;
using Reservation.Model.Enums;
using Reservation.Model.Models.Base;
using System.Security.Claims;

namespace Reservation.Api.Controllers.Base
{
    [Route("[controller]/[action]")]
    [ApiController]
    [TokenAuthorize]
    public class MainController<TEntity> : ControllerBase where TEntity : BaseEntity
    {
        private readonly IBaseService<TEntity> _service;

        public MainController()
        {
            
        }
        public MainController(IBaseService<TEntity> service)
        {
            _service = service;
        }


        [Authorize]
        protected RoleEnum GetRole()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            Enum.TryParse(role, out RoleEnum roleEnum);
            return roleEnum;
        }


    }
}
