using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Common_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class QikberrychatController : ControllerBase
   {

        private readonly IQikberrychatService _qikberrychatService;

        public QikberrychatController(IQikberrychatService qikberrychatService)
        {
            _qikberrychatService = qikberrychatService;
        }

        #region HttpPost=api/Qikberrychat/ChcWelcomMessage
        [HttpPost("ChcWelcomMessage")]
        public async Task<ActionResult<ResponseDTO>> ChcWelcomMessage(WelcomeMessageReqDTO obj)
        {
            return await _qikberrychatService.ChcWelcomMessage(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/ChcOtpForLogging
        [HttpPost("ChcOtpForLogging")]
        public async Task<ActionResult<ResponseDTO>> ChcOtpForLogging(ChcOtpForLoggingReqDTO obj)
        {
            return await _qikberrychatService.ChcOtpForLogging(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/ChcOrderConfirmation
        [HttpPost("ChcOrderConfirmation")]
        public async Task<ActionResult<ResponseDTO>> ChcOrderConfirmation(ChcOrderConfirmationReqDTO obj)
        {
            return await _qikberrychatService.ChcOrderConfirmation(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/ChcDispatchConfirmation
        [HttpPost("ChcDispatchConfirmation")]
        public async Task<ActionResult<ResponseDTO>> ChcDispatchConfirmation(ChcDispatchConfirmationReqDTO obj)
        {
            return await _qikberrychatService.ChcDispatchConfirmation(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/ChcDeliveryConfirmation
        [HttpPost("ChcDeliveryConfirmation")]
        public async Task<ActionResult<ResponseDTO>> ChcDeliveryConfirmation(ChcDeliveryConfirmationReqDTO obj)
        {
            return await _qikberrychatService.ChcDeliveryConfirmation(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/ChcInvoiceForPatient
        [HttpPost("ChcInvoiceForPatient")]
        public async Task<ActionResult<ResponseDTO>> ChcInvoiceForPatient(ChcInvoiceForPatientReqDTO obj)
        {
            return await _qikberrychatService.ChcInvoiceForPatient(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/ChcOnlineAppointmentsPatient
        [HttpPost("ChcOnlineAppointmentsPatient")]
        public async Task<ActionResult<ResponseDTO>> ChcOnlineAppointmentsPatient(ChcOnlineAppointmentsPatientReqDTO obj)
        {
            return await _qikberrychatService.ChcOnlineAppointmentsPatient(obj);
        }
        #endregion
        

        #region HttpPost=api/Qikberrychat/ChcClinicAppointmentsPatient
        [HttpPost("ChcClinicAppointmentsPatient")]
        public async Task<ActionResult<ResponseDTO>> ChcClinicAppointmentsPatient(ChcOnlineAppointmentsPatientReqDTO obj)
        {
            return await _qikberrychatService.ChcClinicAppointmentsPatient(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/ChcOnlineAppointmentsDoctor
        [HttpPost("ChcOnlineAppointmentsDoctor")]
        public async Task<ActionResult<ResponseDTO>> ChcOnlineAppointmentsDoctor(ChcOnlineAppointmentsDoctorReqDTO obj)
        {
            return await _qikberrychatService.ChcOnlineAppointmentsDoctor(obj);
        }
        #endregion

        
        #region HttpPost=api/Qikberrychat/ChcClinicAppointmentsDoctor
        [HttpPost("ChcClinicAppointmentsDoctor")]
        public async Task<ActionResult<ResponseDTO>> ChcClinicAppointmentsDoctor(ChcClinicAppointmentsDoctorReqDTO obj)
        {
            return await _qikberrychatService.ChcClinicAppointmentsDoctor(obj);
        }
        #endregion



        #region HttpPost=api/Qikberrychat/ChcReminderClinicAppointmentPatient
        [HttpPost("ChcReminderClinicAppointmentPatient")]
        public async Task<ActionResult<ResponseDTO>> ChcReminderClinicAppointmentPatient(ChcReminderClinicAppointmentPatientReqDTO obj)
        {
            return await _qikberrychatService.ChcReminderClinicAppointmentPatient(obj);
        }
        #endregion

               

        #region HttpPost=api/Qikberrychat/ChcReminderOnlineAppointmentPatient
        [HttpPost("ChcReminderOnlineAppointmentPatient")]
        public async Task<ActionResult<ResponseDTO>> ChcReminderOnlineAppointmentPatient(ChcReminderClinicAppointmentPatientReqDTO obj)
        {
            return await _qikberrychatService.ChcReminderOnlineAppointmentPatient(obj);
        }
        #endregion







    }
}
