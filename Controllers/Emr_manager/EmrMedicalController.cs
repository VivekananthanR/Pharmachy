using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.Emr_manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Emr_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmrMedicalController : ControllerBase
    {
        private readonly IEmrMedicalService _emrMedicalService;

        public EmrMedicalController(IEmrMedicalService emrMedicalService)
        {
            _emrMedicalService = emrMedicalService;
        }


        #region HttpPost=api/EmrMedical/EMRAddAndUpdateBill
        [HttpPost("EMRAddAndUpdateBill")]
        public async Task<ActionResult<ResponseDTO>> EMRAddAndUpdateBill(CreateBillReqDTO obj)
        {
            return await _emrMedicalService.EMRAddAndUpdateBill(obj);
        }
        #endregion
    }
}
