using Reservation.BLL.Service.Abstract.Base;
using Reservation.Model.DTO;
using Reservation.Model.Models;

namespace Reservation.BLL.Service.Abstract
{
    public interface IReserveService : IBaseService<Reserve>
    {
        Task<DataResult<ReserveDto_S>> HoldReservationAsync(Reserve reserve);

        Task<DataResult<ReserveDto_S>> ConfirmReservationAsync(int reservationId);
    }
}
