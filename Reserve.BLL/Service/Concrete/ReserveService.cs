using Reservation.BLL.Service.Abstract;
using Reservation.BLL.Service.Concrete.Base;
using Reservation.DAL.UoW.Abstract;
using Reservation.Model.DTO;
using Reservation.Model.Enums;
using Reservation.Model.Models;

namespace Reservation.BLL.Service.Concrete
{
    public class ReserveService : BaseService<Reserve>, IReserveService
    {
        public ReserveService(IUnitOfWork uow) : base(uow)
        {
        }

        public async Task<DataResult<ReserveDto_S>> HoldReservationAsync(Reserve reserve)
        {
            DataResult<ReserveDto_S> responseData = new();
            int holdExpireMinutes = 5;
            reserve.HoldExpiresAt = DateTime.UtcNow.AddMinutes(holdExpireMinutes);
            reserve.ReservationStatus = ReservationStatusEnum.Hold;
    
            var result = await _uow.HoldReservationAsync(reserve);
            if(result. Success)
                Hangfire.BackgroundJob.Schedule<ReserveService>(
                    x => x.CheckHoldExpiration(result.Data.Id),
                    TimeSpan.FromMinutes(holdExpireMinutes)
                );
           return new()
            {
                Data = new ReserveDto_S() { ReservationId = result.Data.Id },
                StatusCode = result.StatusCode,
                Message = result.Message
            }; ;
        }

        public async Task<DataResult<ReserveDto_S>> ConfirmReservationAsync(int reservationId)
        {
            DataResult<ReserveDto_S> dataResult = new();

            var result = await _uow.reserveRepository.GetByIdAsync(reservationId);

            if (result.Data == null)   
                return new()
                {
                    Data = new ReserveDto_S() { ReservationId = reservationId },
                    StatusCode = result.StatusCode,
                    Message = result.Message
                };
         
            result.Data.ReservationStatus = ReservationStatusEnum.Confirmed;

            var response = await _uow.reserveRepository.CrudAsync(result.Data, EntityStateEnum.Update);  
            return new()
            {
                Data = new ReserveDto_S() { ReservationId = reservationId },
                StatusCode = response.StatusCode,
                Message = response.Message
            }; ;
        }


        public async Task CheckHoldExpiration(int reservationId)
        {
            var responseData = await _uow.reserveRepository.GetByIdAsync(reservationId);

            var reservation = responseData.Data;
            if (reservation == null)
                return;

            if (reservation.ReservationStatus == ReservationStatusEnum.Confirmed)
                return;

            if (reservation.HoldExpiresAt <= DateTime.UtcNow)
            {               
                await _uow.reserveRepository.CrudAsync(reservation, EntityStateEnum.Delete);
                var evtData = await _uow.eventRepository.GetByIdAsync(reservation.EventId);
                var evt = evtData.Data;
                evt.RemainingCapacity++;
                await _uow.eventRepository.CrudAsync(evt, EntityStateEnum.Update);
            }
        }
    }
}
