using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IFirebaseNotificationService
    {
        Task<string> SendMessageAsync(string appType, Message message);
        Task<bool> SendToDevice(DeviceNotificationRequest request);
        Task<ResponseDTO> GetDeliveryBoyNotificationList(GetDeliveryBoyNotificationListReqDTO obj);
    }
}
