using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.Service.Consultation_manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Consultation_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhysiotheraphyController : ControllerBase
    {
        private readonly IPhysiotheraphyService _physiotheraphyService;

        public PhysiotheraphyController(IPhysiotheraphyService physiotheraphyService)
        {
            _physiotheraphyService = physiotheraphyService;
        }



        #region HttpPost=api/Physiotheraphy/AddUpdate_Physiotheraphy_specialty_type

        [HttpPost("AddUpdate_Physiotheraphy_specialty_type"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdate_Physiotheraphy_specialty_type([FromHeader] string Authorization, [FromForm] AddUpdate_Physiotheraphy_specialty_typeReqDTO obj)
        {

            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _physiotheraphyService.AddUpdate_Physiotheraphy_specialty_type(obj);
        }
        #endregion

        #region HttpGet=api/Physiotheraphy/GetPhysiotheraphySpecialityType?specialty_type=
        [HttpGet("GetPhysiotheraphySpecialityType")]
        public async Task<ActionResult<ResponseDTO>> GetPhysiotheraphySpecialityType(string specialty_type)
        {
            return await _physiotheraphyService.GetPhysiotheraphySpecialityType(specialty_type);
        }
        #endregion

        #region HttpPost = api/Physiotheraphy/UpdatePhysiotherapySpecialtyTypePriority
        [HttpPost("UpdatePhysiotherapySpecialtyTypePriority"), Authorize]
        public async Task<ActionResult<ResponseDTO>> UpdatePhysiotherapySpecialtyTypePriority([FromHeader] string Authorization, [FromBody] UpdatePhysiotherapySpecialtyTypePriorityReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _physiotheraphyService.UpdatePhysiotherapySpecialtyTypePriority(obj);
        }

        #endregion

        #region HttpPost=api/Physiotheraphy/GetPhysiotheraphySpecialityType_SP
        [HttpPost("GetPhysiotheraphySpecialityType_SP")]
        public async Task<ActionResult<ResponseDTO>> GetPhysiotheraphySpecialityType_SP(GetPhysiotheraphySpecialityType_SPReqDTO obj)
        {
            return await _physiotheraphyService.GetPhysiotheraphySpecialityType_SP(obj);
        }
        #endregion

        #region HttpPost=api/Physiotheraphy/GetAvailableDoctorPhysiotheraphyList
        [HttpPost("GetAvailableDoctorPhysiotheraphyList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetAvailableDoctorPhysiotheraphyList([FromBody] GetAvailableDoctorPhysiotheraphyReqDTO obj)
        {
            return await _physiotheraphyService.GetAvailableDoctorPhysiotheraphyList(obj);
        }
        #endregion


        //#region HttpPost=api/Physiotheraphy/GetPhysiotheraphyCurrentAvailableList
        //[HttpPost("GetPhysiotheraphyCurrentAvailableList")]
        //public async Task<ActionResult<ResponseDTO>> GetPhysiotheraphyCurrentAvailableList(GetPhysiotheraphyCurrentAvailableListReqDTO obj)
        //{
        //    return await _physiotheraphyService.GetPhysiotheraphyCurrentAvailableList(obj);
        //}
        //#endregion  

        //#region HttpPost=api/Physiotheraphy/UpdatePhysiotheraphyAvailableTime
        //[HttpPost("UpdatePhysiotheraphyAvailableTime")]
        //public async Task<ActionResult<ResponseDTO>> UpdatePhysiotheraphyAvailableTime(UpdatePhysiotheraphyAvailableTimeReqDTO obj)
        //{
        //    return await _physiotheraphyService.UpdatePhysiotheraphyAvailableTime(obj);
        //}   
        //#endregion

        //#region HttpPost=api/Physiotheraphy/PhysiotheraphyBookConsultation
        //[HttpPost("PhysiotheraphyBookConsultation"), Authorize]
        //public async Task<ActionResult<ResponseDTO>> PhysiotheraphyBookConsultation([FromHeader] string Authorization, PhysiotheraphyBookingReqDTO obj)
        //{
        //    TokenClaim claimResult = Validation.ClaimValues(Authorization);
        //    obj.patient_id = claimResult.id;
        //    return await _physiotheraphyService.PhysiotheraphyBookConsultation(obj);
        //}
        //#endregion


        #region HttpPost = api/Physiotheraphy/PhysiotheraphyBookConsultationV2

        [HttpPost("PhysiotheraphyBookConsultationV2"), Authorize]
        public async Task<ActionResult<ResponseDTO>> PhysiotheraphyBookConsultationV2([FromHeader] string Authorization, [FromBody] PhysiotheraphyBookingReqDTOV2 obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _physiotheraphyService.PhysiotheraphyBookConsultationV2(obj);
        }
        #endregion


        #region HttpPost = api/Physiotherapy/BookingDetailesMaster
        [HttpPost("BookingDetailesMaster"), Authorize]
        public async Task<ResponseDTO> BookingDetailesMaster([FromHeader] string Authorization,BookingDetailesMasterReqDTO obj)
        {
            TokenClaim tokenClaim = Validation.ClaimValues(Authorization);
            obj.patient_id = tokenClaim.id;
            return await _physiotheraphyService.BookingDetailesMaster(obj);
        }
        #endregion


        #region HttpGet =api/Physiotheraphy/GetBookingDetailesMaster?physiotheraphy_bookings_id=
        [HttpGet("GetBookingDetailesMaster"),Authorize]
        public async Task<ResponseDTO> GetBookingDetailesMaster(long physiotheraphy_bookings_id)
        {
            return await _physiotheraphyService.GetBookingDetailesMaster(physiotheraphy_bookings_id);
        }
        #endregion

        #region HttpPost = api/Physiotheraphy/UpdateBookingDetailesMaster
        [HttpPost("UpdateBookingDetailesMaster"),Authorize]
        public async Task<ResponseDTO> UpdateBookingDetailesMaster([FromHeader] string Authorization, BookingDetailesMasterReqDTO obj)
        {
            TokenClaim tokenClaim = Validation.ClaimValues(Authorization);
            obj.patient_id = tokenClaim.id;
            obj.cancelled_by_id = tokenClaim.id;
            return await _physiotheraphyService.UpdateBookingDetailesMaster(obj);
        }
        #endregion
    }
}
