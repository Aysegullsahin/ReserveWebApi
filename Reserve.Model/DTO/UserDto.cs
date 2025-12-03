using Reservation.Model.Enums;
using Reservation.Model.Models.Base;

namespace Reservation.Model.DTO
{
    public class ResponseLogin 
    {
        public string JWTToken { get; set; }
        public DateTime AccessTokenExpireDate { get; set; }
    }

    public class RequestLogin
    {  
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UserDto_S : BaseEntity
    {
        public int Id { get; set; }
        public RoleEnum Role { get; set; }   
        public string Email { get; set; }
    }
}
