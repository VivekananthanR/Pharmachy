using chc_pharma_API.Common;
using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using FirebaseAdmin.Messaging;
using Newtonsoft.Json.Linq;

namespace chc_pharma_API.Service.Common_manager
{
    public class CallsService : ICallsService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly IDeviceTokenService _deviceTokenService;
        private readonly IFirebaseNotificationService _firebaseNotificationService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");
        public CallsService(IDapperSqlService dp, IConfiguration config, IFirebaseNotificationService firebaseNotificationService, IDeviceTokenService deviceTokenService)
        {
            _dp = dp;
            _config = config;
            _firebaseNotificationService = firebaseNotificationService;
            _deviceTokenService = deviceTokenService;

            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");

        }

        public async Task<ResponseDTO> AcceptCall(AcceptCallReqDTO request)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AcceptCallReqDTO.call_select();
                var data = (await _dp.SelectQuery<CallsReqDTO>(query, request, Ecom_db)).FirstOrDefault();
                if (data != null)
                {

                    if (data.status != "ringing")
                    {
                        return new ResponseDTO(false, "Call Ended");
                    }

                    data.status = "ongoing";
                    data.acceptedAt = DateTime.UtcNow;
                    query = CallsReqDTO.call_update();
                    await _dp.Execute(query, data, Ecom_db);

                    //var datas = await _deviceTokenService.GetTokensForUser(data.callerId, request.app_name);

                    //foreach (var device_token in datas)
                    //{
                    //    await _firebaseNotificationService.SendMessageAsync(request.app_name, new Message
                    //    {
                    //        Token = device_token,
                    //        Data = new Dictionary<string, string>
                    //{
                    //    { "type", "call_accepted" },
                    //    { "channelName", data.channelName }
                    //}
                    //    });
                    //}

                    return new ResponseDTO(new { token = data.token });
                }
                else
                {
                    return new ResponseDTO(false, "Call Not Found");
                }

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EndCall(EndCallReqDTO request)
        {

            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AcceptCallReqDTO.call_select();
                var data = (await _dp.SelectQuery<CallsReqDTO>(query, request, Ecom_db)).FirstOrDefault();
                if (data != null)
                {

                    data.status = "ended";
                    data.endedAt = DateTime.UtcNow;

                    query = CallsReqDTO.call_update();
                    await _dp.Execute(query, data, Ecom_db);
                    string recevier_token = string.Empty;

                    if((data.caller_type == "doctor" && request.app_name == "doctorApp") || (data.caller_type == "patient" && request.app_name == "pharmacyApp"))
                    {
                        recevier_token = data.callerId;
                    }
                    else
                    {
                        recevier_token = data.receiverId;
                    }

                    var datas = await _deviceTokenService.GetTokensForUser(recevier_token, request.app_name);

                    foreach (var device_token in datas)
                    {
                        await _firebaseNotificationService.SendMessageAsync(request.app_name, new Message
                        {
                            Token = device_token,
                            Data = new Dictionary<string, string>
                    {
                        { "type", "call_ended" },
                        { "channelName", request.channelName }
                    }
                        });
                    }


                    return new ResponseDTO(true, "Call Ended");

                }

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> InitiateCall(InitiateCallReqDTO request)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                var call = new CallsReqDTO
                {
                    channelName = request.ChannelName,
                    callerId = request.CallerId,
                    receiverId = request.ReceiverId,
                    startedAt = DateTime.UtcNow,
                    status = "ringing",
                    caller_type = request.CallerType,
                    token = request.token
                };
                query = CallsReqDTO.call_insert();
                call.call_id = await _dp.ExecuteAndGetId(query, call, Ecom_db);
                if (call.call_id != null && call.call_id != 0)
                {
                    //Get Token List
                    var datas = await _deviceTokenService.GetTokensForUser(request.ReceiverId, request.appName);
                    foreach (var device_token in datas)
                    {

                        var message = new Message
                        {
                            Token = device_token,
                            Notification = new Notification
                            {
                                Title = $"Incoming {request.CallerType} call",
                                Body = $"{request.caller_Name} is calling you"
                            },
                            Data = new Dictionary<string, string>
                            {
                                { "type", "incoming_call" },
                                { "channelName", request.ChannelName },
                                { "token", request.token },
                                {"consultation_bookings_id", request.consultation_bookings_id.ToString()},
                                { "callerId", request.CallerId },
                                { "callerType", request.CallerType },
                                { "callerName", request.caller_Name },
                                { "callId", call.call_id.ToString() }
                            },
                            Apns = new ApnsConfig
                            {
                                Aps = new Aps
                                {
                                    Sound = "ringtone.caf",
                                    Category = "INCOMING_CALL",
                                    Alert = new ApsAlert
                                    {
                                        Title = $"Incoming {request.CallerType} call",
                                        Body = $"{request.caller_Name} is calling you"
                                    }
                                },
                                // For VoIP notifications (if needed)
                                Headers = new Dictionary<string, string>
                        {
                            { "apns-push-type", "voip" },
                            { "apns-topic", "YOUR_BUNDLE_ID.voip" } // Your VoIP bundle ID
                        }
                            },

                            Android = new AndroidConfig
                            {
                                Priority = Priority.High,
                                Notification = new AndroidNotification
                                {
                                    Title = $"Incoming {request.CallerType} call",
                                    Body = $"{request.caller_Name} is calling you",
                                    ChannelId = "incoming_calls", // Must match your Android app's channel
                                    Sound = "ringtone", // Must match sound resource in your Android app
                                    Priority = NotificationPriority.HIGH, // For heads-up notification
                                    DefaultVibrateTimings = true,
                                    DefaultSound = true,
                                    Visibility = NotificationVisibility.PUBLIC,
                                    Icon = "ic_call_notification", // Your notification icon
                                    Color = "#FF4081", // Your accent color
                                    Ticker = "Incoming call", // Text that shows in status bar
                                    Sticky = true, // Notification stays until dismissed
                                    EventTimestamp = DateTime.UtcNow, // When the event occurred
                                    ClickAction = "INCOMING_CALL_ACTION" // Intent filter in your Android app
                                }
                            }
                        };
                        await _firebaseNotificationService.SendMessageAsync(request.appName, message);
                    }
                }

                return new ResponseDTO(true, call.call_id.ToString());

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }



    }
}
