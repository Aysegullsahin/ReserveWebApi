using Reservation.Model.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reservation.Model.Models
{
    public class Event : BaseEntity
    {
        public string Title { get; set; }
        public int Capacity { get; set; }
        public int? RemainingCapacity { get; set; }
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; }
        
        [InverseProperty(nameof(Reserve.Event))]
        public ICollection<Reserve>? Reservations { get; set; }
    }
}
