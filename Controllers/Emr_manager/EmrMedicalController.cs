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

        #region HttpPost=api/EmrMedical/EMRBillDetails_SP
        [HttpPost("EMRBillDetails_SP")]
        public async Task<ActionResult<ResponseDTO>> EMRBillDetails_SP(MedicalBillListReqDTO obj)
        {
            return await _emrMedicalService.EMRBillDetails_SP(obj);
        }
        #endregion

        #region HttpPost=api/EmrMedical/EMRBillDelete
        [HttpPost("EMRBillDelete")]
        public async Task<ActionResult<ResponseDTO>> EMRBillDelete(EMRBillDeleteReqDTO obj)
        {
            return await _emrMedicalService.EMRBillDelete(obj);
        }
        #endregion

        #region HttpPost=api/EmrMedical/EMRDownLoadExcelAppointment
        [HttpPost("EMRDownLoadExcelAppointment")]
        public async Task<ActionResult<ResponseDTO>> EMRDownLoadExcelAppointment(EMRDownLoadExcelAppointmentReqDTO obj)
        {
            return await _emrMedicalService.EMRDownLoadExcelAppointment(obj);
        }
        #endregion


        #region HttpPost=api/EmrMedical/EMRDeleteAppointment
        [HttpPost("EMRDeleteAppointment")]
        public async Task<ActionResult<ResponseDTO>> EMRDeleteAppointment(DeleteAppointment obj)
        {
            return await _emrMedicalService.EMRDeleteAppointment(obj);
        }
        #endregion





    }
}
