using Microsoft.EntityFrameworkCore;
using Reservation.DAL.Context;
using Reservation.DAL.Repository.Abstract;
using Reservation.DAL.Repository.Abstract.Base;
using Reservation.DAL.Repository.Concrete;
using Reservation.DAL.Repository.Concrete.Base;
using Reservation.DAL.UoW.Abstract;
using Reservation.Model.DTO;
using Reservation.Model.Models;
using Reservation.Model.Models.Base;
using System.Net;

namespace Reservation.DAL.UoW.Concrete
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly Dictionary<string, object> _repositories = new();

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        private IUserRepository _userRepository;
        public IUserRepository userRepository { get { return _userRepository ??= new UserRepository(_context); } }


        private IEventRepository _eventRepository;
        public IEventRepository eventRepository{ get { return _eventRepository ??= new EventRepository(_context);} }
            
        private IReserveRepository _reserveRepository;
        public IReserveRepository reserveRepository { get { return _reserveRepository ??= new ReserveRepository(_context);} }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var entityName = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(entityName))
            {
                var repo = new GenericRepository<TEntity>(_context);
                _repositories.Add(entityName, repo);
            }

            return (IGenericRepository<TEntity>)_repositories[entityName];
        }


        public async Task<DataResult<Reserve>> HoldReservationAsync(Reserve reserve)
        {
            var result = new DataResult<Reserve>();

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                var eventResult = await eventRepository.GetByIdAsync(reserve.EventId);

                if (eventResult.Data == null)
                {
                    return new DataResult<Reserve>()
                    {
                        Message = "Event not found.",
                        StatusCode = HttpStatusCode.NotFound
                    };
                }

                var eventEntity = eventResult.Data;

                if (eventEntity.RemainingCapacity <= 0)
                {
                    return new DataResult<Reserve>()
                    {
                        Message = "No availability. Reservation cannot be made.",
                        StatusCode = HttpStatusCode.BadRequest
                    };
                }

                await _context.Set<Reserve>().AddAsync(reserve);
                eventEntity.RemainingCapacity--;

                _context.Set<Event>().Update(eventEntity);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                result.StatusCode = HttpStatusCode.OK;
                result.Data = reserve;
                result.Success = true;
                result.Message = "Reservation completed successfully.";

            }
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync();
                result.StatusCode = HttpStatusCode.Conflict;
                result.Message =  ex.Message;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                result.StatusCode = HttpStatusCode.InternalServerError;
                result.Message = ex.Message;
            }
            return result;
        }
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
