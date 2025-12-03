using Reservation.Model.DTO;
using Reservation.Model.Models.Base;

namespace Reservation.BLL.Service.Abstract.Base
{
    public interface IBaseService<TEntity> where TEntity : BaseEntity
    {
        public Task<DataResult<TEntity>> AddAsync(TEntity entity);
        public Task<DataResult<TEntity>> GetListAsync();
    
    }
}
