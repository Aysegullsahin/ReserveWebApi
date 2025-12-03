using System.Net;

namespace Reservation.Model.DTO
{
    public class DataResult<T> 
    {
        public T? Data { get; set; }
        public IEnumerable<T>? ListData { get; set; }
        public HttpStatusCode? StatusCode { get; set; } 
        public bool Success { get; set; } 
        public string? Message { get; set; }
    }

    public class Response<T>
    {
        public T? Data { get; set; }
        public IEnumerable<T>? ListData { get; set; }
        public string? Message { get; set; }
    }

}
