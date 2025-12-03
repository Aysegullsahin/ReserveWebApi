using Reservation.DAL.Context;
using Reservation.DAL.Repository.Abstract;
using Reservation.DAL.Repository.Concrete.Base;
using Reservation.Model.DTO;
using Reservation.Model.Models;
using System.Linq.Expressions;

namespace Reservation.DAL.Repository.Concrete
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<DataResult<UserDto_S>> LoginUser<TResult>(Expression<Func<User, bool>> filter = null, Expression<Func<User, TResult>> selector = null)
        {
            return await GetByAsync(filter, selector : x=> new UserDto_S()
            {         
                Role = x.Role,  
                Id = x.Id,
                Email = x.Email,
            });
        }
    }
}
