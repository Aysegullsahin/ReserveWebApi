using Microsoft.AspNetCore.Mvc;
using Reservation.Api.Controllers.Base;
using Reservation.Api.Functions;
using Reservation.BLL.Service.Abstract;
using Reservation.Model.Enums;
using Reservation.Model.Models;

namespace Reservation.Api.Controllers
{
    public class EventController : MainController<Event>
    {
        private IEventService _eventService;

        public EventController(IEventService eventService)
        {
            _eventService = eventService;   
        }

        [HttpPost]
        [TokenAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> Add([FromBody] Event events)
        {
            return GeneralFunctions.StatusCodeResult(this, await _eventService.AddAsync(events));
        }

        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            return GeneralFunctions.StatusCodeResult(this, await _eventService.GetListEventAsync());
        }

    }
}
