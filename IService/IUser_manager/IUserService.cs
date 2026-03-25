using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.Service.User_manager;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.IService.IUser_manager
{
    public interface IUserService
    {
        Task<bool> TokenValidation(TokenValidationReqDTO obj);
        Task<ResponseDTO> SignUp(SignUpReqDTO obj);
        //Task<ResponseDTO> VerifyOtp(VerifyOtpReqDTO obj);
        Task<ResponseDTO> PatientLogin(PatientLoginReqDTO obj);
        Task<ResponseDTO> MasterEmployeeLogin(MasterEmployeeLoginReqDTO obj);
        Task<ResponseDTO> GetPatientDetails(TokenClaim claimResult);
        Task<ResponseDTO> EditPatientName(EditPatientReqDTO obj);
        Task<ResponseDTO> EditPatientEmail(EditPatientReqDTO obj);
        Task<ResponseDTO> ChangePatientPhoneNo(PatientLoginReqDTO obj, TokenClaim claimResult);
        Task<ResponseDTO> DeleteAccount(DeleteAccountReqDTO obj);
        Task<ResponseDTO> EditPatientProfileImg(EditPatientProfileImgReqDTO obj);
        Task<ResponseDTO> RemoveProfileImg(long patient_id);
        Task<ResponseDTO> AddressType();
        Task<ResponseDTO> AddCountry(AddCountryReqDTO obj);
        Task<ResponseDTO> GetCountry(string country_name);
        Task<ResponseDTO> RemoveCountry(int country_id);
        Task<ResponseDTO> AddState(AddStateReqDTO obj);
        Task<ResponseDTO> GetState(string state_name);
        Task<ResponseDTO> AddandUpdateAddress(AddandUpdateAddressReqDTO obj);
        Task<ResponseDTO> GetAddressList(long patient_id);
        Task<ResponseDTO> ActiveAddressList(AddandUpdateAddressReqDTO obj);
        Task<ResponseDTO> GetAddressObj(long patient_id, long address_id);
        Task<ResponseDTO> DeleteAddress(DeleteAddressReqDTO obj);
        Task<ResponseDTO> SetPrimaryAddress(DeleteAddressReqDTO obj);
        Task<ResponseDTO> OnOffNotification(OnOffNotificationReqDTO obj);
        Task<ResponseDTO> GetEmployeeDetails(string EmployeeId);
        Task<ResponseDTO> AddUpdateDiscount(AddUpdateDiscountReqDTO obj);
        Task<ResponseDTO> Coins_Credit_Debit(Coins_Credit_DebitReqDTO obj);
        Task<ResponseDTO> EmrLogin(userReqDTO obj);
        Task<ResponseDTO> EmrRegisterPatient(EMRPatientReqDTO obj);
        Task<ResponseDTO> EmrPatientDetails(EMRPatientReqDTO obj);
    }
}
