using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.Service.Common_manager;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace chc_pharma_API.Controllers.Common_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class CallsController : ControllerBase
    {
        private readonly ICallsService _callsService;

        public CallsController(ICallsService callsService)
        {
            _callsService = callsService;
        }


        #region HttpPost=api/Calls/InitiateCall
        [HttpPost("InitiateCall")]
        public async Task<ActionResult<ResponseDTO>> InitiateCall(InitiateCallReqDTO request)
        {
            return await _callsService.InitiateCall(request);
        }
        #endregion


        #region HttpPost=api/Calls/AcceptCall
        [HttpPost("AcceptCall")]
        public async Task<ActionResult<ResponseDTO>> AcceptCall(AcceptCallReqDTO request)
        {
            return await _callsService.AcceptCall(request);
        }
        #endregion



        #region HttpPost=api/Calls/EndCall
        [HttpPost("EndCall")]
        public async Task<ActionResult<ResponseDTO>> EndCall(EndCallReqDTO request)
        {
            return await _callsService.EndCall(request);
        }
        #endregion


    }



    public class Call
    {
        public long? call_id { get; set; }
        public Guid gu_id { get; set; }
        public string channelName { get; set; }
        public string callerId { get; set; }
        public string receiverId { get; set; }
        public string status { get; set; } // "ringing", "ongoing", "ended"
        public string token { get; set; }
        public string caller_type {  get; set; }
        public DateTime startedAt { get; set; }
        public DateTime? acceptedAt { get; set; }
        public DateTime? endedAt { get; set; }
    }
}
