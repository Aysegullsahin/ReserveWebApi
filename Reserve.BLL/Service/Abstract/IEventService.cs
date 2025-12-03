using Reservation.BLL.Service.Abstract.Base;
using Reservation.Model.DTO;
using Reservation.Model.Models;

namespace Reservation.BLL.Service.Abstract
{
    public interface IEventService : IBaseService<Event>
    {
        Task<DataResult<EventDto_L>> GetListEventAsync();
    }
}
