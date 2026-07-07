using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IConsultation_manager
{
    public interface IConsultationService
    {
        Task<ResponseDTO> AddDays(AddDaysReqDTO obj);
        Task<ResponseDTO> GetDaysList();
        Task<ResponseDTO> RemoveDays(AddDaysReqDTO obj);
        Task<ResponseDTO> AddandUpdateTime(AddandUpdateTimeReqDTO obj);
        Task<ResponseDTO> GetTimeList();
        Task<List<AddandUpdateTimeReqDTO>> GetTimes();
        Task<ResponseDTO> RemoveTime(AddandUpdateTimeReqDTO obj);
        Task<ResponseDTO> AddandUpdateConsultType(AddandUpdateConsultTypeReqDTO obj);
        Task<ResponseDTO> GetConsultType(string doctorType);
        Task<List<AddandUpdateConsultTypeReqDTO>> GetConsultTypeArray(string doctorType);
        Task<ResponseDTO> RemoveConsultType(AddandUpdateConsultTypeReqDTO obj);

        Task<ResponseDTO> BookConsultation(ConsultationBookingReqDTO obj);
        Task<ResponseDTO> GetAgoraToken(string channelName, string callerType);
        Task<ResponseDTO> BookConsultationList(ConsultationBookingReqDTO obj);
        Task<List<ConsultationBookingReqDTO>> BookConsultationArray(ConsultationBookingReqDTO obj);
        Task<ResponseDTO> BookConsultationObj(ConsultationBookingReqDTO obj);

        Task<ResponseDTO> UploadPrescriptions(PatientPrescriptionReqDTO obj);
        Task<ResponseDTO> UploadPrescription(PatientPrescription obj);
        Task<ResponseDTO> UploadPreviousPrescription(PatientPrescription obj);
        Task<ResponseDTO> UploadPrescriptionsList(PatientPrescriptionReqDTO obj);
        Task<ResponseDTO> UploadPrescriptionsListMaster(UploadPrescriptionsListMasterReqDTO obj);
        Task<ResponseDTO> GetPrescriptionsDetails(long patient_prescription_id);
        Task<ResponseDTO> UpdatePrescriptionListMaster(UpdatePrescriptionListMasterReqDTO obj);
        Task<ResponseDTO> GetProductListForPrescription(string filter);

        Task<ResponseDTO> CancelConsultation(CancelConsultationReqDTO obj);
        Task<ResponseDTO> RescheduleConsultationByPatient(ConsultationBookingReqDTO obj);

        Task<ResponseDTO> ConsulationBookingDetails(ConsultationBookingDetailsReqDTO obj);
        Task<ResponseDTO> GetConsultationBookingDetails(long consultation_bookings_id);

        Task<ResponseDTO> GetDoctorAvailableTimeingList(GetDoctorAvailableTimeingListReqDTO obj);
        Task<ResponseDTO> End_Call_Consultation(End_Call_ConsultationReqDTO obj);
        Task<ResponseDTO> Get_15Mins_Upcomming_AppointmentList(Get_15Mins_Upcomming_AppointmentListResDTO obj);
        Task<ResponseDTO> Consultation_Reminding_Schedular();
        Task<ResponseDTO> ERMBookAppointment(Book_appointmentReqDTO obj);
        Task<ResponseDTO> ERMReschedulAppointment(AppointmentDateReqDTO obj);
    }
}
