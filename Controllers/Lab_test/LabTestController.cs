using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.ILab_test;
using chc_pharma_API.Service.LabTest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Lab_test
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabTestController : ControllerBase
    {
        private readonly ILabTestService _labTest;
        public LabTestController(ILabTestService labTest)
        {
            _labTest = labTest;
        }

        #region HttpPost = api/LabTest/AddandUpdateLabTestMast

        [HttpPost("AddandUpdateLabTestMast"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateLabTestMast([FromHeader] string authorization, [FromForm] Lab_Test_Mast_ReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(authorization);
            obj.created_by = claimResult.id;

            return await _labTest.AddandUpdateLabTestMast(obj);
        }
        #endregion

        #region HttpPost = api/LabTest/GetLabTestMastList
        [HttpPost("GetLabTestMastList")]
        public async Task<ActionResult<ResponseDTO>> GetLabTestMastList([FromBody] Lab_Test_Mast_ReqDTO obj)
        {
            return await _labTest.GetLabTestMastList(obj);
        }

        #endregion

        #region HttpGet = api/LabTest/EditGetLabTestDetails
        [HttpGet("EditGetLabTestDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> EditGetLabTestDetails(long lab_test_mast_id)
        {
            return await _labTest.EditGetLabTestDetails(lab_test_mast_id);

        }

        #endregion


        #region HttpPost = api/LabTest/AddUpdateLabPackage
        [HttpPost("AddUpdateLabPackage"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateLabPackage([FromHeader] string authorization, [FromForm] Lab_Package_Mast_ReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(authorization);
            obj.created_by = claimResult.id;
            return await _labTest.AddUpdateLabPackage(obj);
        }
        #endregion

        #region HttpPost = api/LabTest/GetLabPackageList

        [HttpPost("GetLabPackageList")]
        public async Task<ActionResult<ResponseDTO>> GetLabPackageList([FromBody] Lab_Package_Mast_ReqDTO obj)
        {
            return await _labTest.GetLabPackageList(obj);
        }
        #endregion

        #region HttpGet = api/LabTest/EditGetLabPackageDetails
        [HttpGet("EditGetLabPackageDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> EditGetLabPackageDetails(long lab_package_mast_id)
        {
            return await _labTest.EditGetLabPackageDetails(lab_package_mast_id);
        }
        #endregion
    }

}
