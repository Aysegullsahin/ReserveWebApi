namespace Reservation.Model.DTO
{
    public class EventDto_S
    {
        public string Title { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
    }
    public class EventDto_L 
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public int? RemainingCapacity { get; set; }
    }
}
