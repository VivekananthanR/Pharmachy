using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.Service.Common_manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

namespace chc_pharma_API.Controllers.Common_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly IFirebaseNotificationService _firebaseService;
        private readonly IDeviceTokenService _deviceTokenService;

        public NotificationsController(IFirebaseNotificationService firebaseService, IDeviceTokenService deviceTokenService, IDapperSqlService dp, IConfiguration config)
        {
            _firebaseService = firebaseService;
            _deviceTokenService = deviceTokenService;
        }


        [HttpPost("send-to-device")]
        public async Task<bool> SendToDevice([FromBody] DeviceNotificationRequest request)
        {

            return await _firebaseService.SendToDevice(request);

        }


        #region HttpPost=api/Notifications/GetNotificationList
        [HttpPost("GetNotificationList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetNotificationList([FromHeader] string Authorization, GetDeliveryBoyNotificationListReqDTO obj)
        {

            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.to_gu_id = claimResult.gu_id.ToString();
            return await _firebaseService.GetNotificationList(obj);
        }
        #endregion

        #region HttpPost=api/Notifications/GetDoctorNotificationList
        [HttpPost("GetDoctorNotificationList")]
        public async Task<ActionResult<ResponseDTO>> GetDoctorNotificationList(GetDeliveryBoyNotificationListReqDTO obj)
        {
            return await _firebaseService.GetNotificationList(obj);
        }
        #endregion


        //[HttpPost("send-to-devices")]
        //public async Task<bool> SendToDevices([FromBody] MultiDeviceNotificationRequest request)
        //{
        //    return await _firebaseService.SendToDevices(request);
        //}

        [HttpPost("register-token")]
        public async Task<ActionResult<ResponseDTO>> RegisterToken([FromBody] RegisterTokenRequest request)
        {
            try
            {
                await _deviceTokenService.AddToken(request.UserId, request.Token, request.appName, request.type);
                return new ResponseDTO(true, "Token registered successfully.");
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(request, ex.ToString());
                return new ResponseDTO(false, "Token registered Faild.");
            }
        }

        [HttpPost("unregister-token")]
        public async Task<IActionResult> UnregisterToken([FromBody] UnregisterTokenRequest request)
        {
            await _deviceTokenService.RemoveToken(request.Token,request.appName);
            return Ok();
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestTokenFlow()
        {
            string userId = "user123";
            string token = "test-token-123";            string appName = "";

            await _deviceTokenService.AddToken(userId, token,appName);
            var tokens = await _deviceTokenService.GetTokensForUser(userId,appName);

            return Ok(tokens);
        }

        #region HttpGet=api/Notifications/SendEmailMessage
        [HttpGet("SendEmailMessage")]
        public async Task<ActionResult<ResponseDTO>> SendEmailMessage()
        {
            return await _deviceTokenService.SendEmailMessage();
        }
        #endregion


    }
    public class DeviceNotificationRequest
    {
        public string UserId { get; set; }
        public string appName { get; set; }
        public string DeviceToken { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public Dictionary<string, string> Data { get; set; }
    }

    public class MultiDeviceNotificationRequest
    {
        public List<string> DeviceTokens { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public Dictionary<string, string> Data { get; set; }
    }
    public class RegisterTokenRequest
    {
        public string UserId { get; set; }
        public string Token { get; set; }
        public string appName { get; set; }
        public string? type { get; set; }
    }

    public class UnregisterTokenRequest
    {
        public string Token { get; set; }
        public string appName { get; set; }
    }
}
