using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.ILab_test;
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

        #region HttpPost = api/LabTest/GetLabTestList
        [HttpPost("GetLabTestList")]
        public async Task<ActionResult<ResponseDTO>> GetLabTestList([FromBody] Lab_Test_Mast_ReqDTO obj)
        {
            return await _labTest.GetLabTestList(obj);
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

        #region HttpPost = api/LabTest/Update_Priority_LabPackage_Mast
        [HttpPost("Update_Priority_LabPackage_Mast"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Update_Priority_LabPackage_Mast([FromHeader] string authorization, [FromBody] Update_Priority_LabPackage_Mast_ReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(authorization);
            obj.created_by = claimResult.id;
            return await _labTest.Update_Priority_LabPackage_Mast(obj);
        }

        #endregion
        #region HttpGet = api/LabTest/EditGetLabPackageDetails
        [HttpGet("EditGetLabPackageDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> EditGetLabPackageDetails(long lab_package_mast_id)
        {
            return await _labTest.EditGetLabPackageDetails(lab_package_mast_id);
        }
        #endregion

        #region HttpGet = api/LabTest/GetLabPackageSelectList?lab_package_name
        [HttpGet("GetLabPackageSelectList")]
        public async Task<ActionResult<ResponseDTO>> GetLabPackageSelectList(string lab_package_name)
        {
            return await _labTest.GetLabPackageSelectList(lab_package_name);
        }
        #endregion

        #region HttpPost = api/LabTest/BookingLabTest
        [HttpPost("BookingLabTest"), Authorize]
        public async Task<ActionResult<ResponseDTO>> BookingLabTest([FromHeader] string authorization, [FromBody] Lab_Test_Booking_ReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(authorization);
            obj.patient_id = claimResult.id;
            return await _labTest.BookingLabTest(obj);
        }
        #endregion

        #region HttpPost = api/LabTest/GetLabTestBookingList
        [HttpPost("GetLabTestBookingList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetLabTestBookingList([FromHeader] string authorization, [FromBody] Lab_Test_Booking_ReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(authorization);
            obj.patient_id = claimResult.id;
            return await _labTest.GetLabTestBookingList(obj);
        }
        #endregion

        #region HttpPost=api/LabTestBooking/CancelLabTest
        [HttpPost("CancelLabTest")]
        public async Task<ActionResult<ResponseDTO>> CancelLabTest(CancelLabTestReqDTO obj)
        {
            return await _labTest.CancelLabTest(obj);
        }
        #endregion

        #region HttpPost=api/LabTestBooking/RescheduleLabTestByPatient
        [HttpPost("RescheduleLabTestByPatient"), Authorize]
        public async Task<ActionResult<ResponseDTO>> RescheduleLabTestByPatient(RescheduleLabTestReqDTO obj)
        {
            return await _labTest.RescheduleLabTestByPatient(obj);
        }
        #endregion


        #region HttpPost = api/LabTest/GetLabTestAvailableTimingList

        [HttpPost("GetLabTestAvailableTimingList")]
        public async Task<ActionResult<ResponseDTO>> GetLabTestAvailableTimingList([FromBody] GetLabTestAvailableTimingListReqDTO obj)
        {
            return await _labTest.GetLabTestAvailableTimingList(obj);
        }

        #endregion

        #region HttpPost = api/LabTest/LabBookingDetails
        [HttpPost("LabBookingDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> LabBookingDetails([FromBody] LabBookingDetailsReqDTO obj)
        {
            return await _labTest.LabBookingDetails(obj);
        }
        #endregion


        #region HttpGet=api/LabTest/GetLabBookingDetails?lab_test_booking_id=
        [HttpGet("GetLabBookingDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetLabBookingDetails(long lab_test_booking_id)
        {
            return await _labTest.GetLabBookingDetails(lab_test_booking_id);
        }
        #endregion

        #region HttpPost = api/LabTest/UpdateLabBookingDetails
        [HttpPost("UpdateLabBookingDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> UpdateLabBookingDetails([FromHeader] string authorization, [FromBody] UpdateLabBookingDetailsReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(authorization);
            obj.emp_id = claimResult.id;
            return await _labTest.UpdateLabBookingDetails(obj);
        }
        #endregion
    }

}
