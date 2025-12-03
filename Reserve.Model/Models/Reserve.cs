using Reservation.Model.Enums;
using Reservation.Model.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reservation.Model.Models
{
    public class Reserve : BaseEntity
    {
        public ReservationStatusEnum? ReservationStatus { get; set; }    
        public int EventId { get; set; }
        public int UserId { get; set; }
        public DateTime? HoldExpiresAt { get; set; }

        [ForeignKey(nameof(EventId))]
        public Event? Event { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
    }
}
