using Reservation.Model.DTO;
using Reservation.Model.Enums;
using Reservation.Model.Models.Base;
using System.Linq.Expressions;

namespace Reservation.DAL.Repository.Abstract.Base
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<DataResult<TEntity>> GetByIdAsync(int id);
        Task<DataResult<TEntity>> GetByAsync(Expression<Func<TEntity, bool>> filter = null);
        Task<DataResult<TResult>> GetByAsync<TResult>(Expression<Func<TEntity, bool>> filter = null, Expression<Func<TEntity, TResult>> selector = null);
        Task<DataResult<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> filter = null);
        Task<DataResult<TResult>> GetListAsync<TResult>(Expression<Func<TEntity, bool>> filter = null, Expression<Func<TEntity, TResult>> selector = null);
        Task<DataResult<TEntity>> CrudAsync(TEntity entity, EntityStateEnum entityState);

    }
}
