using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IToken;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace chc_pharma_API.Service.Token
{
    public class TokenService : ITokenService
    {
        public IConfiguration Configuration;
        public TokenService(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public TokenResDTO GetToken(string Staff_ID, string Name, string Password)
        {
            var claims = new[] {
                new Claim("Staff_ID", Staff_ID),
                new Claim("UserName", Name),
                new Claim("Password", Password),
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Token:Key"]));
            var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var ExpiryTime = Convert.ToInt32(Configuration["Token:ExpiryTime"]);
            var token = new JwtSecurityToken(
                Configuration["Token:Issuer"],
                Configuration["Token:Audience"],
                claims,
                expires: DateTime.UtcNow.AddMilliseconds(ExpiryTime),
                signingCredentials: signIn);
            return new TokenResDTO(new JwtSecurityTokenHandler().WriteToken(token), ExpiryTime);
        }
    }
}
