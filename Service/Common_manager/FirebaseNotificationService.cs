using FirebaseAdmin.Messaging;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

namespace chc_pharma_API.Service.Common_manager
{
    public class FirebaseNotificationService
    {
        private readonly FirebaseMessaging _messaging;

        public FirebaseNotificationService()
        {
            // Initialize FirebaseApp only once
            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile("firebase-adminsdk.json")
                });
            }

            _messaging = FirebaseMessaging.DefaultInstance;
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
    }

}
