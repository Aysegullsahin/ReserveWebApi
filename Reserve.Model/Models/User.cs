using Reservation.Model.Enums;
using Reservation.Model.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reservation.Model.Models
{
    public class User : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public RoleEnum Role { get; set; }

        [InverseProperty(nameof(Reserve.User))]
        public ICollection<Reserve>? Reservations { get; set; }
    }
}
