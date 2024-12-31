using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IOrder_manager;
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
        private readonly IHomeService _homeService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public OrderService(IDapperSqlService dp, IConfiguration config, IStandardService standardService, IHomeService homeService)
        {
            _dp = dp;
            _config = config;
            _standardService = standardService;
            _homeService = homeService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
        }

        public async Task<ResponseDTO> AddUpdateCart(CardReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            int changed = 0;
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
                changed = await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.Updated_Successfully : ResponseMessage.Failed);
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

        public async Task<ResponseDTO> GetOrderList(long patient_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = OrderReqDTO.orders_select();
                var parameters = new
                {
                    patient_id = patient_id,
                    doctor_id = 0
                };
                var data = (await _dp.SelectQuery<OrderReqDTO>(query, parameters, Ecom_db)).ToList();

                if (data.Count > 0)
                {
                   foreach(var item in data)
                    {
                        query = OrderItemsReqDTO.order_items_select();
                        item.orderItemsReqDTOs = (await _dp.SelectQuery<OrderItemsReqDTO>(query, new { order_id = item.order_id }, Ecom_db)).ToList();
                        if(item.orderItemsReqDTOs.Count > 0)
                        {
                            foreach(var subItem in item.orderItemsReqDTOs)
                            {
                                GetProductListReqDTO obj = new GetProductListReqDTO();
                                obj.ProductCode = subItem.ProductCode;
                                subItem.ProductList2ResDTO = await _homeService.GetProductListObj(obj);
                            }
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


    }
}
