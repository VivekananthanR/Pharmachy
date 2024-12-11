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
        public TokenResDTO GetToken(string patient_id, string gu_id, string phone_no,string token_type)
        {
            var claims = new[] {
                new Claim("id", patient_id),
                new Claim("gu_id", gu_id),
                new Claim("phone_no", phone_no),
                new Claim("token_type", token_type),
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
