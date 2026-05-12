using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IToken;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SharpCompress;
using System.Net.Http;
using System.Text;

namespace chc_pharma_API.Service.Common_manager
{
    public class PaymentService : IPaymentService
    {

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;

        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");
        private readonly HttpClient _httpClient;

        public PaymentService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _httpClient = new HttpClient();
        }

        public async Task<ResponseDTO> AddandUpdatePayment(PaymentReqDTO obj)
        {
            ErrorMessage = string.Empty;
            try
            {
                return new ResponseDTO(await UpdatePayment(obj) ? (obj.patient_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<bool> UpdatePayment(PaymentReqDTO obj)
        {
            string query = string.Empty;
            try
            {
                if (obj.payment_id == 0) query = PaymentReqDTO.payment_details_insert();
                else query = PaymentReqDTO.payment_details_update();

                int changed = await _dp.Execute(query, obj, Ecom_db);
                return changed > 0 ? true:false;
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return false;
        }




        public async Task<ResponseDTO> GetPaymentDetails(PaymentReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetPaymentList(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<PaymentReqDTO>> GetPaymentList(PaymentReqDTO obj)
        {            
            try
            {                
                var data = (await _dp.SelectQuery<PaymentReqDTO>(PaymentReqDTO.payment_details_select(), obj, Ecom_db)).ToList();
                return data;
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new List<PaymentReqDTO>();
        }

        public async Task<PaymentReqDTO> GetPaymentObj(PaymentReqDTO obj)
        {            
            try
            {
                return(await GetPaymentList(obj)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new PaymentReqDTO();
        }

        public async Task<PaymentDetails> GetPaymentDetailsFromRazorpay(string paymentId)
        {
            try
            {
                // Create the Razorpay API URL for fetching payment details
                string url = $"https://api.razorpay.com/v1/payments/{paymentId}";

                // Setup Basic Authentication with Razorpay Secret Key
                var byteArray = Encoding.ASCII.GetBytes($"{CommonFunctions.razorpayKey}:{CommonFunctions.razorpaySecret}");
                var content = new StringContent("", Encoding.UTF8, "application/json");

                // Add Authorization header for Basic Authentication
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                // Make the API call to Razorpay
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode(); // Throws an exception if not successful

                // Parse the response content into PaymentDetails object
                string responseContent = await response.Content.ReadAsStringAsync();
                var paymentDetails = JsonConvert.DeserializeObject<PaymentDetails>(responseContent);

                return paymentDetails; // Return the payment details
            }
            catch (Exception ex)
            {
                // Log any errors
                throw new Exception($"Error fetching payment details: {ex.Message}");
            }
        }
        public async Task<bool> IsTransactionAlreadyProcessed(string transaction_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = PaymentReqDTO.transaction_duplicate();
                var result  = await _dp.SelectQuery<PaymentReqDTO>(query, new { transaction_id = @transaction_id }, Ecom_db);
                return result.Any();
            }
            catch(Exception ex)
            {
                CommonFunctions.ILoging("", ex.Message);
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return false;
        }

    }
}
