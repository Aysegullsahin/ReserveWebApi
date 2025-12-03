using Reservation.BLL.Service.Abstract;
using Reservation.BLL.Service.Concrete.Base;
using Reservation.DAL.UoW.Abstract;
using Reservation.Model.DTO;
using Reservation.Model.Models;

namespace Reservation.BLL.Service.Concrete
{
    public class EventService : BaseService<Event>, IEventService
    {
        public EventService(IUnitOfWork uow) : base(uow)
        {
        }
        public override Task<DataResult<Event>> AddAsync(Event entity)
        {
            entity.RemainingCapacity = entity.Capacity;
            return _uow.eventRepository.CrudAsync(entity, Model.Enums.EntityStateEnum.Insert);
        }

        public async Task<DataResult<EventDto_L>> GetListEventAsync()
        {
            return await _uow.eventRepository.GetListAsync(filter: x=> x.IsActive && !x.IsDeleted,selector: x => new EventDto_L()
            {
                Id = x.Id,
                Capacity = x.Capacity,
                EndDate = x.EndDate,
                IsActive = x.IsActive,
                StartDate = x.StartDate,
                Title = x.Title,
                RemainingCapacity = x.RemainingCapacity,
            });
        }
    }
}
