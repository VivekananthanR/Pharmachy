using FirebaseAdmin.Messaging;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.Common;
using chc_pharma_API.IService.ICommon_manager;
using Microsoft.AspNetCore.Mvc;
using chc_pharma_API.Controllers.Common_manager;
using System.Runtime.Intrinsics.Arm;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ReqDTO;

namespace chc_pharma_API.Service.Common_manager
{
    public class FirebaseNotificationService : IFirebaseNotificationService
    {
        private readonly FirebaseMessaging _messaging;
        private readonly IDeviceTokenService _deviceTokenService;

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public FirebaseNotificationService(IDeviceTokenService deviceTokenService, IDapperSqlService dp, IConfiguration config)
        {
            // Initialize FirebaseApp only once
            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile("firebase-adminsdk.json")
                });
            }
            _deviceTokenService = deviceTokenService;
            _messaging = FirebaseMessaging.DefaultInstance;

            _dp = dp;
            _config = config;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
        }


        public async Task<string> SendNotificationToDevice(string deviceToken, string title, string body, Dictionary<string, string> data = null)
        {
            var message = new Message()
            {
                Token = deviceToken,
                Notification = new Notification
                {
                    Title = title,
                    Body = body
                },
                Data = data
            };


            try
            {

                return await _messaging.SendAsync(message);
            }
            catch (Exception ex)
            {
                // Handle exception (log it, etc.)
                throw;
            }
        }

        public async Task<BatchResponse> SendNotificationToDevices(List<string> deviceTokens, string title, string body, Dictionary<string, string> data = null)
        {
            string query = string.Empty;
            var messages = deviceTokens.Select(token => new Message()
            {
                Token = token,
                Notification = new Notification
                {
                    Title = title,
                    Body = body
                },
                Data = data
            }).ToList();

            try
            {
                return await _messaging.SendAllAsync(messages);
            }
            catch (Exception ex)
            {
                // Handle exception
                throw;
            }
        }


        public async Task<bool> SendToDevice(DeviceNotificationRequest request)
        {
            try
            {
                string getTookensForUser = ((await _deviceTokenService.GetTokensForUser(request.DeviceToken)).FirstOrDefault()).ToString();

                var result = await SendNotificationToDevice(
                                getTookensForUser,
                                request.Title,
                                request.Body,
                                request.Data);

                string query = $@"INSERT INTO {Tbl.push_notification}
                                (to_gu_id, deviceToken, title, body, data, message_id)
                                VALUES(@to_gu_id, @deviceToken, @title, @body, @data, @message_id)";

                string data = CommonFunctions.DictionaryToString(request.Data);
                int changes = await _dp.Execute(query, new { to_gu_id = request.DeviceToken, deviceToken = getTookensForUser, title = request.Title, body = request.Body, data = data, message_id = result }, Ecom_db);

                return true;

            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> SendToDevices(MultiDeviceNotificationRequest request)
        {
            var result = await SendNotificationToDevices(
               request.DeviceTokens,
               request.Title,
               request.Body,
               request.Data);

            return true;
        }


        public async Task<ResponseDTO> GetDeliveryBoyNotificationList(GetDeliveryBoyNotificationListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetDeliveryBoyNotificationListReqDTO.push_notification_select();
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, GetDeliveryBoyNotificationListResDTO>(query, obj, Ecom_db);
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
    }

}
