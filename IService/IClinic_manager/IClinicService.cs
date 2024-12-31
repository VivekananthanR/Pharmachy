using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IClinic_manager
{
    public interface IClinicService
    {
        Task<ResponseDTO> AddUpdateClinic(ClinicReqDTO obj);
    }
}
