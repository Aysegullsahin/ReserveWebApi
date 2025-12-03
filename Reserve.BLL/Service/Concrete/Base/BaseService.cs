using Reservation.BLL.Service.Abstract.Base;
using Reservation.DAL.Repository.Abstract.Base;
using Reservation.DAL.UoW.Abstract;
using Reservation.Model.DTO;
using Reservation.Model.Enums;
using Reservation.Model.Models.Base;
using static Dapper.SqlMapper;

namespace Reservation.BLL.Service.Concrete.Base
{
    public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : BaseEntity
    {
        protected readonly IUnitOfWork _uow;
        public BaseService(IUnitOfWork uow)
        {
            _uow = uow;
        }
    
        public virtual async Task<DataResult<TEntity>> AddAsync(TEntity entity)
        {
            return await _uow.Repository<TEntity>().CrudAsync(entity, EntityStateEnum.Insert);
        }

        public virtual async Task<DataResult<TEntity>> GetListAsync()
        {
            return await _uow.Repository<TEntity>().GetListAsync();
        }

        public virtual async Task<DataResult<TResult>> GetListAsync<TResult>()
        {
            return await _uow.Repository<TEntity>().GetListAsync<TResult>();
        }
    }
}
