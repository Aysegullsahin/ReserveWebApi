using Microsoft.AspNetCore.Mvc;
using Reservation.Api.Controllers.Base;
using Reservation.Api.Functions;
using Reservation.BLL.Service.Abstract;
using Reservation.Model.DTO;
using Reservation.Model.Models;

namespace Reservation.Api.Controllers
{
    public class ReserveController : MainController<Reserve>
    {
        private IReserveService _reserveService;
        public ReserveController(IReserveService reserveService)
        {
            _reserveService = reserveService;
        }

        [HttpPost]
        public async Task<IActionResult> HoldReservationAsync([FromBody] Reserve reserve)
        { 
            var response = await _reserveService.HoldReservationAsync(reserve);
            return GeneralFunctions.StatusCodeResult(this, response);
        }
     
        [HttpPost]
        public async Task<IActionResult> ConfirmReservationAsync([FromQuery] int reservationId)
        {        
            var response = await _reserveService.ConfirmReservationAsync(reservationId);
      
            return GeneralFunctions.StatusCodeResult(this, response);
        }
    }
}
