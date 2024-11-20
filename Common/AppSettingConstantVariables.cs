using Microsoft.AspNetCore.Http;
namespace chc_pharma_API.Common
{
    public class AppSettingConstantVariables
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public static readonly string Conn = "ConnectionStrings:Default";

        public AppSettingConstantVariables(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
              
        // Make the method static
        public string GetConnectionString()
        {
            var host = _httpContextAccessor.HttpContext?.Request.Host.Host ?? "";

            if (host.IndexOf("greyoffice", StringComparison.CurrentCultureIgnoreCase) > -1)
            {
                return "Data Source=localhost; User Id=Root; Password=MyGreyoffice; Database=mysql;SslMode=none";
            }
            else if (host.IndexOf("chchealthcare", StringComparison.CurrentCultureIgnoreCase) > -1)
            {
                return "Data Source=localhost; User Id=Root; Password=C8Gdgq_9rXW5E4c$; Database=mysql;SslMode=none;Convert Zero Datetime=True";
            }
            else if (host.IndexOf("chchealthcare", StringComparison.CurrentCultureIgnoreCase) > -1)
            {
                return "Data Source=localhost; User Id=Root; Password=xyz; Database=mysql;SslMode=none;Convert Zero Datetime=True";
            }
            else
            {
                return "Server=localhost; User=root; Password=Root;SslMode=none;Convert Zero Datetime=True;allowPublicKeyRetrieval=true";
            }
        }

    }
}
