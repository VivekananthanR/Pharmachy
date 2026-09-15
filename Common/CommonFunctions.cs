using Serilog;
using System.Collections.Specialized;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;


namespace chc_pharma_API.Common
{
    public class CommonFunctions
    {
        public static string EMR = "emr";
        public static string ECOM = "ecommerce";

        public static string razorpayKey = DataOnLive() ? "rzp_live_sYeigm4ukYyKxH" : "rzp_test_h2z4HOppJ7PKwQ";
        public static string razorpaySecret = DataOnLive() ? "BgjB1C1hAHHJqOxU1QdxL8VB" : "AD4CztNyEwNGsPbILbNXrYMH";

        public static string app_link_android = "https://play.google.com/store/apps/details?id=com.openai.chatgpt";

        #region Live or local
        public static bool DataOnLive()
        {
            //return false; // If its Local
            return true; // If its Live
        }
        #endregion


        #region Connectionstring for commonfunction
        public static string GetConnectionString(string db)
        {
            if (DataOnLive())
            {
                //Live
                if (db == "ecom")
                {
                    return "Data Source=EC2AMAZ-LEO11MO\\SQLEXPRESS;Initial Catalog=chc_pharma_DB;User ID=sa;Password=test@1234;Encrypt=False;";

                }
                if (db == "emr")
                {
                    return "Data Source=EC2AMAZ-LEO11MO\\SQLEXPRESS;Initial Catalog=chc_pharma_emr;User ID=sa;Password=test@1234;Encrypt=False;";
                }
                else return "";
            }
            else
            {
                // Local
                if (db == "ecom")
                {
                    return "Server=192.168.97.53,1433; Initial Catalog = chc_pharma_DB_backup_08July; Persist Security Info = True; User ID = testing_dev; Password = Healthwatch@123;Encrypt=False";
                 //   return "Server=192.168.97.53,1433; Initial Catalog = chc_pharma_DB_backup_08July; Persist Security Info = True; User ID = testing_dev; Password = Healthwatch@123;Encrypt=False";

                }
                if (db == "emr")
                {
                    return "Server=192.168.97.53,1433; Initial Catalog = chc_pharma_DB_backup_08July; Persist Security Info = True; User ID = testing_dev; Password = Healthwatch@123;Encrypt=False";
                }
                else return "";
            }
        }
        #endregion

        #region Save Error Log
        public static void ILoging(object? obj, string Message)
        {
            Log.Error("(New Error) => Object = {@obj} and Error = {@Message}", obj, Message);
        }
        #endregion

        #region Generate Otp
        public static int GenerateOtp(int totalDigits)
        {
            if (totalDigits < 1)
                return 0;

            int minValue = (int)Math.Pow(10, totalDigits - 1); // Minimum value with the specified digits
            int maxValue = (int)Math.Pow(10, totalDigits) - 1; // Maximum value with the specified digits

            Random generator = new Random();
            return generator.Next(minValue, maxValue + 1);
        }

        #endregion

        #region Send Sms
        public static async Task<string> SendSMS(string code, string mobile, string message, string tid)
        {

            string sStatus = "", sMobileForSendingSMS = "";
            await Task.Run(async () =>
            {
                WebClient wc = null;
                try
                {
                    var responseString = "";
                    using (var client = new WebClient())
                    {
                        sMobileForSendingSMS = code + mobile;
                        //if (mobile.Length == 10) sMobileForSendingSMS = "+91" + mobile;
                        var values = new NameValueCollection();
                        values["user"] = "meterbox";
                        values["apikey"] = "KmausZq4eMvmu6bJRzpX";
                        values["mobile"] = sMobileForSendingSMS;    // "+918122004444";
                        values["message"] = message;
                        values["senderid"] = "HWATCH";
                        values["type"] = "txt";
                        values["tid"] = tid;// "1207162347812252076";// OTP
                        var response = client.UploadValues("http://smshorizon.co.in/api/sendsms.php", values);

                        responseString = Encoding.Default.GetString(response);
                        //AddToMessageLog("sms", sMobileForSendingSMS, "", message, BitConverter.ToString(response), "");
                    }
                    //sStatus = "SMS Generated. Mode=" + signupMode + "[" + responseString + "]";
                    sStatus = "OTP sent by SMS.";
                }
                //catch (ArgumentNullException)
                //{
                //    //code specifically for a ArgumentNullException
                //    sStatus = "Unable to send SMS1.";
                //    AddToMessageLog("sms", sMobileForSendingSMS, "", message, sStatus, "");
                //}
                //catch (WebException)
                //{
                //    //code specifically for a WebException
                //    sStatus = "Unable to send SMS2.";
                //    AddToMessageLog("sms", sMobileForSendingSMS, "", message, sStatus, "");
                //}
                catch (Exception ex)
                {
                    //code for any other type of exception
                    sStatus = "Unable to send SMS3.";
                    //AddToMessageLog("sms", sMobileForSendingSMS, "", message, sStatus, "");
                    ILoging(new { code, mobile, message, tid }, ex.ToString());
                }
                finally
                {
                    //call this if exception occurs or not
                    //in this example, dispose the WebClient
                    wc?.Dispose();
                }
            });
            return sStatus;
        }
        #endregion

        #region Send Email
        public static void SendEmail(string to, string subject, string body, string CC, string Bcc)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.To.Add(to);
                if (CC != null && CC.Length > 0) mail.CC.Add(CC);
                if (Bcc != null && Bcc.Length > 0) mail.Bcc.Add(Bcc);
                mail.Subject = subject;
                mail.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587;
                smtp.UseDefaultCredentials = false;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.EnableSsl = false;
                mail.From = new MailAddress("Healthwatch Tele Diagnostics <meterbox@chcgroup.in>");
                smtp.Host = "smtp.rediffmailpro.com";
                smtp.Credentials = new System.Net.NetworkCredential("meterbox@chcgroup.in", "meterbox2024$");

                mail.Body = body;

                smtp.Send(mail);


            }
            catch (Exception ex)
            {
                ILoging(new
                {
                    to,
                    subject,
                    body,
                    CC,
                    Bcc
                }, ex.ToString());

            }
        }
        #endregion

        #region Get Folderpath
        public static string FolderPath(string filePath)
        {
            if (DataOnLive())
            {
                //Live
                return Path.Combine(Directory.GetCurrentDirectory(), "Resources", filePath);
            }
            else
            {
                // Local
                return Path.Combine(Directory.GetCurrentDirectory(), "Resources", filePath);
            }
        }
        #endregion



        public static async Task<string> InsertImage(IFormFile File, string folderPath, string fileName)
        {

            if (File != null)
            {
                await checkDirectory(folderPath);

                // Construct the file path
                string filePath = Path.Combine(folderPath, fileName);

                // Check if the file already exists, and delete it if it does
                DeleteImage(filePath);

                // Create and save the new file
                using FileStream stream = new FileStream(filePath, FileMode.Create);
                await File.CopyToAsync(stream);
                return filePath;
            }

            return "Image not Uploaded";
        }


        public static bool DeleteImage(string filePath)
        {
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
                return true;
            }

            return false;
        }


        public static async Task<int> checkDirectory(string Path)
        {
            if (!Directory.Exists(Path))
            {
                Directory.CreateDirectory(Path);
            }
            return 1;
        }

        public static async Task<string> SaveBase64Image(string base64String, string folderName, Guid? guid = null)
        {
            if (string.IsNullOrWhiteSpace(base64String))
                return string.Empty;

            string extension = ".jpg";

            var mimeToExtensionMap = new Dictionary<string, string>
                {
                    { "image/jpeg", ".jpg" },
                    { "image/jpg",  ".jpg" },
                    { "image/png",  ".png" },
                    { "image/gif",  ".gif" },
                    { "image/webp", ".webp" }
                };

            var match = Regex.Match(base64String, @"^data:(image\/[a-zA-Z0-9.+-]+);base64,");

            if (match.Success)
            {
                string mimeType = match.Groups[1].Value;

                if (mimeToExtensionMap.TryGetValue(mimeType, out string ext))
                {
                    extension = ext;
                }

                base64String = base64String.Substring(match.Value.Length);
            }

            byte[] imageBytes;

            try
            {
                imageBytes = Convert.FromBase64String(base64String);
            }
            catch
            {
                throw new Exception("Invalid Base64 Image Format");
            }
            string fileName = $"{guid}{extension}";

            string folderPath = FolderPath(folderName);

            await checkDirectory(folderPath);

            string filePath = Path.Combine(folderPath, fileName);

            await File.WriteAllBytesAsync(filePath, imageBytes);


            return Path.Combine("Resources", folderName, fileName);
        }

        public static string DictionaryToString(Dictionary<string, string> dictionary)
        {
            string dictionaryString = "{";
            foreach (KeyValuePair<string, string> keyValues in dictionary)
            {
                dictionaryString += keyValues.Key + " : " + keyValues.Value + ", ";
            }
            return dictionaryString.TrimEnd(',', ' ') + "}";
        }

        public static string deviceToken_GetFilePath(string appName)
        {
            if (appName == AppName.pharmacyApp)
            {
                return "Firebase/chc-pharmacy-deviceTokens.json";
            }
            else if (appName == AppName.doctorApp)
            {
                return "Firebase/chc-doctor-deviceTokens.json";
            }
            else if (appName == AppName.deliveryApp)
            {
                return "Firebase/chc-delivery-deviceTokens.json";
            }
            else if (appName == AppName.dashboardWeb)
            {
                return "Firebase/chc-pharmacy-dashboard-deviceTokens.json";
            }

            return "Firebase/chc-pharmacy-deviceTokens.json";
        }

    }
}
