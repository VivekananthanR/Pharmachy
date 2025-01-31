using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IPayment_manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Payment_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {

        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        #region HttpPost=api/Payment/AddandUpdatePayment
        [HttpPost("AddandUpdatePayment")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdatePayment(PaymentReqDTO obj)
        {
            return await _paymentService.AddandUpdatePayment(obj);
        }
        #endregion

        #region HttpPost=api/Payment/GetPaymentDetails
        [HttpPost("GetPaymentDetails")]
        public async Task<ActionResult<ResponseDTO>> GetPaymentDetails(PaymentReqDTO obj)
        {
            return await _paymentService.GetPaymentDetails(obj);
        }
        #endregion
    }
}
