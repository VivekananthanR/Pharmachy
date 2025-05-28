using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface ICallsService
    {
        Task<ResponseDTO> InitiateCall(InitiateCallReqDTO request);
        Task<ResponseDTO> AcceptCall(AcceptCallReqDTO request);
        Task<ResponseDTO> EndCall(EndCallReqDTO request);

    }
}
