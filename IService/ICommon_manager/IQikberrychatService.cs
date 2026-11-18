using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IQikberrychatService
    {
        Task<ResponseDTO> Chc_Welcom_Message(WelcomeMessageReqDTO obj);
        Task<ResponseDTO> Chc_Otp_For_Logging(ChcOtpForLoggingReqDTO obj);
        Task<ResponseDTO> Chc_Place_Order_To_Patient(ChcPlaceOrderPatientReqDTO obj);
        Task<ResponseDTO> Chc_Place_Order_To_Clinic(ChcPlaceOrderPatientReqDTO obj);
        Task<ResponseDTO> Chc_Order_Confirmation(ChcOrderConfirmationReqDTO obj);
        Task<ResponseDTO> DeliveryBoy_Order_Assigned(DeliveryBoyOrderReqDTO obj);
        Task<ResponseDTO> Chc_Dispatch_Confirmation(ChcDispatchConfirmationReqDTO obj);
        Task<ResponseDTO> Chc_Delivery_Confirmation(ChcDeliveryConfirmationReqDTO obj);
        Task<ResponseDTO> Chc_Customer_Product_Readiness(ChcDeliveryConfirmationReqDTO obj);
        Task<ResponseDTO> Chc_Invoice_For_Patient(ChcInvoiceForPatientReqDTO obj);
        Task<ResponseDTO> Chc_Online_Appointments_Patient(ChcOnlineAppointmentsPatientReqDTO obj);
        Task<ResponseDTO> Chc_Clinic_Appointments_Patient(ChcOnlineAppointmentsPatientReqDTO obj);
        Task<ResponseDTO> Chc_Online_Appointments_Doctor(ChcOnlineAppointmentsDoctorReqDTO obj);
        Task<ResponseDTO> Chc_Clinic_Appointments_Doctor(ChcClinicAppointmentsDoctorReqDTO obj);
        Task<ResponseDTO> Chc_Clinic_Appointments(ChcPhysioClinicApoinmentReqDTO obj);
        //Home visit
        Task<ResponseDTO> Chc_HomeVisit_Appointments_Patient(ChcHomeVisitAppointmentsPatientReqDTO obj);
        Task<ResponseDTO> Chc_HomeVisit_Appointments_Doctor(ChcHomeVisitAppointmentsDoctorReqDTO obj);


        Task<ResponseDTO> Chc_Physio_Clinic_Appointments_Doctor(ChcPhysioCliniAppoinmentDoctorReqDTO obj);
        Task<ResponseDTO> Chc_Physio_Clinic_Appointments(ChcPhysioClinicApoinmentReqDTO obj);
        Task<ResponseDTO> Chc_Physio_Online_Appointments_Doctor(ChcPhysioCliniAppoinmentDoctorReqDTO obj);
        Task<ResponseDTO> Chc_Physio_Home_Appoinment_Doctor(ChcPhysioHomeAppoinmentDoctorDTO obj);
        Task<ResponseDTO> Chc_Physio_Home_Appoinment_Patient(ChcPhysioCliniAppoinmentDoctorReqDTO obj);


        Task<ResponseDTO> Chc_Reminder_Clinic_Appointment_Patient(ChcReminderClinicAppointmentPatientReqDTO obj);
        Task<ResponseDTO> Chc_Reminder_Online_Appointment_Patient(ChcReminderClinicAppointmentPatientReqDTO obj);
        Task<ResponseDTO> Chc_Reminder_Online_Appointment_Doctor(ChcReminderOnlineAppointmentDoctorReqDTO obj);
        Task<ResponseDTO> Chc_Reminder_Clinic_Appointment_Doctor(ChcReminderClinicAppointmentDoctorReqDTO obj);

        //Home visit 
        //Task<ResponseDTO> Chc_Reminder_HomeVisit_Appointment_Patient(ChcReminderHomeVisitAppointmentPatientReqDTO obj);
        //Task<ResponseDTO> Chc_Reminder_HomeVisit_Appointment_Doctor(ChcReminderHomeVisitAppointmentDoctorReqDTO obj);

        Task<ResponseDTO> Chc_Appointment_Canceled_To_Patient(ChcAppointmentCanceledToPatientReqDTO obj);
        Task<ResponseDTO> Chc_Appointment_Canceled_To_Doctor(ChcAppointmentCanceledToDoctorReqDTO obj);
        Task<ResponseDTO> Chc_Coin_Credit(Chc_Coin_CreditReqDTO obj);
        Task<ResponseDTO> Chc_Payment_Confirm(Chc_Payment_ConfirmReqDTO obj);
        Task<ResponseDTO> Chc_Coins_Redemption(Chc_Coins_RedemptionReqDTO obj);

        Task<ResponseDTO> CHC_Prescription_Upload_To_Clinic(Chc_Prescrioption_ReqDTO obj);
        Task<ResponseDTO> Chc_Lab_Test_Appoinment_To_Clinic(Chc_Clinic_Lab_AppoinmentReqDTO obj);
        Task<ResponseDTO> Chc_Lab_Test_Appoinment_To_Home(Chc_Clinic_Lab_AppoinmentReqDTO obj);
        Task<ResponseDTO> Chc_Lab_Test_Appoinment_To_Patient(Chc_Clinic_Lab_AppoinmentReqDTO obj);

    }
}
