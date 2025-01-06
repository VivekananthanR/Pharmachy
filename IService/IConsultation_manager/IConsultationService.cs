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
        Task<ResponseDTO> GetConsultType();
        Task<List<AddandUpdateConsultTypeReqDTO>> GetConsultTypeArray();
        Task<ResponseDTO> RemoveConsultType(AddandUpdateConsultTypeReqDTO obj);
        Task<ResponseDTO> ERMBookAppointment(Book_appointmentReqDTO obj);
        Task<ResponseDTO> ERMReschedulAppointment(AppointmentDateReqDTO obj);
    }
}
