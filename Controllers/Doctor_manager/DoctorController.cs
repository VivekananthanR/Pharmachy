using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IDoctor_manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Doctor_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;

        }

        #region HttpPost=api/Doctor/AddSpecialityType
        [HttpPost("AddSpecialityType"), Authorize]

        public async Task<ActionResult<ResponseDTO>> AddSpecialityType([FromHeader] string Authorization, AddSpecialityTypeReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _doctorService.AddSpecialityType(obj);
        }
        #endregion

        //#region HttpPost=api/Doctor/UploadImgSpecialityType
        //[HttpPost("UploadImgSpecialityType")]
        //public async Task<ActionResult<ResponseDTO>> UploadImgSpecialityType(UploadImgReqDTO obj)
        //{
        //    return await _doctorService.UploadImgSpecialityType(obj);
        //}
        //#endregion

        #region HttpGet=api/Doctor/GetSpecialityType?speciality_type=
        [HttpGet("GetSpecialityType")]
        public async Task<ActionResult<ResponseDTO>> GetSpecialityType(string speciality_type)
        {
            return await _doctorService.GetSpecialityType(speciality_type);
        }
        #endregion

        #region HttpPost = api/Doctor/UpdateDoctorSpecialtyTypePriority
        [HttpPost("UpdateDoctorSpecialtyTypePriority"), Authorize]

        public async Task<ActionResult<ResponseDTO>> UpdateDoctorSpecialtyTypePriority([FromHeader] string Authorization, [FromBody] UpdateDoctorSpecialtyTypePriorityReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _doctorService.UpdateDoctorSpecialtyTypePriority(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/GetSpecialityType_SP
        [HttpPost("GetSpecialityType_SP")]
        public async Task<ActionResult<ResponseDTO>> GetSpecialityType_SP(GetSpecialityType_SPReqDTO obj)
        {
            return await _doctorService.GetSpecialityType_SP(obj);
        }
        #endregion

        #region HttpGet=api/Doctor/RemoveSpecialityType?speciality_type_id=
        [HttpGet("RemoveSpecialityType")]
        public async Task<ActionResult<ResponseDTO>> RemoveSpecialityType(long speciality_type_id)
        {
            return await _doctorService.RemoveSpecialityType(speciality_type_id);
        }
        #endregion

        #region HttpGet=api/Doctor/GetLanguagesMaster?languages_id=
        [HttpGet("GetLanguagesMaster")]
        public async Task<ActionResult<ResponseDTO>> GetLanguagesMaster(int languages_id)
        {
            return await _doctorService.GetLanguagesMaster(languages_id);
        }
        #endregion

        #region HttpPost=api/Doctor/AddUpdateLanguages
        [HttpPost("AddUpdateLanguages"), Authorize]
        public async Task<ResponseDTO> AddUpdateLanguages(AddUpdateLanguagesReqDTO obj)
        {
            return await _doctorService.AddUpdateLanguages(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/UpdatePriorityLanguages
        [HttpPost("UpdatePriorityLanguages"), Authorize]
        public async Task<ResponseDTO> UpdatePriorityLanguages(AddUpdateLanguagesReqDTO obj)
        {
            return await _doctorService.UpdatePriorityLanguages(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/AddUpdateDoctor
        [HttpPost("AddUpdateDoctor")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateDoctor(DoctorReqDTO obj)
        {
            return await _doctorService.AddUpdateDoctor(obj);
        }
        #endregion


        #region HttpPost=api/Doctor/UploadImgDoctor
        [HttpPost("UploadImgDoctor"), Authorize]
        public async Task<ActionResult<ResponseDTO>> UploadImgDoctor(UploadImgReqDTO obj)
        {
            return await _doctorService.UploadImgDoctor(obj);
        }
        #endregion


        #region HttpPost=api/Doctor/GetDoctorList
        [HttpPost("GetDoctorList")]
        public async Task<ActionResult<ResponseDTO>> GetDoctorList([FromBody] DoctorReqDTO obj)
        {
            return await _doctorService.GetDoctorList(obj);
        }
        #endregion


        #region HttpPost=api/Doctor/GetAvailableDoctorList
        [HttpPost("GetAvailableDoctorList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetAvailableDoctorList([FromBody] GetAvailableDoctorListReqDTO obj)
        {
            return await _doctorService.GetAvailableDoctorList(obj);
        }
        #endregion

        #region HttpGet=api/Doctor/EditGetDoctorDetails?=doctor_id
        [HttpGet("EditGetDoctorDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> EditGetDoctorDetails(long doctor_id)
        {
            return await _doctorService.EditGetDoctorDetails(doctor_id);
        }
        #endregion


        #region HttpPost=api/Doctor/Change_Doctor_Account_Status
        [HttpPost("Change_Doctor_Account_Status"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Change_Doctor_Account_Status(DoctorReqDTO obj)
        {
            return await _doctorService.Change_Doctor_Account_Status(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/GetDoctorObj
        [HttpPost("GetDoctorObj")]
        public async Task<ActionResult<ResponseDTO>> GetDoctorObj(DoctorReqDTO obj)
        {
            return await _doctorService.GetDoctorObj(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/AddUpdateDoctorAvailableDay
        [HttpPost("AddUpdateDoctorAvailableDay")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateDoctorAvailableDay(DoctorAvailableReqDTO obj)
        {
            return await _doctorService.AddUpdateDoctorAvailableDay(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/GetDoctorAvailableDayList
        [HttpPost("GetDoctorAvailableDayList")]
        public async Task<ActionResult<ResponseDTO>> GetDoctorAvailableDayList(DoctorAvailableReqDTO obj)
        {
            return await _doctorService.GetDoctorAvailableDayList(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/AddUpdateDoctorAvailableDayTime
        [HttpPost("AddUpdateDoctorAvailableDayTime")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateDoctorAvailableDayTime(DoctorDayTimeReqDTO obj)
        {
            return await _doctorService.AddUpdateDoctorAvailableDayTime(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/GetDoctorAvailableDayTimeList
        [HttpPost("GetDoctorAvailableDayTimeList")]
        public async Task<ActionResult<ResponseDTO>> GetDoctorAvailableDayTimeList(DoctorDayTimeReqDTO obj)
        {
            return await _doctorService.GetDoctorAvailableDayTimeList(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/GetDoctorCurrentAvailableList
        [HttpPost("GetDoctorCurrentAvailableList")]
        public async Task<ActionResult<ResponseDTO>> GetDoctorCurrentAvailableList(GetDoctorCurrentAvailableListReqDTO obj)
        {
            return await _doctorService.GetDoctorCurrentAvailableList(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/UpdateDoctorAvailableTime
        [HttpPost("UpdateDoctorAvailableTime")]
        public async Task<ActionResult<ResponseDTO>> UpdateDoctorAvailableTime(UpdateDoctorAvailableTimeReqDTO obj)
        {
            return await _doctorService.UpdateDoctorAvailableTime(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/DoctorLogin
        [HttpPost("DoctorLogin")]
        public async Task<ActionResult<ResponseDTO>> DoctorLogin(DoctorLoginReqDTO obj)
        {
            return await _doctorService.DoctorLogin(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/TapToOnlineOffline
        [HttpPost("TapToOnlineOffline")]
        public async Task<ActionResult<ResponseDTO>> TapToOnlineOffline(TapToOnlineOfflineReqDTO obj)
        {
            return await _doctorService.TapToOnlineOffline(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/GetUpComingAppointmentList
        [HttpPost("GetUpComingAppointmentList")]
        public async Task<ActionResult<ResponseDTO>> GetUpComingAppointmentList(GetUpComingAppointmentListReqDTO obj)
        {
            return await _doctorService.GetUpComingAppointmentList(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/GetPastAppointmentList
        [HttpPost("GetPastAppointmentList")]
        public async Task<ActionResult<ResponseDTO>> GetPastAppointmentList(GetPastAppointmentListReqDTO obj)
        {
            return await _doctorService.GetPastAppointmentList(obj);
        }
        #endregion








    }
}
