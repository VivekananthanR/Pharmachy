using chc_pharma_API.Common;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using System.Net.Mail;
using System.Text.Json;

namespace chc_pharma_API.Service.Common_manager
{
    public class DeviceTokenService : IDeviceTokenService
    {
        public async Task AddToken(string userId, string token, string appName, string? type = null)
        {
            try
            {
                //var data = await ReadData(appName);
                var data = await ReadDataNew(appName);

                if (!data.ContainsKey(userId))
                    //data[userId] = new List<string>();
                    data[userId] = new DeviceInfo();
                type = (type == null ? "android" : type);
                //if (!data[userId].Contains(token))
                if (data[userId].token != token || data[userId].type != type)
                {
                    //data[userId].Clear();                    
                    //data[userId].Add(token);
                    data[userId].token = token;
                    data[userId].type = type;
                }

                await WriteDataNew(data, appName);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(new { userId, token }, ex.ToString());
            }
        }

        public async Task RemoveToken(string token, string appName)
        {
            var data = await ReadDataNew(appName);

            foreach (var userId in data.Keys.ToList())
            {
                if (data[userId].token == token)
                {
                    data.Remove(userId);  // remove whole user entry
                }
            }

            await WriteData(data, appName);
        }


        public async Task<ResponseDTO> SendEmailMessage()
        {
            string ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                string subject = $"Confirmation: Your Commitment Request #123 Has Been Submitted";

                string body = $@"<!DOCTYPE html>
<html lang=""en"">
<head>
  
</head>
<body style = ""background-color: #f5f7f9;
            color: #333333;
            line-height: 1.6;
            padding: 20px;"">
    <div class=""email-container"" style = ""max-width: 650px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.1);"">
        <div class=""email-header"" style = "" background: linear-gradient(180deg, #fff 30%, #fffaf0 80%, #efd1d1);
            color: white;
            padding: 25px 30px;
            text-align: center;"">
             <div class=""logo""><img src=""https://www.chcpharmacy.com/assets/images/icons/Order_rating_icon.png"" alt=""Trulli""></div>
            
            <h1 style=""font-size: 24px;
            color: #D33339;
            margin-bottom: 10px;"">Commitment Request #82</h1>
            <p style="" margin-bottom: 15px;
            font-size: 16px;
            color: #475569;"">Status: <span class=""status-requested"" style=""color: #f59e0b;
            font-weight: 600;"">Requested</span></p>
        </div>
        
        <div class=""email-body"" style = ""padding:15px 30px 0 30px;"">
            <p style="" margin-bottom: 15px;
            font-size: 14px;
            color: #475569;"">Dear <b>Sakthi Prakash E</b>,</p>
            <p style="" margin-bottom: 15px;
            font-size: 14px;
            color: #475569;"">This email confirms that your commitment request has been successfully submitted and is awaiting approval.</p>
            
            <table class=""details-table"" style=""width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
            border-radius: 8px;
             font-size: 14px;
            overflow: hidden;
            box-shadow: 0 1px 5px rgba(0, 0, 0, 0.05);"">
                <tr>
                    <th style=""background-color: #f1f5f9;
            text-align: center;
            padding: 15px;
            font-weight: 600;
            color: #334155;
            border-bottom: 2px solid #e2e8f0;""  colspan=""2"">Request Details</th>
                   
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">Commitment ID</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">82</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">Requested By</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">Sakthi Prakash E</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">Requested Pharmacy</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">West Mambalam</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">Commitment Status</td>
                    <td class=""status-requested"" style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #f59e0b;
            font-weight: 600;"">Requested</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              "">Requested On</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              "">11-09-2025 14:31</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              "">Approved On</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              "">11-09-2025 14:31</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              "">Ordered On</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              "">11-09-2025 14:31</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              "">CRM On</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              "">11-09-2025 14:31</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              border-bottom: none;"">Received On</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;
              border-bottom: none;"">11-09-2025 14:31</td>
                </tr>
            </table>            
            
            
            <p style="" margin-bottom: 15px;
            font-size: 14px;
            color: #475569;"">You will be notified once an update is available. You can also check the status of your request at any time by logging into the dashboard.</p>
            
            <div style=""font-size: 14px; 
            color: #475569;"">Best regards,<br><b>CHC Pharmacy System</b></div>
            
            <a href=""https://dashboard.chcpharmacy.com/"" class=""button"" style=""display: inline-block;
            background: #D33339;
            color: white;
            text-decoration: none;
            padding: 12px 25px;
            border-radius: 5px;
            font-weight: 600;
            margin: 20px 0;
            transition: background 0.3s;"">Login to Dashboard</a>
        </div>
        
        <div class=""email-footer"" style=""  background: #f1f5f9;
            padding: 20px 30px;
            text-align: center;
            font-size: 14px;
            color: #64748b;"">
            <p>© 2025 CHC Pharmacy System. All rights reserved.</p>
            <p>This is an automated notification. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
                await SendEmail("periyasamyhwchc@gmail.com", subject, body, true);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<bool> SendEmail(string to, string subject, string body, bool? isBodyHtml = true, string? cc = null)
        {
            try
            {
                if (to == null || to == "") return false;

                MailMessage mail = new MailMessage();

                mail.To.Add(to);

                if (!string.IsNullOrWhiteSpace(cc))
                {
                    mail.CC.Add(cc);
                }

                //mail.To.Add("prabakaran@chcgroup.in");
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = isBodyHtml ?? false;
                mail.From = new MailAddress("chcsupport@chcpharmacy.com", "Chc Pharmacy");

                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587;
                smtp.UseDefaultCredentials = false;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.EnableSsl = true;
                smtp.Host = "smtp.rediffmailpro.com";

                smtp.Credentials = new System.Net.NetworkCredential("chcsupport@chcpharmacy.com", "Healthwatch@123");
                await smtp.SendMailAsync(mail);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        //public async Task<List<string>> GetTokensForUserOld(string userId, string appName)
        //{
        //    var data = await ReadData(appName);
        //    //return data.ContainsKey(userId) ? new List<string>(data[userId]) : new List<string>();
        //}

        public async Task<DeviceInfo> GetTokensForUser(string userId, string appName)
        {
            var data = await ReadDataNew(appName);

            if (data.ContainsKey(userId) && !string.IsNullOrWhiteSpace(data[userId].token))
            {
                return data[userId];
            }

            return new DeviceInfo(); // empty list
        }


        public async Task<Dictionary<string, DeviceInfo>> ReadData(string appName)
        {
            string filePath = CommonFunctions.deviceToken_GetFilePath(appName);

            if (!File.Exists(filePath))
            {
                // Return a new dictionary if file doesn't exist
                return new Dictionary<string, DeviceInfo>();
            }

            var jsonString = await File.ReadAllTextAsync(filePath);

            if (string.IsNullOrWhiteSpace(jsonString))
            {
                // Return an empty dictionary if file is empty
                return new Dictionary<string, DeviceInfo>();
            }

            try
            {
                var data = JsonSerializer.Deserialize<Dictionary<string, DeviceInfo>>(jsonString);
                return data ?? new Dictionary<string, DeviceInfo>();
            }
            catch (JsonException ex)
            {
                // Optionally log the issue
                Console.WriteLine("Failed to parse device tokens JSON: " + ex.Message);
                return new Dictionary<string, DeviceInfo>();
            }
        }

        public async Task<Dictionary<string, DeviceInfo>> ReadDataNew(string appName)
        {
            string filePath = CommonFunctions.deviceToken_GetFilePath(appName);

            if (!File.Exists(filePath))
            {
                return new Dictionary<string, DeviceInfo>();
            }

            var jsonString = await File.ReadAllTextAsync(filePath);

            if (string.IsNullOrWhiteSpace(jsonString))
            {
                return new Dictionary<string, DeviceInfo>();
            }

            try
            {
                var data = JsonSerializer.Deserialize<Dictionary<string, DeviceInfo>>(jsonString);
                return data ?? new Dictionary<string, DeviceInfo>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine("Failed to parse device tokens JSON: " + ex.Message);
                return new Dictionary<string, DeviceInfo>();
            }
        }





        public async Task WriteData(Dictionary<string, DeviceInfo> data, string appName)
        {
            string filePath = CommonFunctions.deviceToken_GetFilePath(appName); ;

            var jsonString = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(filePath, jsonString);
        }
        public async Task WriteDataNew(Dictionary<string, DeviceInfo> data, string appName)
        {
            string filePath = CommonFunctions.deviceToken_GetFilePath(appName);

            var jsonString = JsonSerializer.Serialize(
                data,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            await File.WriteAllTextAsync(filePath, jsonString);
        }


    }
    public class DeviceInfo
    {
        public string userId { get; set; }
        public string token { get; set; }
        public string type { get; set; }
    }

}
