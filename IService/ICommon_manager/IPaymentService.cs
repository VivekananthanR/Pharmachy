using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IPaymentService
    {
        Task<ResponseDTO> AddandUpdatePayment(PaymentReqDTO obj);
        Task<bool> UpdatePayment(PaymentReqDTO obj);
        Task<ResponseDTO> GetPaymentDetails(PaymentReqDTO obj);
        Task<List<PaymentReqDTO>> GetPaymentList(PaymentReqDTO obj);
        Task<PaymentReqDTO> GetPaymentObj(PaymentReqDTO obj);
        Task<PaymentDetails> GetPaymentDetailsFromRazorpay(string paymentId);
        Task<bool> IsTransactionAlreadyProcessed(string transaction_id);    
    }
}
