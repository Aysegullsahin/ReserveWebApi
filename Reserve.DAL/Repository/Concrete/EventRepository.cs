using Reservation.DAL.Context;
using Reservation.DAL.Repository.Abstract;
using Reservation.DAL.Repository.Concrete.Base;
using Reservation.Model.Models;

namespace Reservation.DAL.Repository.Concrete
{
    public class EventRepository : GenericRepository<Event>, IEventRepository
    {
        public EventRepository(AppDbContext context) : base(context)
        {
        }
    }
}
