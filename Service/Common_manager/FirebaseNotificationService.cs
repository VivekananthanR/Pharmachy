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
        private readonly IDeviceTokenService _deviceTokenService;

        private readonly Dictionary<string, FirebaseMessaging> _messagingClients;

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public FirebaseNotificationService(IDeviceTokenService deviceTokenService, IDapperSqlService dp, IConfiguration config)
        {

            _deviceTokenService = deviceTokenService;

            _dp = dp;
            _config = config;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");

            _messagingClients = new Dictionary<string, FirebaseMessaging>();
            InitializeFirebaseApps();
        }

        private void InitializeFirebaseApps()
        {
            // Pharmacy App
            var pharmacyApp = FirebaseApp.GetInstance("pharmacyApp") ??
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile("Firebase/chc-pharmacy-firebase-adminsdk.json"),
                    ProjectId = "chc-pharmacy-9fc37"
                }, "pharmacyApp");
            _messagingClients["pharmacyApp"] = FirebaseMessaging.GetMessaging(pharmacyApp);

            // Doctor App
            var doctorApp = FirebaseApp.GetInstance("doctorApp") ??
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile("Firebase/chc-doctor-firebase-adminsdk.json"),
                    ProjectId = "chc-doctor"
                }, "doctorApp");
            _messagingClients["doctorApp"] = FirebaseMessaging.GetMessaging(doctorApp);

            // Delivery App
            var deliveryApp = FirebaseApp.GetInstance("deliveryApp") ??
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile("Firebase/chc-delivery-firebase-adminsdk.json"),
                    ProjectId = "chc-delivery"
                }, "deliveryApp");
            _messagingClients["deliveryApp"] = FirebaseMessaging.GetMessaging(deliveryApp);

            // Dashboard Web
            var dashboardWeb = FirebaseApp.GetInstance("dashboardWeb") ??
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile("Firebase/chc-pharmacy-dashboard-firebase-adminsdk.json"),
                    ProjectId = "chc-pharmacy-dashboard"
                }, "dashboardWeb");
            _messagingClients["dashboardWeb"] = FirebaseMessaging.GetMessaging(dashboardWeb);
        }


        public async Task<string> SendNotificationToDevice(string deviceToken, string title, string body, Dictionary<string, string> data = null, string appType = null)
        {
            var message = new Message()
            {
                Token = deviceToken,
                Notification = new Notification
                {
                    Title = title,
                    Body = body
                },
                // Additional Android settings
                Android = new AndroidConfig()
                {
                    Priority = Priority.High
                },

                // Additional iOS settings
                Apns = new ApnsConfig()
                {
                    Aps = new Aps()
                    {
                        ContentAvailable = true,
                        Alert = new ApsAlert
                        {
                            Title = title,
                            Body = body
                        }
                    }
                },
                Data = data
            };


            try
            {
                return await SendMessageAsync(appType,message);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<string> SendMessageAsync(string appType, Message message)
        {
            if (!_messagingClients.TryGetValue(appType, out var messaging))
            {
                throw new ArgumentException($"Invalid app type: {appType}");
            }

            try
            {
                return await messaging.SendAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending message: {ex.Message}");
                CommonFunctions.ILoging(message, ex.ToString());
                throw; 
            }
        }

        //public async Task<BatchResponse> SendNotificationToDevices(List<string> deviceTokens, string title, string body, Dictionary<string, string> data = null)
        //{
        //    string query = string.Empty;
        //    var messages = deviceTokens.Select(token => new Message()
        //    {
        //        Token = token,
        //        Notification = new Notification
        //        {
        //            Title = title,
        //            Body = body
        //        },
        //        Data = data
        //    }).ToList();

        //    try
        //    {
        //        return await _messaging.SendAllAsync(messages);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle exception
        //        throw;
        //    }
        //}


        public async Task<bool> SendToDevice(DeviceNotificationRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.DeviceToken))
                {
                    CommonFunctions.ILoging(request, "[FCM ERROR] Invalid request or DeviceToken is NULL");
                    return false;
                }
                //var datas = await _deviceTokenService.GetTokensForUser(request.DeviceToken,request.appName);

                //foreach (var token in datas)
                //{

                string getTookensForUser = request.DeviceToken;

                    var result = await SendNotificationToDevice(
                                    getTookensForUser,
                                    request.Title,
                                    request.Body,
                                    request.Data,
                                    request.appName);

                string query = $@"INSERT INTO {Tbl.push_notification}
                        (to_gu_id, deviceToken, title, body, data, message_id)
                        VALUES(@to_gu_id, @deviceToken, @title, @body, @data, @message_id)";

                string data = request.Data != null ? CommonFunctions.DictionaryToString(request.Data):null;

                    int changes = await _dp.Execute(query, new { to_gu_id = request.DeviceToken, deviceToken = getTookensForUser, title = request.Title, body = request.Body, data = data, message_id = result }, Ecom_db);
                //}
                //string getTookensForUser = ((await _deviceTokenService.GetTokensForUser(request.DeviceToken)).FirstOrDefault()).ToString();


                return true;

            }
            catch (Exception e)
            {
                CommonFunctions.ILoging("", e.ToString());
                return false;
            }
        }

        //public async Task<bool> SendToDevice(DeviceNotificationRequest request)
        //{
        //    try
        //    {
        //        // 1. Indha user-ku irukkura ELLA tokens-aiyum list-ah edukkurom
        //        var tokenList = await _deviceTokenService.GetMultipleTokenForUsers(new List<string> { request.DeviceToken }, request.appName);

        //        if (tokenList == null || !tokenList.Any()) return false;

        //        foreach (var tokenData in tokenList)
        //        {
        //            if (string.IsNullOrEmpty(tokenData.token)) continue;

        //            // 2. Ovvoru device-kum anupuroom
        //            var result = await SendNotificationToDevice(
        //                            tokenData.token,
        //                            request.Title,
        //                            request.Body,
        //                            request.Data,
        //                            request.appName);

        //            // 3. Database entry for each device
        //            string query = $@"INSERT INTO {Tbl.push_notification} ...";
        //            // ... Execute query ...
        //        }
        //        return true;
        //    }
        //    catch (Exception e)
        //    {
        //        CommonFunctions.ILoging("Multi-Send Error", e.ToString());
        //        return false;
        //    }
        //}

        public async Task<ResponseDTO> GetNotificationList(GetDeliveryBoyNotificationListReqDTO obj)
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
