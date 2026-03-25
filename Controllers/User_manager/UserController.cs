using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IUser_manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace chc_pharma_API.Controllers.User_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        #region HttpPost=api/User/SignUp
        [HttpPost("SignUp")]
        public async Task<ActionResult<ResponseDTO>> SignUp(SignUpReqDTO obj)
        {
            return await _userService.SignUp(obj);
        }
        #endregion


        //#region HttpPost=api/User/VerifyOtp
        //[HttpPost("VerifyOtp")]
        //public async Task<ActionResult<ResponseDTO>> VerifyOtp(VerifyOtpReqDTO obj)
        //{
        //    return await _userService.VerifyOtp(obj);
        //}
        //#endregion

        #region HttpPost=api/User/PatientLogin
        [HttpPost("PatientLogin")]
        public async Task<ActionResult<ResponseDTO>> PatientLogin(PatientLoginReqDTO obj)
        {
            return await _userService.PatientLogin(obj);
        }
        #endregion

        #region HttpPost=api/User/MasterEmployeeLogin
        [HttpPost("MasterEmployeeLogin")]
        public async Task<ActionResult<ResponseDTO>> MasterEmployeeLogin(MasterEmployeeLoginReqDTO obj)
        {
            return await _userService.MasterEmployeeLogin(obj);
        }
        #endregion


        #region HttpGet=api/User/GetPatientDetails
        [HttpGet("GetPatientDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetPatientDetails([FromHeader] string Authorization, string phone_no)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            if (phone_no != null && phone_no != "")
            {
                claimResult.phone_no = phone_no;
            }
            return await _userService.GetPatientDetails(claimResult);
        }
        #endregion

        #region HttpPost=api/User/EditPatientName
        [HttpPost("EditPatientName"), Authorize]
        public async Task<ActionResult<ResponseDTO>> EditPatientName([FromHeader] string Authorization, EditPatientReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _userService.EditPatientName(obj);
        }
        #endregion

        #region HttpPost=api/User/EditPatientEmail
        [HttpPost("EditPatientEmail"), Authorize]
        public async Task<ActionResult<ResponseDTO>> EditPatientEmail([FromHeader] string Authorization, EditPatientReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _userService.EditPatientEmail(obj);
        }
        #endregion

        #region HttpPost=api/User/ChangePatientPhoneNo
        [HttpPost("ChangePatientPhoneNo"), Authorize]
        public async Task<ActionResult<ResponseDTO>> ChangePatientPhoneNo([FromHeader] string Authorization, PatientLoginReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _userService.ChangePatientPhoneNo(obj, claimResult);
        }
        #endregion

        #region HttpPost=api/User/DeleteAccount
        [HttpPost("DeleteAccount"), Authorize]
        public async Task<ActionResult<ResponseDTO>> DeleteAccount([FromHeader] string Authorization, DeleteAccountReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            obj.phone_no = claimResult.phone_no;
            return await _userService.DeleteAccount(obj);
        }
        #endregion

        #region HttpPost=api/User/EditPatientProfileImg
        [HttpPost("EditPatientProfileImg"), Authorize]
        public async Task<ActionResult<ResponseDTO>> EditPatientProfileImg([FromHeader] string Authorization, EditPatientProfileImgReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            obj.gu_id = claimResult.gu_id;
            return await _userService.EditPatientProfileImg(obj);
        }
        #endregion

        #region HttpPost=api/User/RemoveProfileImg
        [HttpGet("RemoveProfileImg"), Authorize]
        public async Task<ActionResult<ResponseDTO>> RemoveProfileImg([FromHeader] string Authorization)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _userService.RemoveProfileImg(claimResult.id);
        }
        #endregion

        #region HttpGet=api/User/AddressType
        [HttpGet("AddressType")]
        public async Task<ActionResult<ResponseDTO>> AddressType()
        {
            return await _userService.AddressType();
        }
        #endregion

        #region HttpPost=api/User/AddCountry
        [HttpPost("AddCountry")]
        public async Task<ActionResult<ResponseDTO>> AddCountry(AddCountryReqDTO obj)
        {
            return await _userService.AddCountry(obj);
        }
        #endregion

        #region HttpGet=api/User/GetCountry?country_name=
        [HttpGet("GetCountry")]
        public async Task<ActionResult<ResponseDTO>> GetCountry(string country_name)
        {
            return await _userService.GetCountry(country_name);
        }
        #endregion

        #region HttpGet=api/User/RemoveCountry?country_id=
        [HttpGet("RemoveCountry")]
        public async Task<ActionResult<ResponseDTO>> RemoveCountry(int country_id)
        {
            return await _userService.RemoveCountry(country_id);
        }
        #endregion

        #region HttpPost=api/User/AddState
        [HttpPost("AddState")]
        public async Task<ActionResult<ResponseDTO>> AddState(AddStateReqDTO obj)
        {
            return await _userService.AddState(obj);
        }
        #endregion

        #region HttpGet=api/User/GetState?state_name=
        [HttpGet("GetState")]
        public async Task<ActionResult<ResponseDTO>> GetState(string state_name)
        {
            return await _userService.GetState(state_name);
        }
        #endregion

        #region HttpPost=api/User/AddandUpdateAddress
        [HttpPost("AddandUpdateAddress"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateAddress([FromHeader] string Authorization, AddandUpdateAddressReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            if (obj.patient_id == 0)
            {
                obj.patient_id = claimResult.id;
            }
            return await _userService.AddandUpdateAddress(obj);
        }
        #endregion

        #region HttpGet=api/User/GetAddressList?patient_id=
        [HttpGet("GetAddressList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetAddressList([FromHeader] string Authorization, long patient_id)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            if (patient_id != 0)
            {
                claimResult.id = patient_id;
            }
            return await _userService.GetAddressList(claimResult.id);
        }
        #endregion

        #region HttpPost = api/User/ActiveAddressList
        [HttpPost("ActiveAddressList")]
        public async Task<ResponseDTO> ActiveAddressList (AddandUpdateAddressReqDTO obj)
        {
            return await _userService.ActiveAddressList(obj);
        }

        #endregion

        #region HttpGet=api/User/GetAddressObj?address_id=
        [HttpGet("GetAddressObj"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetAddressObj([FromHeader] string Authorization, long address_id)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _userService.GetAddressObj(claimResult.id, address_id);
        }
        #endregion


        #region HttpPost=api/User/DeleteAddress
        [HttpPost("DeleteAddress"), Authorize]
        public async Task<ActionResult<ResponseDTO>> DeleteAddress([FromHeader] string Authorization, DeleteAddressReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _userService.DeleteAddress(obj);
        }
        #endregion

        #region HttpPost=api/User/SetPrimaryAddress
        [HttpPost("SetPrimaryAddress"), Authorize]
        public async Task<ActionResult<ResponseDTO>> SetPrimaryAddress([FromHeader] string Authorization, DeleteAddressReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _userService.SetPrimaryAddress(obj);
        }
        #endregion

        #region HttpPost=api/User/OnOffNotification
        [HttpPost("OnOffNotification"), Authorize]
        public async Task<ActionResult<ResponseDTO>> OnOffNotification([FromHeader] string Authorization, OnOffNotificationReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.patient_id = claimResult.id;
            return await _userService.OnOffNotification(obj);
        }
        #endregion


        #region HttpGet=api/User/GetEmployeeDetails?EmployeeId=
        [HttpGet("GetEmployeeDetails"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetEmployeeDetails(string EmployeeId)
        {
            return await _userService.GetEmployeeDetails(EmployeeId);
        }
        #endregion

        #region HttpPost=api/User/AddUpdateDiscount
        [HttpPost("AddUpdateDiscount")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateDiscount(AddUpdateDiscountReqDTO obj)
        {
            return await _userService.AddUpdateDiscount(obj);
        }
        #endregion


        #region HttpGet=api/User/Coins_Credit_Debit
        [HttpPost("Coins_Credit_Debit")]
        public async Task<ActionResult<ResponseDTO>> Coins_Credit_Debit(Coins_Credit_DebitReqDTO obj)
        {
            return await _userService.Coins_Credit_Debit(obj);
        }
        #endregion


        #region EMR

        #region HttpPost=api/User/EmrLogin
        [HttpPost("EmrLogin")]
        public async Task<ActionResult<ResponseDTO>> EmrLogin(userReqDTO obj)
        {
            return await _userService.EmrLogin(obj);
        }
        #endregion

        #region HttpPost=api/User/EmrRegisterPatient
        [HttpPost("EmrRegisterPatient")]
        public async Task<ActionResult<ResponseDTO>> EmrRegisterPatient(EMRPatientReqDTO obj)
        {
            return await _userService.EmrRegisterPatient(obj);
        }
        #endregion

        #region HttpPost=api/User/EmrPatientDetails
        [HttpPost("EmrPatientDetails")]
        public async Task<ActionResult<ResponseDTO>> EmrPatientDetails(EMRPatientReqDTO obj)
        {
            return await _userService.EmrPatientDetails(obj);
        }
        #endregion


        #endregion

    }

}
