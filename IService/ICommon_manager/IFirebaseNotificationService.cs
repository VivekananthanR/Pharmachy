using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IFirebaseNotificationService
    {
        Task<bool> SendToDevice(DeviceNotificationRequest request);
        Task<bool> SendToDevices(MultiDeviceNotificationRequest request);
        Task<ResponseDTO> GetDeliveryBoyNotificationList(GetDeliveryBoyNotificationListReqDTO obj);
    }
}
