
using chc_pharma_API.Common;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Specialized;
using System.IdentityModel.Tokens.Jwt;

namespace chc_pharma_API.Controllers.Token
{
    [Route("HwIIS/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        public ITokenService TokenService;
        public AuthenticationController(ITokenService tokenService)
        {
            TokenService = tokenService;
        }

        #region Refersh Token Generate
        [HttpGet("RefreshToken"), Authorize]
        public ActionResult RefreshToken([FromHeader] string Authorization)
        {
            var Token = Authorization.Replace("Bearer ", "");
            var jwt_token = new JwtSecurityTokenHandler().ReadJwtToken(Token).Claims;
            ListDictionary obj = new ListDictionary();
            foreach (var item in jwt_token)
            {
                obj[item.Type] = item.Value;
            }
            if (obj.Contains("patient_id") && obj.Contains("gu_id") && obj.Contains("phone_no"))
            {
                var TokenDetails = this.TokenService.GetToken(obj["patient_id"].ToString(), obj["gu_id"].ToString(), obj["phone_no"].ToString());
                return Ok(new ResponseDTO(TokenDetails));
            }
            else return Ok(new ResponseDTO(false, ResponseMessage.Access_Denied));
        }
        #endregion

    }
}
