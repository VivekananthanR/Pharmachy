using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.Service.Common_manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

namespace chc_pharma_API.Controllers.Common_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly FirebaseNotificationService _firebaseService;
        private readonly IDeviceTokenService _deviceTokenService;

        public NotificationsController(FirebaseNotificationService firebaseService, IDeviceTokenService deviceTokenService)
        {
            _firebaseService = firebaseService;
            _deviceTokenService = deviceTokenService;
        }


        [HttpPost("send-to-device")]
        public async Task<IActionResult> SendToDevice([FromBody] DeviceNotificationRequest request)
        {
            var result = await _firebaseService.SendNotificationToDevice(
                (await _deviceTokenService.GetTokensForUser(request.DeviceToken)).FirstOrDefault(),
                request.Title,
                request.Body,
                request.Data);

            return Ok(new { MessageId = result });
        }

        [HttpPost("send-to-devices")]
        public async Task<IActionResult> SendToDevices([FromBody] MultiDeviceNotificationRequest request)
        {
            var result = await _firebaseService.SendNotificationToDevices(
                request.DeviceTokens,
                request.Title,
                request.Body,
                request.Data);

            return Ok(new { SuccessCount = result.SuccessCount, FailureCount = result.FailureCount });
        }

        [HttpPost("register-token")]
        public async Task<IActionResult> RegisterToken([FromBody] RegisterTokenRequest request)
        {
            await _deviceTokenService.AddToken(request.UserId, request.Token);
            return Ok();
        }

        [HttpPost("unregister-token")]
        public async Task<IActionResult> UnregisterToken([FromBody] UnregisterTokenRequest request)
        {
            await _deviceTokenService.RemoveToken(request.Token);
            return Ok();
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestTokenFlow()
        {
            string userId = "user123";
            string token = "test-token-123";

            await _deviceTokenService.AddToken(userId, token);
            var tokens = await _deviceTokenService.GetTokensForUser(userId);

            return Ok(tokens);
        }
    }
    public class DeviceNotificationRequest
    {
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
    }

    public class UnregisterTokenRequest
    {
        public string Token { get; set; }
    }
}
