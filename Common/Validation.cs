using System.Text.RegularExpressions;

namespace chc_pharma_API.Common
{
    public class Validation
    {

        #region check is valid Email 
        public static bool IsEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region check is valid Phone No
        public static bool IsPhone(string number)
        {

            string MatchPhoneNumberPattern = @"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$";
            if (number != null) return Regex.IsMatch(number, MatchPhoneNumberPattern);
            else return false;
        }
        #endregion


        #region File Validation Function
        internal static string FileValidation(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return "No file selected";

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) ||
                (extension != ".pdf" && extension != ".png" && extension != ".jpg" && extension != ".jpeg"))
                return "Invalid file type";

            return null;
        }
        #endregion


    }
}
