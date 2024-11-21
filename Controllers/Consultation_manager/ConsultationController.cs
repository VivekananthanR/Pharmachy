using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IConsultation_manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Consultation_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultationController : ControllerBase
    {
        private readonly IConsultationService _consultationService;

        public ConsultationController(IConsultationService consultationService)
        {
            _consultationService = consultationService;
        }


        #region HttpPost=api/Consultation/AddDays
        [HttpPost("AddDays")]
        public async Task<ActionResult<ResponseDTO>> AddDays(AddDaysReqDTO obj)
        {
            return await _consultationService.AddDays(obj);
        }
        #endregion

        #region HttpGet=api/Consultation/GetDaysList
        [HttpGet("GetDaysList")]
        public async Task<ActionResult<ResponseDTO>> GetDaysList()
        {
            return await _consultationService.GetDaysList();
        }
        #endregion
        
        #region HttpPost=api/Consultation/RemoveDays
        [HttpPost("RemoveDays")]
        public async Task<ActionResult<ResponseDTO>> RemoveDays(AddDaysReqDTO obj)
        {
            return await _consultationService.RemoveDays(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/AddandUpdateTime
        [HttpPost("AddandUpdateTime")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateTime(AddandUpdateTimeReqDTO obj)
        {
            return await _consultationService.AddandUpdateTime(obj);
        }
        #endregion


        #region HttpGet=api/Consultation/GetTimeList
        [HttpGet("GetTimeList")]
        public async Task<ActionResult<ResponseDTO>> GetTimeList()
        {
            return await _consultationService.GetTimeList();
        }
        #endregion

        #region HttpPost=api/Consultation/RemoveTime
        [HttpPost("RemoveTime")]
        public async Task<ActionResult<ResponseDTO>> RemoveTime(AddandUpdateTimeReqDTO obj)
        {
            return await _consultationService.RemoveTime(obj);
        }
        #endregion


    }
}
