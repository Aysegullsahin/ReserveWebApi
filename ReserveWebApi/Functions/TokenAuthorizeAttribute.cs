using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;
using Reservation.Model.Enums;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Reservation.Api.Functions
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class TokenAuthorizeAttribute : Attribute, IAuthorizationFilter  
    {
        private readonly string _secretKey = "684309524012-*4glhkyu65sdrw344567yjfs434";


        private readonly RoleEnum[] _roles;
        public TokenAuthorizeAttribute( params RoleEnum[] roles)
        {
            _roles = roles;
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var token = context.HttpContext.Request.Headers.Authorization.ToString();

            if (string.IsNullOrEmpty(token) || !token.StartsWith("Bearer "))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            token = token.Replace("Bearer ", "");

            if (!IsTokenValid(token, _secretKey, out var jwtToken))
            {
                context.Result = new UnauthorizedResult();
                return;
            }
            if (_roles.Length > 0)
            {
                var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "Role")?.Value;
                if (roleClaim == null || !Enum.TryParse<RoleEnum>(roleClaim, out var roleEnum))
                {
                    context.Result = new UnauthorizedResult();
                    return;
                }

                if (!_roles.Contains(roleEnum))
                {
                    context.Result = new UnauthorizedResult();
                    return;
                }
            }
        }

        private bool IsTokenValid(string token, string secretKey, out JwtSecurityToken validatedJwt)
        {
            validatedJwt = null;

            if (string.IsNullOrEmpty(token))
                return false;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);

            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                validatedJwt = (JwtSecurityToken)validatedToken;
                return true;
            }
            catch
            {
                return false;
            }       
    }
    }
}
