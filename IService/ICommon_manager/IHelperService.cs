using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.Service.User_manager;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IHelperService
    {
        Task<OrderReqDTO> GetLiveOrderStatus(long patient_id);
        Task<Employee> GetEmployeeDetail(string EmployeeId);
        Task<ResponseDTO> Coins_Credit_Debit(Coins_Credit_DebitReqDTO obj);
    }
}
