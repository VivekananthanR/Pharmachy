using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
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

        #region HttpPost=api/Qikberrychat/Chc_Welcom_Message
        [HttpPost("Chc_Welcom_Message")]
        public async Task<ActionResult<ResponseDTO>> Chc_Welcom_Message(WelcomeMessageReqDTO obj)
        {
            return await _qikberrychatService.Chc_Welcom_Message(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Otp_For_Logging
        [HttpPost("Chc_Otp_For_Logging")]
        public async Task<ActionResult<ResponseDTO>> Chc_Otp_For_Logging(ChcOtpForLoggingReqDTO obj)
        {
            return await _qikberrychatService.Chc_Otp_For_Logging(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Place_Order_To_Patient
        [HttpPost("Chc_Place_Order_To_Patient")]
        public async Task<ActionResult<ResponseDTO>> Chc_Place_Order_To_Patient(ChcPlaceOrderPatientReqDTO obj)
        {
            return await _qikberrychatService.Chc_Place_Order_To_Patient(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Place_Order_To_Clinic
        [HttpPost("Chc_Place_Order_To_Clinic")]
        public async Task<ActionResult<ResponseDTO>> Chc_Place_Order_To_Clinic(ChcPlaceOrderPatientReqDTO obj)
        {
            return await _qikberrychatService.Chc_Place_Order_To_Clinic(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Order_Confirmation
        [HttpPost("Chc_Order_Confirmation")]
        public async Task<ActionResult<ResponseDTO>> Chc_Order_Confirmation(ChcOrderConfirmationReqDTO obj)
        {
            return await _qikberrychatService.Chc_Order_Confirmation(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/DeliveryBoy_Order_Assigned
        [HttpPost("DeliveryBoy_Order_Assigned")]
        public async Task<ActionResult<ResponseDTO>> DeliveryBoy_Order_Assigned(DeliveryBoyOrderReqDTO obj)
        {
            return await _qikberrychatService.DeliveryBoy_Order_Assigned(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Dispatch_Confirmation
        [HttpPost("Chc_Dispatch_Confirmation")]
        public async Task<ActionResult<ResponseDTO>> Chc_Dispatch_Confirmation(ChcDispatchConfirmationReqDTO obj)
        {
            return await _qikberrychatService.Chc_Dispatch_Confirmation(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Delivery_Confirmation
        [HttpPost("Chc_Delivery_Confirmation")]
        public async Task<ActionResult<ResponseDTO>> Chc_Delivery_Confirmation(ChcDeliveryConfirmationReqDTO obj)
        {
            return await _qikberrychatService.Chc_Delivery_Confirmation(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Customer_Product_Readiness
        [HttpPost("Chc_Customer_Product_Readiness")]
        public async Task<ActionResult<ResponseDTO>> Chc_Customer_Product_Readiness(ChcDeliveryConfirmationReqDTO obj)
        {
            return await _qikberrychatService.Chc_Customer_Product_Readiness(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Invoice_For_Patient
        [HttpPost("Chc_Invoice_For_Patient")]
        public async Task<ActionResult<ResponseDTO>> Chc_Invoice_For_Patient(ChcInvoiceForPatientReqDTO obj)
        {
            return await _qikberrychatService.Chc_Invoice_For_Patient(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Online_Appointments_Patient
        [HttpPost("Chc_Online_Appointments_Patient")]
        public async Task<ActionResult<ResponseDTO>> Chc_Online_Appointments_Patient(ChcOnlineAppointmentsPatientReqDTO obj)
        {
            return await _qikberrychatService.Chc_Online_Appointments_Patient(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Clinic_Appointments_Patient
        [HttpPost("Chc_Clinic_Appointments_Patient")]
        public async Task<ActionResult<ResponseDTO>> Chc_Clinic_Appointments_Patient(ChcOnlineAppointmentsPatientReqDTO obj)
        {
            return await _qikberrychatService.Chc_Clinic_Appointments_Patient(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Online_Appointments_Doctor
        [HttpPost("Chc_Online_Appointments_Doctor")]
        public async Task<ActionResult<ResponseDTO>> Chc_Online_Appointments_Doctor(ChcOnlineAppointmentsDoctorReqDTO obj)
        {
            return await _qikberrychatService.Chc_Online_Appointments_Doctor(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Clinic_Appointments_Doctor
        [HttpPost("Chc_Clinic_Appointments_Doctor")]
        public async Task<ActionResult<ResponseDTO>> Chc_Clinic_Appointments_Doctor(ChcClinicAppointmentsDoctorReqDTO obj)
        {
            return await _qikberrychatService.Chc_Clinic_Appointments_Doctor(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Clinic_Appointments
        [HttpPost("Chc_Clinic_Appointments")]
        public async Task<ActionResult<ResponseDTO>> Chc_Clinic_Appointments(ChcPhysioClinicApoinmentReqDTO obj)
        {
            return await _qikberrychatService.Chc_Clinic_Appointments(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Physio_Clinic_Appointments_Doctor
        [HttpPost("Chc_Physio_Clinic_Appointments_Doctor")]
        public async Task<ActionResult<ResponseDTO>> Chc_Physio_Clinic_Appointments_Doctor(ChcPhysioCliniAppoinmentDoctorReqDTO obj)
        {
            return await _qikberrychatService.Chc_Physio_Clinic_Appointments_Doctor(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Physio_Clinic_Appointments
        [HttpPost("Chc_Physio_Clinic_Appointments")]
        public async Task<ActionResult<ResponseDTO>> Chc_Physio_Clinic_Appointments(ChcPhysioClinicApoinmentReqDTO obj)
        {
            return await _qikberrychatService.Chc_Physio_Clinic_Appointments(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Physio_Online_Appointments_Doctor
        [HttpPost("Chc_Physio_Online_Appointments_Doctor")]
        public async Task<ActionResult<ResponseDTO>> Chc_Physio_Online_Appointments_Doctor(ChcPhysioCliniAppoinmentDoctorReqDTO obj)
        {
            return await _qikberrychatService.Chc_Physio_Online_Appointments_Doctor(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Physio_Home_Appoinment_Doctor
        [HttpPost("Chc_Physio_Home_Appoinment_Doctor")]
        public async Task<ActionResult<ResponseDTO>> Chc_Physio_Home_Appoinment_Doctor(ChcPhysioHomeAppoinmentDoctorDTO obj)
        {
            return await _qikberrychatService.Chc_Physio_Home_Appoinment_Doctor(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/Chc_Physio_Home_Appoinment_Patient
        [HttpPost("Chc_Physio_Home_Appoinment_Patient")]
        public async Task<ActionResult<ResponseDTO>> Chc_Physio_Home_Appoinment_Patient(ChcPhysioCliniAppoinmentDoctorReqDTO obj)
        {
            return await _qikberrychatService.Chc_Physio_Home_Appoinment_Patient(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Reminder_Online_Appointment_Patient
        [HttpPost("Chc_Reminder_Online_Appointment_Patient")]
        public async Task<ActionResult<ResponseDTO>> Chc_Reminder_Online_Appointment_Patient(ChcReminderClinicAppointmentPatientReqDTO obj)
        {
            return await _qikberrychatService.Chc_Reminder_Online_Appointment_Patient(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Reminder_Clinic_Appointment_Patient
        [HttpPost("Chc_Reminder_Clinic_Appointment_Patient")]
        public async Task<ActionResult<ResponseDTO>> Chc_Reminder_Clinic_Appointment_Patient(ChcReminderClinicAppointmentPatientReqDTO obj)
        {
            return await _qikberrychatService.Chc_Reminder_Clinic_Appointment_Patient(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Reminder_Online_Appointment_Doctor
        [HttpPost("Chc_Reminder_Online_Appointment_Doctor")]
        public async Task<ActionResult<ResponseDTO>> Chc_Reminder_Online_Appointment_Doctor(ChcReminderOnlineAppointmentDoctorReqDTO obj)
        {
            return await _qikberrychatService.Chc_Reminder_Online_Appointment_Doctor(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Reminder_Clinic_Appointment_Doctor
        [HttpPost("Chc_Reminder_Clinic_Appointment_Doctor")]
        public async Task<ActionResult<ResponseDTO>> Chc_Reminder_Clinic_Appointment_Doctor(ChcReminderClinicAppointmentDoctorReqDTO obj)
        {
            return await _qikberrychatService.Chc_Reminder_Clinic_Appointment_Doctor(obj);
        }
        #endregion



        #region HttpPost=api/Qikberrychat/Chc_Appointment_Canceled_To_Patient
        [HttpPost("Chc_Appointment_Canceled_To_Patient")]
        public async Task<ActionResult<ResponseDTO>> ChcAppointmentCChc_Appointment_Canceled_To_PatientanceledToPatient(ChcAppointmentCanceledToPatientReqDTO obj)
        {
            return await _qikberrychatService.Chc_Appointment_Canceled_To_Patient(obj);
        }
        #endregion



        #region HttpPost=api/Qikberrychat/Chc_Appointment_Canceled_To_Doctor
        [HttpPost("Chc_Appointment_Canceled_To_Doctor")]
        public async Task<ActionResult<ResponseDTO>> Chc_Appointment_Canceled_To_Doctor(ChcAppointmentCanceledToDoctorReqDTO obj)
        {
            return await _qikberrychatService.Chc_Appointment_Canceled_To_Doctor(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Coin_Credit
        [HttpPost("Chc_Coin_Credit")]
        public async Task<ActionResult<ResponseDTO>> Chc_Coin_Credit(Chc_Coin_CreditReqDTO obj)
        {
            return await _qikberrychatService.Chc_Coin_Credit(obj);
        }
        #endregion



        #region HttpPost=api/Qikberrychat/Chc_Payment_Confirm
        [HttpPost("Chc_Payment_Confirm")]
        public async Task<ActionResult<ResponseDTO>> Chc_Payment_Confirm(Chc_Payment_ConfirmReqDTO obj)
        {
            return await _qikberrychatService.Chc_Payment_Confirm(obj);
        }
        #endregion



        #region HttpPost=api/Qikberrychat/Chc_Coins_Redemption
        [HttpPost("Chc_Coins_Redemption")]
        public async Task<ActionResult<ResponseDTO>> Chc_Coins_Redemption(Chc_Coins_RedemptionReqDTO obj)
        {
            return await _qikberrychatService.Chc_Coins_Redemption(obj);
        }
        #endregion

        #region HttpPost=api/Qikberrychat/CHC_Prescription_Upload_To_Clinic
        [HttpPost("CHC_Prescription_Upload_To_Clinic")]
        public async Task<ActionResult<ResponseDTO>> CHC_Prescription_Upload_To_Clinic(Chc_Prescrioption_ReqDTO obj)
        {
            return await _qikberrychatService.CHC_Prescription_Upload_To_Clinic(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Lab_Test_Appoinment_To_Clinic
        [HttpPost("Chc_Lab_Test_Appoinment_To_Clinic")]
        public async Task<ActionResult<ResponseDTO>> Chc_Lab_Test_Appoinment_To_Clinic(Chc_Clinic_Lab_AppoinmentReqDTO obj)
        {
            return await _qikberrychatService.Chc_Lab_Test_Appoinment_To_Clinic(obj);
        }
        #endregion


        #region HttpPost=api/Qikberrychat/Chc_Lab_Test_Appoinment_To_Home
        [HttpPost("Chc_Lab_Test_Appoinment_To_Home")]
        public async Task<ActionResult<ResponseDTO>> Chc_Lab_Test_Appoinment_To_Home(Chc_Clinic_Lab_AppoinmentReqDTO obj)
        {
            return await _qikberrychatService.Chc_Lab_Test_Appoinment_To_Home(obj);
        }
        #endregion



        #region HttpPost=api/Qikberrychat/Chc_Lab_Test_Appoinment_To_Patient
        [HttpPost("Chc_Lab_Test_Appoinment_To_Patient")]
        public async Task<ActionResult<ResponseDTO>> Chc_Lab_Test_Appoinment_To_Patient(Chc_Clinic_Lab_AppoinmentReqDTO obj)
        {
            return await _qikberrychatService.Chc_Lab_Test_Appoinment_To_Patient(obj);
        }
        #endregion





    }
}
