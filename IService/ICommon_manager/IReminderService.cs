using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IReminderService
    {
        Task<ResponseDTO> ProcessReminder(List<ReminderSchedulerResDTO> data);
    }
}
