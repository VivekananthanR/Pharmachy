using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IOrder_manager;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IStandard_api;
using chc_pharma_API.IService.IToken;
using System.IO;

namespace chc_pharma_API.Service.Order_manager
{
    public class OrderService : IOrderService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly IStandardService _standardService;
        private readonly IPaymentService _paymentService;
        private readonly IHomeService _homeService;
        private readonly IQikberrychatService _iqberrychatService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public OrderService(IDapperSqlService dp, IConfiguration config, IStandardService standardService, IHomeService homeService, IPaymentService paymentService, IQikberrychatService iqberrychatService)
        {
            _dp = dp;
            _config = config;
            _standardService = standardService;
            _homeService = homeService;
            _paymentService = paymentService;
            _iqberrychatService = iqberrychatService;

            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
        }

        public async Task<ResponseDTO> AddUpdateCart(CardReqDTO obj, List<CardReqDTO> objList)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            int changed = 0;
            try
            {

                if (objList != null && objList.Count() > 0)
                {
                    foreach (var item in objList)
                    {
                        changed = await AddUpdateCate(item);
                    }
                }
                else
                {
                    changed = await AddUpdateCate(obj);
                }

                return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.Updated_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<int> AddUpdateCate(CardReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = CardReqDTO.cart_check_select();
                var data = (await _dp.SelectQuery<CardReqDTO>(query, obj, Ecom_db)).FirstOrDefault();
                if (data != null)
                {
                    obj.cart_id = data.cart_id;
                    if (obj.quantity > 0)
                    {
                        query = CardReqDTO.cart_update();
                    }
                    else
                    {
                        query = CardReqDTO.cart_delete();
                    }
                }
                else
                {
                    query = CardReqDTO.cart_insert();
                }
                return await _dp.Execute(query, obj, Ecom_db);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return 0;
        }

        public async Task<ResponseDTO> AddUpdateDeliveryDetails(DeliveryReqDTO obj)
        {

            ErrorMessage = string.Empty;
            string query = string.Empty;
            int changed = 0;
            try
            {
                if (obj.delivery_id == 0) query = DeliveryReqDTO.delivery_details_insert();
                else query = DeliveryReqDTO.delivery_details_update();
                changed = await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(changed > 0, changed > 0 ? (obj.delivery_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddUpdateReviews(ReviewReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            int changed = 0;
            try
            {
                query = ReviewReqDTO.tbl_review_select();
                if ((await _dp.SelectQuery<dynamic>(query, obj, Ecom_db)).Any())
                {
                    query = ReviewReqDTO.review_update();
                }
                else
                {
                    query = ReviewReqDTO.review_insert();
                }

                changed = await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(changed > 0, changed > 0 ? (obj.review_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetCartList(long patient_id)
        {

            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = CardReqDTO.cart_select();
                var data = (await _dp.SelectQuery<CardReqDTO>(query, new { patient_id = patient_id }, Ecom_db)).ToList();
                if (data.Count > 0)
                {
                    foreach (var item in data)
                    {
                        GetProductListReqDTO obj = new GetProductListReqDTO();
                        obj.ProductCode = item.ProductCode;
                        item.ProductList = await _homeService.GetProductListObj(obj);
                    }
                }
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> ClearCartList(long patient_id)
        {

            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = CardReqDTO.clearCart_delete();
                int a = await _dp.Execute(query, new { patient_id = patient_id }, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? "Cart Clear" : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetDeliveryDetails(DeliveryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = DeliveryReqDTO.delivery_details_select();
                var data = (await _dp.SelectQuery<DeliveryReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetOrderList(OrderReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetOrderArray(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> CheckOrderInProgress(long patient_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var data = await GetLiveOrderStatus(patient_id);

                if (data != null)
                {
                    query = OrderItemsReqDTO.order_items_select();
                    data.orderItemsReqDTOs = (await _dp.SelectQuery<OrderItemsReqDTO>(query, new { order_id = data.order_id }, Ecom_db)).ToList();
                    if (data.orderItemsReqDTOs.Count > 0)
                    {
                        foreach (var subItem in data.orderItemsReqDTOs)
                        {
                            GetProductListReqDTO obj2 = new GetProductListReqDTO();
                            obj2.ProductCode = subItem.ProductCode;
                            subItem.ProductList2ResDTO = await _homeService.GetProductListObj(obj2);
                        }
                    }

                }

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<OrderReqDTO> GetLiveOrderStatus(long patient_id)
        {
            string query = $@"SELECT TOP 1 order_id,
                    patient_id,
                    doctor_id,
                    address_id,
                    billing_address_id,
                    clinic_id,
                    phone_no,
                    alt_phone_no,
                    order_datetime,
                    amount,
                    total_Tax_Percentage,
                    total_Tax_Amount,
                    delivery_charges,
                    used_hw_coins,
                    sub_total_amount,
                    net_payable,
                    order_by,
                    order_status,
                    distance_km,
                    payment_status,
                    verify_otp,
                    expected_arrival,
                    placed_datetime,confirmed_datetime,
                    shipped_datetime,
                    delivered_datetime,
                    canceled_datetime,
                    deleted_datetime,
                    is_active from tbl_orders
                    WHERE patient_id = @patient_id
                    AND delivered_datetime IS NULL
                    AND canceled_datetime IS NULL
                    AND is_active = 1
                    ORDER BY order_id DESC;";

             return (await _dp.SelectQuery<OrderReqDTO>(query, new { patient_id = patient_id }, Ecom_db)).FirstOrDefault();
        }



        public async Task<List<OrderReqDTO>> GetOrderArray(OrderReqDTO obj)
        {
            string query = OrderReqDTO.orders_select();
            var parameters = new
            {
                patient_id = obj.patient_id,
                order_id = obj.order_id,
                doctor_id = obj.doctor_id,
                order_status = obj.order_status
            };
            var data = (await _dp.SelectQuery<OrderReqDTO>(query, parameters, Ecom_db)).ToList();

            if (data.Count > 0)
            {
                foreach (var item in data)
                {
                    query = OrderItemsReqDTO.order_items_select();
                    item.orderItemsReqDTOs = (await _dp.SelectQuery<OrderItemsReqDTO>(query, new { order_id = item.order_id }, Ecom_db)).ToList();
                    if (item.orderItemsReqDTOs.Count > 0)
                    {
                        foreach (var subItem in item.orderItemsReqDTOs)
                        {
                            GetProductListReqDTO obj2 = new GetProductListReqDTO();
                            obj2.ProductCode = subItem.ProductCode;
                            subItem.ProductList2ResDTO = await _homeService.GetProductListObj(obj2);
                        }
                    }
                }
            }
            return data;
        }


        public async Task<ResponseDTO> GetReview(ReviewReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = ReviewReqDTO.review_select();
                var data = (await _dp.SelectQuery<ReviewReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> PlaceOrder(OrderReqDTO Obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = OrderReqDTO.orders_insert();
                Obj.verify_otp = CommonFunctions.GenerateOtp(4);
                Obj.order_id = Convert.ToInt64(await _dp.ExecuteAndGetId(query, Obj, Ecom_db));

                if (Obj.order_id > 0)
                {
                    foreach (var item in Obj.orderItemsReqDTOs)
                    {
                        item.order_id = Obj.order_id;
                    }

                    query = OrderItemsReqDTO.order_items_insert();
                    await _dp.Execute(query, Obj.orderItemsReqDTOs, Ecom_db);

                    if (Obj.transaction_id != null && Obj.transaction_id != "")
                    {
                        var data = await _paymentService.GetPaymentDetailsFromRazorpay(Obj.transaction_id);

                        PaymentReqDTO paymentReqDTO = new PaymentReqDTO();
                        paymentReqDTO.order_id = Obj.order_id;
                        paymentReqDTO.patient_id = Obj.patient_id;

                        paymentReqDTO.payment_method = data?.Method;
                        paymentReqDTO.payment_datetime = DateTime.Now;

                        paymentReqDTO.payment_status = "completed";
                        paymentReqDTO.transaction_id = Obj.transaction_id;
                        paymentReqDTO.amount = Obj.net_payable;

                        await _paymentService.UpdatePayment(paymentReqDTO);
                    }

                    await ClearCartList(Obj.patient_id);

                    return new ResponseDTO(true, "Order Placed Successfully");
                }
                else
                {
                    return new ResponseDTO(false, "Failed");
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(Obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> OrderDetails(OrderDetailsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = OrderDetailsReqDTO.orders_select(obj);
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, OrderDetailsResDTO>(query, obj, Ecom_db);
                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };

                return new ResponseDTO(response);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }



        public async Task<ResponseDTO> GetOrderDetails(long order_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = OrderDetailsReqDTO.orders_select();
                var data = (await _dp.SelectQuery<OrderDetailsResDTO2>(query, new { order_id = order_id }, Ecom_db)).FirstOrDefault();
                if (data != null)
                {
                    query = OrderDetailsReqDTO.order_items_select();
                    data.orderItemDetails = (await _dp.SelectQuery<OrderItemDetails>(query, new { order_id = order_id }, Ecom_db)).ToList();
                }
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(order_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> UpdateOrderDetails(UpdateOrderDetailsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                if (obj.clinic_id == null || obj.clinic_id == 0) obj.clinic_id = null;

                if (obj.delivery_id != null && obj.delivery_id != 0)
                {
                    query = UpdateOrderDetailsReqDTO.delivery_details_update();
                    await _dp.Execute(query, obj, Ecom_db);
                }
                else
                {
                    if (obj.emp_id != null && obj.emp_id != 0)
                    {
                        query = UpdateOrderDetailsReqDTO.delivery_details_insert();
                        await _dp.Execute(query, obj, Ecom_db);
                    }
                }

                var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.orders_select(), obj, Ecom_db)).FirstOrDefault();

                obj.past_datetime = obj.past_datetime == null ? DateTime.Now : obj.past_datetime;
                if (obj.order_status == "confirmed")
                {
                    query = UpdateOrderDetailsReqDTO.orders_update_confirmation();
                    await _dp.Execute(query, obj, Ecom_db);
                    ChcOrderConfirmationReqDTO cOC = new ChcOrderConfirmationReqDTO();
                    cOC.phone_no = data.phone_no;
                    cOC.patient_name = data.patient_name;
                    cOC.deliveryed_by = data.clinic_name+" "+data.clinic_location+" ("+ data.emp_name+")";
                    cOC.order_id = data.order_id.ToString();
                    await _iqberrychatService.Chc_Order_Confirmation(cOC);
                }
                else if (obj.order_status == "shipped")
                {
                    query = UpdateOrderDetailsReqDTO.orders_update_shipped();
                    await _dp.Execute(query, obj, Ecom_db);
                    ChcDispatchConfirmationReqDTO cDC = new ChcDispatchConfirmationReqDTO();
                    cDC.phone_no = data.phone_no;
                    cDC.patient_name = data.patient_name;
                    cDC.deliveryed_by = data.clinic_name + " " + data.clinic_location + " (" + data.emp_name + ")";
                    cDC.otp = data.otp.ToString();
                    cDC.order_id = data.order_id.ToString();
                    await _iqberrychatService.Chc_Dispatch_Confirmation(cDC);
                }
                else if (obj.order_status == "delivered")
                {
                    query = UpdateOrderDetailsReqDTO.orders_update_delivered();
                    await _dp.Execute(query, obj, Ecom_db);

                    ChcDeliveryConfirmationReqDTO cDC = new ChcDeliveryConfirmationReqDTO();
                    cDC.phone_no = data.phone_no;
                    cDC.patient_name = data.patient_name;
                    cDC.order_id = data.order_id.ToString();
                    cDC.delivery_address = data.house_no_and_name + " " + data.street_name + " " + data.area_name + " " + data.city + " " + data.postal_code;
                    cDC.google_review_link = data.google_review_link;
                    await _iqberrychatService.Chc_Delivery_Confirmation(cDC);
                }
                else if (obj.order_status == "cancelled")
                {
                    query = UpdateOrderDetailsReqDTO.orders_update_cancelled();
                    await _dp.Execute(query, obj, Ecom_db);
                }
                else
                {
                    query = UpdateOrderDetailsReqDTO.orders_update_remarks();
                    await _dp.Execute(query, obj, Ecom_db);
                }

                return new ResponseDTO(true, ResponseMessage.Updated_Successfully);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> GetCheckOutSummary(GetCheckOutSummaryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {


                

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

    }
}
