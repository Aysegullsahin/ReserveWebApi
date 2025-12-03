using Reservation.DAL.Context;
using Reservation.DAL.Repository.Abstract;
using Reservation.DAL.Repository.Concrete.Base;
using Reservation.Model.Models;

namespace Reservation.DAL.Repository.Concrete
{
    public class ReserveRepository : GenericRepository<Reserve>, IReserveRepository
    {
        public ReserveRepository(AppDbContext context) : base(context)
        {
        }

        
    }
}
