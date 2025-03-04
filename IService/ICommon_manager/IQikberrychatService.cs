using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IQikberrychatService
    {
        Task<ResponseDTO> ChcWelcomMessage(WelcomeMessageReqDTO obj);
        Task<ResponseDTO> ChcOtpForLogging(ChcOtpForLoggingReqDTO obj);
        Task<ResponseDTO> ChcOrderConfirmation(ChcOrderConfirmationReqDTO obj);
        Task<ResponseDTO> ChcDispatchConfirmation(ChcDispatchConfirmationReqDTO obj);
        Task<ResponseDTO> ChcDeliveryConfirmation(ChcDeliveryConfirmationReqDTO obj);
        Task<ResponseDTO> ChcInvoiceForPatient(ChcInvoiceForPatientReqDTO obj);
        Task<ResponseDTO> ChcOnlineAppointmentsPatient(ChcOnlineAppointmentsPatientReqDTO obj);
        Task<ResponseDTO> ChcClinicAppointmentsPatient(ChcOnlineAppointmentsPatientReqDTO obj);
        Task<ResponseDTO> ChcOnlineAppointmentsDoctor(ChcOnlineAppointmentsDoctorReqDTO obj);
        Task<ResponseDTO> ChcClinicAppointmentsDoctor(ChcClinicAppointmentsDoctorReqDTO obj);
        Task<ResponseDTO> ChcReminderClinicAppointmentPatient(ChcReminderClinicAppointmentPatientReqDTO obj);
        Task<ResponseDTO> ChcReminderOnlineAppointmentPatient(ChcReminderClinicAppointmentPatientReqDTO obj);



    }
}
