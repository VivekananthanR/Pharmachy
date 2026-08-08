using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.Service.User_manager;
using Google.Apis.Http;
using System.Text.Json;

namespace chc_pharma_API.Service.Common_manager
{
    public class HelperService : IHelperService
    {
        private readonly IDapperSqlService _dp;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");
        private readonly System.Net.Http.IHttpClientFactory _httpClientFactory;


        public HelperService(IDapperSqlService dp, System.Net.Http.IHttpClientFactory httpClientFactory)
        {
            _dp = dp;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _httpClientFactory = httpClientFactory;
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

        //public async Task<Employee> GetEmployeeDetail(string EmployeeId)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var apiUrl = "http://api.chchealthcare.in/MobileAPI/api/MIS/GetEmployeeDetails?EmployeeId=" + EmployeeId;
        //    var response = await client.GetAsync(apiUrl);
        //    var responseBody = await response.Content.ReadAsStringAsync();
        //    var employeeResponse = JsonSerializer.Deserialize<ApiResponse>(responseBody, new JsonSerializerOptions
        //    {
        //        PropertyNameCaseInsensitive = true
        //    });
        //    return employeeResponse.data.FirstOrDefault();
        //}
        public async Task<Employee> GetEmployeeDetail(string EmployeeId)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = "https://meterboxapi.chcpharmacy.com/MobileAPI/api/MIS/GetEmployeeDetails?EmployeeId=" + EmployeeId;
            var response = await client.GetAsync(apiUrl);
            var responseBody = await response.Content.ReadAsStringAsync();
            var employeeResponse = JsonSerializer.Deserialize<ApiResponse>(responseBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return employeeResponse.data.FirstOrDefault();
        }

        public async Task<ResponseDTO> Coins_Credit_Debit(Coins_Credit_DebitReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                decimal currentCoins = 0;
                query = Coins_Credit_DebitReqDTO.coins_trans_select();
                var data = (await _dp.SelectQuery<Coins_Credit_DebitReqDTO>(query, obj, Ecom_db)).ToList();
                if (data.Count > 0)
                {
                    currentCoins = data.Sum(x => x.credited_coins - x.debited_coins);
                }
                obj.total_coins = currentCoins + obj.credited_coins - obj.debited_coins;

                query = Coins_Credit_DebitReqDTO.coins_trans_insert();
                await _dp.Execute(query, obj, Ecom_db);

                query = Coins_Credit_DebitReqDTO.patients_update();
                await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(true, "Coins Updated");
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
