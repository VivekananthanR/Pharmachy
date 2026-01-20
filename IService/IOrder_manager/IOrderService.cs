using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.IService.IOrder_manager
{
    public interface IOrderService
    {
        Task<ResponseDTO> AddUpdateCart(CardReqDTO? obj = null, List<CardReqDTO>? objList = null);
        Task<ResponseDTO> GetCartList(long patient_id);
        Task<ResponseDTO> ClearCartList(long patient_id);
        Task<ResponseDTO> PlaceOrder(OrderReqDTO Obj);
        Task<ResponseDTO> GetOrderList(OrderReqDTO obj);
        Task<ResponseDTO> CheckOrderInProgress(long patient_id);
        Task<List<OrderReqDTO>> GetOrderArray(OrderReqDTO obj);
        Task<ResponseDTO> AddUpdateDeliveryDetails(DeliveryReqDTO obj);
        Task<ResponseDTO> GetDeliveryDetails(DeliveryReqDTO obj);
        Task<ResponseDTO> AddUpdateReviews(ReviewReqDTO obj);
        Task<ResponseDTO> GetReview(ReviewReqDTO obj);

        //Product_order_review
        Task<ResponseDTO> AddUpdateProductReviews(AddUpdateProductReviewReqDTO obj);
        Task<ResponseDTO> GetProductReview(ProductReviewResDTO obj);

        Task<ResponseDTO> OrderDetails(OrderDetailsReqDTO obj);
        Task<ResponseDTO> GetOrderDetails(long order_id);
        Task<ResponseDTO> UpdateOrderDetails(UpdateOrderDetailsReqDTO obj);
        Task<ResponseDTO> GetCheckOutSummary(GetCheckOutSummaryReqDTO obj);
    }
}
