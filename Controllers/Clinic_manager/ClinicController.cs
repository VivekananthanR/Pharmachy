using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IClinic_manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Clinic_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        #region HttpPost=api/Order/AddUpdateClinic
        [HttpPost("AddUpdateClinic")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateClinic(ClinicReqDTO obj)
        {
            return await _clinicService.AddUpdateClinic(obj);
        }
        #endregion

    }
}
