using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IDoctor_manager
{
    public interface IDoctorService
    {
        Task<ResponseDTO> AddSpecialityType(AddSpecialityTypeReqDTO obj);
        //Task<ResponseDTO> UploadImgSpecialityType(UploadImgReqDTO obj);
        Task<ResponseDTO> GetSpecialityType(string specialty_type);
        Task<ResponseDTO> GetSpecialityType_SP(GetSpecialityType_SPReqDTO obj);
        //priority update 
        Task<ResponseDTO> UpdateDoctorSpecialtyTypePriority(UpdateDoctorSpecialtyTypePriorityReqDTO obj);
        Task<ResponseDTO> RemoveSpecialityType(long speciality_type_id);

        Task<ResponseDTO> AddUpdateLanguages(AddUpdateLanguagesReqDTO obj);
        Task<ResponseDTO> GetLanguagesMaster(int languages_id);
        Task<List<AddUpdateLanguagesReqDTO>> LanguagesGetList(int languages_id);
        Task<ResponseDTO> UpdatePriorityLanguages(AddUpdateLanguagesReqDTO obj);

        Task<ResponseDTO> AddUpdateDoctor(DoctorReqDTO obj);
        Task<ResponseDTO> SaveDoctorLanguages(long doctors_id, List<int> languages);


        Task<ResponseDTO> UploadImgDoctor(UploadImgReqDTO obj);
        Task<ResponseDTO> GetDoctorList(DoctorReqDTO obj);
        Task<ResponseDTO> GetAvailableDoctorList(GetAvailableDoctorListReqDTO obj);
        Task<ResponseDTO> EditGetDoctorDetails(long doctor_id);
        Task<ResponseDTO> Change_Doctor_Account_Status(DoctorReqDTO obj);
        Task<ResponseDTO> GetDoctorObj(DoctorReqDTO obj);
        Task<List<DoctorReqDTO>> GetDoctorArray(DoctorReqDTO obj);
        Task<ResponseDTO> AddUpdateDoctorAvailableDay(DoctorAvailableReqDTO obj);
        Task<ResponseDTO> GetDoctorAvailableDayList(DoctorAvailableReqDTO obj);
        Task<List<DoctorAvailableReqDTO>> GetDoctorAvailableDayArray(DoctorAvailableReqDTO obj);
        Task<ResponseDTO> AddUpdateDoctorAvailableDayTime(DoctorDayTimeReqDTO obj);
        Task<ResponseDTO> GetDoctorAvailableDayTimeList(DoctorDayTimeReqDTO obj);
        Task<List<DoctorDayTimeReqDTO>> GetDoctorAvailableDayTimeArray(DoctorDayTimeReqDTO obj);
        Task<ResponseDTO> GetDoctorCurrentAvailableList(GetDoctorCurrentAvailableListReqDTO obj);
        Task<ResponseDTO> UpdateDoctorAvailableTime(UpdateDoctorAvailableTimeReqDTO obj);
        Task<ResponseDTO> DoctorLogin(DoctorLoginReqDTO obj);
        Task<ResponseDTO> TapToOnlineOffline(TapToOnlineOfflineReqDTO obj);
        Task<ResponseDTO> GetUpComingAppointmentList(GetUpComingAppointmentListReqDTO obj);
        Task<ResponseDTO> GetPastAppointmentList(GetPastAppointmentListReqDTO obj);
    }
}
