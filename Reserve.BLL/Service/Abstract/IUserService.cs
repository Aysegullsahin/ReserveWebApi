using Reservation.BLL.Service.Abstract.Base;
using Reservation.Model.DTO;
using Reservation.Model.Models;

namespace Reservation.BLL.Service.Abstract
{
    public interface IUserService : IBaseService<User>
    {
        Task<DataResult<ResponseLogin>> Login(RequestLogin user);
    }
}
