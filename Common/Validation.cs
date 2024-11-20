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
    }
}
