using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IDoctor_manager
{
    public interface IDoctorService
    {
        Task<ResponseDTO> AddSpecialityType(AddSpecialityTypeReqDTO obj);
        Task<ResponseDTO> UploadImgSpecialityType(UploadImgReqDTO obj);
        Task<ResponseDTO> GetSpecialityType(string speciality_type);
        Task<ResponseDTO> RemoveSpecialityType(long speciality_type_id);
    }
}
