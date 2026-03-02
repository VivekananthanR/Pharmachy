using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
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
                (extension != ".pdf" && extension != ".png" && extension != ".jpg" && extension != ".jpeg" && extension != ".svg" && extension != ".webp"))
                return "Invalid file type";

            return null;
        }
        //internal static string FileValidation(IFormFile file)
        //{
        //    if (file == null || file.Length == 0)
        //        return "No file selected";

        //    var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();

        //    // என்ன வருதுன்னு பாக்க
        //    return $"DEBUG - FileName: {file.FileName}, Extension: '{extension}', Length: {file.Length}";
        //}
        #endregion


        public static string ExcelFileValidation(IFormFile obj)
        {
            // Valid Excel extensions
            var allowedExtensions = new[] { ".xls", ".xlsx" };

            // Get file extension
            var extension = Path.GetExtension(obj.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                return "Only Excel files (.xls, .xlsx) are allowed.";

            // Check MIME types for Excel
            var allowedMimeTypes = new[]
                                            {
                                        "application/vnd.ms-excel",                     // .xls
                                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" // .xlsx
                                    };

            if (!allowedMimeTypes.Contains(obj.ContentType))
                return "Invalid Excel file format.";

            return null;
        }

        #region Token Claim Validation
        public static TokenClaim ClaimValues(string authorization)
        {
            if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer "))
            {
                throw new ArgumentException("Invalid Authorization Header");
            }

            try
            {
                // Remove "Bearer " prefix and decode the JWT token
                string token = authorization.Replace("Bearer ", "");
                var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
                var claims = jwtToken.Claims.ToDictionary(c => c.Type, c => c.Value);

                // Check if required claims exist and parse them
                if (!claims.ContainsKey("id") || !long.TryParse(claims["id"], out long id) || id <= 0)
                {
                    throw new ArgumentException("Invalid or missing Patient ID");
                }

                if (!claims.ContainsKey("gu_id") || !Guid.TryParse(claims["gu_id"], out Guid guId))
                {
                    throw new ArgumentException("Invalid or missing GUID");
                }

                if (!claims.ContainsKey("phone_no") || string.IsNullOrEmpty(claims["phone_no"]))
                {
                    throw new ArgumentException("Missing Phone Number");
                }

                if (!claims.ContainsKey("token_type") || string.IsNullOrEmpty(claims["token_type"]))
                {
                    throw new ArgumentException("Missing Token Type");
                }

                // Map the extracted claims to the TokenClaim object
                return new TokenClaim
                {
                    id = id,
                    gu_id = guId,
                    phone_no = claims["phone_no"],
                    token_type = claims["token_type"]
                };
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error processing token: {ex.Message}");
            }
        }
        #endregion
    }
}
