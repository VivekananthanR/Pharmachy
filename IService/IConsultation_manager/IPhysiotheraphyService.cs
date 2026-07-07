using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IConsultation_manager
{
    public interface IPhysiotheraphyService
    {
        Task<ResponseDTO> AddUpdate_Physiotheraphy_specialty_type(AddUpdate_Physiotheraphy_specialty_typeReqDTO obj);
        Task<ResponseDTO> GetPhysiotheraphySpecialityType(string specialty_type);
        Task<ResponseDTO> UpdatePhysiotherapySpecialtyTypePriority(UpdatePhysiotherapySpecialtyTypePriorityReqDTO obj);
        Task<ResponseDTO> GetPhysiotheraphySpecialityType_SP(GetPhysiotheraphySpecialityType_SPReqDTO obj);
        Task<ResponseDTO> GetAvailableDoctorPhysiotheraphyList(GetAvailableDoctorPhysiotheraphyReqDTO obj);

        //Task<ResponseDTO> GetPhysiotheraphyCurrentAvailableList(GetPhysiotheraphyCurrentAvailableListReqDTO obj);
        //Task<ResponseDTO> UpdatePhysiotheraphyAvailableTime(UpdatePhysiotheraphyAvailableTimeReqDTO obj);

        //Task<ResponseDTO> PhysiotheraphyBookConsultation(PhysiotheraphyBookingReqDTO obj);

        Task<ResponseDTO> PhysiotheraphyBookConsultationV2(PhysiotheraphyBookingReqDTOV2 obj);
        Task<ResponseDTO> Physiotherapy_Reminding_Schedular();
        Task<ResponseDTO> BookingDetailesMaster(BookingDetailesMasterReqDTO obj);
        Task<ResponseDTO> GetBookingDetailesMaster(long physiotheraphy_bookings_id);
        Task<ResponseDTO> UpdateBookingDetailesMaster(BookingDetailesMasterReqDTO obj);
    }
}
