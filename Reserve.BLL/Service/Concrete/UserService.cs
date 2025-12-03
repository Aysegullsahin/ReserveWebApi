using Microsoft.IdentityModel.Tokens;
using Reservation.BLL.Service.Abstract;
using Reservation.BLL.Service.Concrete.Base;
using Reservation.DAL.UoW.Abstract;
using Reservation.Model.DTO;
using Reservation.Model.Enums;
using Reservation.Model.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Reservation.BLL.Service.Concrete
{
    public class UserService : BaseService<User>, IUserService
    {
        private readonly string _secretKey = "684309524012-*4glhkyu65sdrw344567yjfs434";
        public UserService(IUnitOfWork uow) : base(uow) { }

        public async Task<DataResult<ResponseLogin>> Login(RequestLogin user)
        {
            var dataResult = await _uow.userRepository.LoginUser<UserDto_S>(x => x.Email == user.Email && x.Password == user.Password && x.IsDeleted == false);
            if (dataResult.Data == null)
            {
                DataResult<ResponseLogin> response = new()
                {
                    Message = dataResult.Message,
                    StatusCode = dataResult.StatusCode
                };
                return response;
            }
            return await GenerateToken(dataResult.Data.Email, dataResult.Data.Role, _secretKey);
        }
        public async override Task<DataResult<User>> AddAsync(User entity)
        {
            var test = await _uow.userRepository.CrudAsync(entity, EntityStateEnum.Insert);
            return test;
            
        }
        public async Task<DataResult<ResponseLogin>> GenerateToken(string email,RoleEnum role, string secretKey)
        {
            DataResult<ResponseLogin> response = new();
            int expireMinutes = 100;
            var expireDate = DateTime.UtcNow.AddMinutes(expireMinutes);

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                new Claim(ClaimTypes.Email, email),
                new Claim("Role", role.ToString())
            ]),
                Expires = expireDate,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            response.Data = new ResponseLogin()
            {
                JWTToken = tokenHandler.WriteToken(token),
                AccessTokenExpireDate = expireDate
            };
            response.StatusCode = System.Net.HttpStatusCode.OK;
            return response;
        }
    }
}
