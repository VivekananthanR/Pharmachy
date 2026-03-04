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
    }
}
