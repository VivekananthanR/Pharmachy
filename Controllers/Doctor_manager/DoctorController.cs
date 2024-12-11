using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IDoctor_manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Doctor_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
    
        }

        #region HttpPost=api/Doctor/AddSpecialityType
        [HttpPost("AddSpecialityType")]
        public async Task<ActionResult<ResponseDTO>> AddSpecialityType(AddSpecialityTypeReqDTO obj)
        {
            return await _doctorService.AddSpecialityType(obj);
        }
        #endregion

        #region HttpPost=api/Doctor/UploadImgSpecialityType
        [HttpPost("UploadImgSpecialityType")]
        public async Task<ActionResult<ResponseDTO>> UploadImgSpecialityType(UploadImgReqDTO obj)
        {
            return await _doctorService.UploadImgSpecialityType(obj);
        }
        #endregion

        #region HttpGet=api/Doctor/GetSpecialityType?speciality_type=
        [HttpGet("GetSpecialityType")]
        public async Task<ActionResult<ResponseDTO>> GetSpecialityType(string speciality_type)
        {
            return await _doctorService.GetSpecialityType(speciality_type);
        }
        #endregion

        #region HttpGet=api/Doctor/RemoveSpecialityType?speciality_type_id=
        [HttpGet("RemoveSpecialityType")]
        public async Task<ActionResult<ResponseDTO>> RemoveSpecialityType(long speciality_type_id)
        {
            return await _doctorService.RemoveSpecialityType(speciality_type_id);
        }
        #endregion



    }
}
