using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IConsultation_manager
{
    public interface IPhysiotheraphyService
    {
        Task<ResponseDTO> AddUpdate_Physiotheraphy_specialty_type(AddUpdate_Physiotheraphy_specialty_typeReqDTO obj);
        Task<ResponseDTO> PhysiotheraphyUploadImgSpecialityType(UploadImgReqDTO obj);
        Task<ResponseDTO> GetPhysiotheraphySpecialityType(string specialty_type);
        Task<ResponseDTO> GetPhysiotheraphySpecialityType_SP(GetPhysiotheraphySpecialityType_SPReqDTO obj );
        Task<ResponseDTO> RemovePhysiotheraphySpecialityType(long physiotherapy_specialty_type_id);
       
    }
}
    