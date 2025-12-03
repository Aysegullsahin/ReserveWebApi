using Reservation.DAL.Repository.Abstract;
using Reservation.DAL.Repository.Abstract.Base;
using Reservation.Model.DTO;
using Reservation.Model.Models;
using Reservation.Model.Models.Base;

namespace Reservation.DAL.UoW.Abstract
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository userRepository { get; }
        IEventRepository eventRepository { get; }
        IReserveRepository reserveRepository { get; }
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;

        Task<DataResult<Reserve>> HoldReservationAsync(Reserve reserve);
    }
}
