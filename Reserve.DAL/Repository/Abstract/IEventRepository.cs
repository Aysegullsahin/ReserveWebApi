using Reservation.DAL.Repository.Abstract.Base;
using Reservation.Model.DTO;
using Reservation.Model.Models;
using System.Linq.Expressions;

namespace Reservation.DAL.Repository.Abstract
{
    public interface IEventRepository : IGenericRepository<Event>
    {
       // Task<DataResult<EventDto_L>> GetListEventAsync<TResult>(Expression<Func<Event, bool>> filter = null, Expression<Func<Event, TResult>> selector = null);
    }
}
