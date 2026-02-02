using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IOrder_manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace chc_pharma_API.Controllers.Order_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        #region HttpPost=api/Order/AddUpdateCartSingle
        [HttpPost("AddUpdateCartSingle"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateCartSingle([FromHeader] string Authorization,CardReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _orderService.AddUpdateCart(obj);
        }
        #endregion

        #region HttpPost=api/Order/AddUpdateCartBulk
        [HttpPost("AddUpdateCartBulk"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateCartBulk([FromHeader] string Authorization,List<CardReqDTO> objList)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            foreach (CardReqDTO obj in objList) {
                obj.patient_id = claimResult.id;
            }
            return await _orderService.AddUpdateCart(null,objList);
        }
        #endregion

        #region HttpGet=api/Order/GetCartList
        [HttpGet("GetCartList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetCartList([FromHeader] string Authorization)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);

            return await _orderService.GetCartList(claimResult.id);
        }
        #endregion

        #region HttpGet=api/Order/ClearCartList
        [HttpGet("ClearCartList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> ClearCartList([FromHeader] string Authorization)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);

            return await _orderService.ClearCartList(claimResult.id);
        }
        #endregion



        #region HttpPost=api/Order/PlaceOrder
        [HttpPost("PlaceOrder"), Authorize]
        public async Task<ActionResult<ResponseDTO>> PlaceOrder([FromHeader] string Authorization, OrderReqDTO Obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            Obj.patient_id = claimResult.id;

            return await _orderService.PlaceOrder(Obj);
        }
        #endregion

        #region HTTPPOST=api/Order/GetOrderList
        [HttpPost("GetOrderList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetOrderList([FromHeader] string Authorization, OrderReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _orderService.GetOrderList(obj);
        }
        #endregion

        #region HttpGet=api/Order/CheckOrderInProgress
        [HttpGet("CheckOrderInProgress"), Authorize]
        public async Task<ActionResult<ResponseDTO>> CheckOrderInProgress([FromHeader] string Authorization)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _orderService.CheckOrderInProgress(claimResult.id);
        }
        #endregion




        #region HttpPost=api/Order/AddUpdateDeliveryDetails
        [HttpPost("AddUpdateDeliveryDetails")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateDeliveryDetails(DeliveryReqDTO obj)
        {
            return await _orderService.AddUpdateDeliveryDetails(obj);
        }
        #endregion

        #region HttpPost=api/Order/GetDeliveryDetails
        [HttpPost("GetDeliveryDetails")]
        public async Task<ActionResult<ResponseDTO>> GetDeliveryDetails(DeliveryReqDTO obj)
        {
            return await _orderService.GetDeliveryDetails(obj);
        }
        #endregion

        #region HttpPost=api/Order/AddUpdateReviews
        [HttpPost("AddUpdateReviews"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateReviews([FromHeader] string Authorization, ReviewReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _orderService.AddUpdateReviews(obj);
        }
        #endregion

        #region HttpPost=api/Order/GetReview
        [HttpPost("GetReview")]
        public async Task<ActionResult<ResponseDTO>> GetReview(ReviewReqDTO obj)
        {
            return await _orderService.GetReview(obj);
        }
        #endregion

        //product-order-review
        #region HttpPost=api/Order/AddUpdateProductReviews
        [HttpPost("AddUpdateProductReviews"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateProductReviews([FromHeader]string authorization, [FromForm] AddUpdateProductReviewReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(authorization);
                obj.created_by = claimResult.id;
            return await _orderService.AddUpdateProductReviews(obj);
        }
        #endregion

        #region HttpPost=api/Order/GetProductReview
        [HttpPost("GetProductReview")]
        public async Task<ActionResult<ResponseDTO>> GetProductReview(ProductReviewReqDTO obj)
        {
            return await _orderService.GetProductReview(obj);
        }
        #endregion



        #region HttpPost=api/Order/OrderDetails
        [HttpPost("OrderDetails"),Authorize]
        public async Task<ActionResult<ResponseDTO>> OrderDetails(OrderDetailsReqDTO obj)
        {
            return await _orderService.OrderDetails(obj);
        }
        #endregion



        #region HttpGet=api/Order/GetOrderDetails?order_id=
        [HttpGet("GetOrderDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetOrderDetails(long order_id)
        {
            return await _orderService.GetOrderDetails(order_id);
        }
        #endregion


        #region HttpPost=api/Order/UpdateOrderDetails
        [HttpPost("UpdateOrderDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> UpdateOrderDetails(UpdateOrderDetailsReqDTO obj)
        {
            return await _orderService.UpdateOrderDetails(obj);
        }
        #endregion


        #region HttpPost=api/Order/GetCheckOutSummary
        [HttpPost("GetCheckOutSummary"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetCheckOutSummary([FromHeader] string Authorization, GetCheckOutSummaryReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            obj.phone_no = claimResult.phone_no;
            return await _orderService.GetCheckOutSummary(obj);
        }
        #endregion





    }
}
