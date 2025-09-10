using chc_pharma_API.DTO.ResDTO;
using Microsoft.AspNetCore.Mvc;
using Nancy;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IDeviceTokenService
    {
        Task AddToken(string userId, string token, string appName);
        Task RemoveToken(string token, string appName);
        Task<List<string>> GetTokensForUser(string userId, string appName);
        Task<ResponseDTO> SendEmailMessage();
        Task<bool> SendEmail(string to, string subject, string body, bool? isBodyHtml= true);
    }
}
