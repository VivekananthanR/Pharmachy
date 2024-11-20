using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IUser_manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.User_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        #region HttpPost=api/User/SignIn
        [HttpPost("SignIn")]
        public async Task<ActionResult<ResponseDTO>> SignIn(SignInReqDTO obj)
        {
            return await _userService.SignIn(obj);
        }
        #endregion

        #region HttpPost=api/User/VerifyOtp
        [HttpPost("VerifyOtp")]
        public async Task<ActionResult<ResponseDTO>> VerifyOtp(VerifyOtpReqDTO obj)
        {
            return await _userService.VerifyOtp(obj);
        }
        #endregion

        #region HttpPost=api/User/PatientLogin
        [HttpPost("PatientLogin")]
        public async Task<ActionResult<ResponseDTO>> PatientLogin(PatientLoginReqDTO obj)
        {
            return await _userService.PatientLogin(obj);
        }
        #endregion

        #region HttpGet=api/User/AddressType
        [HttpGet("AddressType")]
        public async Task<ActionResult<ResponseDTO>> AddressType()
        {
            return await _userService.AddressType();
        }
        #endregion

        #region HttpPost=api/User/AddCountry
        [HttpPost("AddCountry")]
        public async Task<ActionResult<ResponseDTO>> AddCountry(AddCountryReqDTO obj)
        {
            return await _userService.AddCountry(obj);
        }
        #endregion

        #region HttpGet=api/User/GetCountry?country_name=
        [HttpGet("GetCountry")]
        public async Task<ActionResult<ResponseDTO>> GetCountry(string country_name)
        {
            return await _userService.GetCountry(country_name);
        }
        #endregion

        #region HttpGet=api/User/RemoveCountry?country_id=
        [HttpGet("RemoveCountry")]
        public async Task<ActionResult<ResponseDTO>> RemoveCountry(int country_id)
        {
            return await _userService.RemoveCountry(country_id);
        }
        #endregion


        #region HttpPost=api/User/AddState
        [HttpPost("AddState")]
        public async Task<ActionResult<ResponseDTO>> AddState(AddStateReqDTO obj)
        {
            return await _userService.AddState(obj);
        }
        #endregion


        #region HttpGet=api/User/GetState?state_name=
        [HttpGet("GetState")]
        public async Task<ActionResult<ResponseDTO>> GetState(string state_name)
        {
            return await _userService.GetState(state_name);
        }
        #endregion

    }
}
