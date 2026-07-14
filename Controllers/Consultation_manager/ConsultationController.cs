using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IConsultation_manager;
using Microsoft.AspNetCore.Authorization;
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

        #region HttpPost=api/Consultation/AddandUpdateConsultType
        [HttpPost("AddandUpdateConsultType")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateConsultType(AddandUpdateConsultTypeReqDTO obj)
        {
            return await _consultationService.AddandUpdateConsultType(obj);
        }
        #endregion

        #region HttpGet=api/Consultation/GetConsultType?doctorType=doctor/physiotherapy
        [HttpGet("GetConsultType")]
        public async Task<ActionResult<ResponseDTO>> GetConsultType([FromQuery] string doctorType)
        {
            return await _consultationService.GetConsultType(doctorType);
        }
        #endregion

        #region HttpPost=api/Consultation/RemoveConsultType
        [HttpPost("RemoveConsultType")]
        public async Task<ActionResult<ResponseDTO>> RemoveConsultType(AddandUpdateConsultTypeReqDTO obj)
        {
            return await _consultationService.RemoveConsultType(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/BookConsultation
        [HttpPost("BookConsultation"), Authorize]
        public async Task<ActionResult<ResponseDTO>> BookConsultation([FromHeader] string Authorization, ConsultationBookingReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _consultationService.BookConsultation(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/GetAgoraToken
        [HttpPost("GetAgoraToken")]
        public async Task<ActionResult<ResponseDTO>> GetAgoraToken(GetAgoraTokenReqDTO obj)
        {
            return await _consultationService.GetAgoraToken(obj.channelName, obj.callerType);
        }
        #endregion

        #region HttpPost=api/Consultation/BookConsultationList
        [HttpPost("BookConsultationList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> BookConsultationList([FromHeader] string Authorization, ConsultationBookingReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _consultationService.BookConsultationList(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/BookConsultationObj
        [HttpPost("BookConsultationObj"), Authorize]
        public async Task<ActionResult<ResponseDTO>> BookConsultationObj([FromHeader] string Authorization, ConsultationBookingReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _consultationService.BookConsultationObj(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/UploadPrescriptions
        [HttpPost("UploadPrescriptions"), Authorize]
        public async Task<ActionResult<ResponseDTO>> UploadPrescriptions([FromHeader] string Authorization, PatientPrescriptionReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _consultationService.UploadPrescriptions(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/UploadPrescription
        [HttpPost("UploadPrescription"), Authorize]
        public async Task<ActionResult<ResponseDTO>> UploadPrescription([FromHeader] string Authorization, PatientPrescription obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _consultationService.UploadPrescription(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/UploadPreviousPrescription
        [HttpPost("UploadPreviousPrescription"), Authorize]
        public async Task<ActionResult<ResponseDTO>> UploadPreviousPrescription([FromHeader] string Authorization, PatientPrescription obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _consultationService.UploadPreviousPrescription(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/UploadPrescriptionsList
        [HttpPost("UploadPrescriptionsList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> UploadPrescriptionsList([FromHeader] string Authorization, PatientPrescriptionReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _consultationService.UploadPrescriptionsList(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/UploadPrescriptionsListMaster
        [HttpPost("UploadPrescriptionsListMaster"), Authorize]
        public async Task<ActionResult<ResponseDTO>> UploadPrescriptionsListMaster(UploadPrescriptionsListMasterReqDTO obj)
        {
            return await _consultationService.UploadPrescriptionsListMaster(obj);
        }
        #endregion

        #region HttpGet=api/Consultation/GetPrescriptionsDetails?patient_prescription_id=
        [HttpGet("GetPrescriptionsDetails")]
        public async Task<ActionResult<ResponseDTO>> GetPrescriptionsDetails(long patient_prescription_id)
        {
            return await _consultationService.GetPrescriptionsDetails(patient_prescription_id);
        }
        #endregion

        #region HttpPost = api/Consultation/UpdatePrescriptionListMaster
        [HttpPost("UpdatePrescriptionListMaster"), Authorize]
        public async Task<ResponseDTO> UpdatePrescriptionListMaster([FromHeader] string Authorization, [FromBody] UpdatePrescriptionListMasterReqDTO obj)
        {
            TokenClaim tokenClaim = Validation.ClaimValues(Authorization);
            obj.canceled_by = tokenClaim.id;
            return await _consultationService.UpdatePrescriptionListMaster(obj);
        }
        #endregion
        #region HttpGet=api/Consultation/GetProductListForPrescription
        [HttpGet("GetProductListForPrescription")]
        public async Task<ActionResult<ResponseDTO>> GetProductListForPrescription(string filter)
        {
            return await _consultationService.GetProductListForPrescription(filter);
        }
        #endregion

        #region HttpPost=api/Consultation/CancelConsultation
        [HttpPost("CancelConsultation")]
        public async Task<ActionResult<ResponseDTO>> CancelConsultation(CancelConsultationReqDTO obj)
        {
            return await _consultationService.CancelConsultation(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/RescheduleConsultationByPatient
        [HttpPost("RescheduleConsultationByPatient"), Authorize]
        public async Task<ActionResult<ResponseDTO>> RescheduleConsultationByPatient(ConsultationBookingReqDTO obj)
        {
            return await _consultationService.RescheduleConsultationByPatient(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/ConsulationBookingDetails
        [HttpPost("ConsulationBookingDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> ConsulationBookingDetails(ConsultationBookingDetailsReqDTO obj)
        {
            return await _consultationService.ConsulationBookingDetails(obj);
        }
        #endregion


        #region HttpGet =api/Consultation/GetConsultationBookingDetails?consultation_bookings_id=
        [HttpGet("GetConsultationBookingDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetConsultationBookingDetails(long consultation_bookings_id)
        {
            return await _consultationService.GetConsultationBookingDetails(consultation_bookings_id);
        }
        #endregion

        #region HttpPost=api/Consultation/GetDoctorAvailableTimeingList
        [HttpPost("GetDoctorAvailableTimeingList")]
        public async Task<ActionResult<ResponseDTO>> GetDoctorAvailableTimeingList(GetDoctorAvailableTimeingListReqDTO obj)
        {
            return await _consultationService.GetDoctorAvailableTimeingList(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/End_Call_Consultation
        [HttpPost("End_Call_Consultation")]
        public async Task<ActionResult<ResponseDTO>> End_Call_Consultation(End_Call_ConsultationReqDTO obj)
        {
            return await _consultationService.End_Call_Consultation(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/Get_15Mins_Upcomming_AppointmentList
        [HttpPost("Get_15Mins_Upcomming_AppointmentList")]
        public async Task<ActionResult<ResponseDTO>> Get_15Mins_Upcomming_AppointmentList(Get_15Mins_Upcomming_AppointmentListResDTO obj)
        {
            return await _consultationService.Get_15Mins_Upcomming_AppointmentList(obj);
        }
        #endregion




        #region HttpPost=api/Consultation/ERMBookAppointment
        [HttpPost("ERMBookAppointment"), Authorize]
        public async Task<ActionResult<ResponseDTO>> ERMBookAppointment([FromHeader] string Authorization, Book_appointmentReqDTO obj)
        {
            return await _consultationService.ERMBookAppointment(obj);
        }
        #endregion

        #region HttpPost=api/Consultation/ERMReschedulAppointment
        [HttpPost("ERMReschedulAppointment")]
        public async Task<ActionResult<ResponseDTO>> ERMReschedulAppointment(AppointmentDateReqDTO obj)
        {
            return await _consultationService.ERMReschedulAppointment(obj);
        }
        #endregion






    }
}
