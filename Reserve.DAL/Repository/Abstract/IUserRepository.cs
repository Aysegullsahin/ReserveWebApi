using Reservation.DAL.Repository.Abstract.Base;
using Reservation.Model.DTO;
using Reservation.Model.Models;
using System.Linq.Expressions;

namespace Reservation.DAL.Repository.Abstract
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<DataResult<UserDto_S>> LoginUser<TResult>(Expression<Func<User, bool>> filter = null, Expression<Func<User, TResult>> selector = null);
    }
}
