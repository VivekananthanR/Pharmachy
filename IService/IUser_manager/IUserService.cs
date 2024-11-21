using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IUser_manager
{
    public interface IUserService
    {
        Task<ResponseDTO> SignIn(SignInReqDTO obj);
        Task<ResponseDTO> VerifyOtp(VerifyOtpReqDTO obj);
        Task<ResponseDTO> PatientLogin(PatientLoginReqDTO obj);
        Task<ResponseDTO> AddressType();
        Task<ResponseDTO> AddCountry(AddCountryReqDTO obj);
        Task<ResponseDTO> GetCountry(string country_name);
        Task<ResponseDTO> RemoveCountry(int country_id);
        Task<ResponseDTO> AddState(AddStateReqDTO obj);
        Task<ResponseDTO> GetState(string state_name);
        Task<ResponseDTO> AddandUpdateAddress(AddandUpdateAddressReqDTO obj);
        Task<ResponseDTO> GetAddressList(long patient_id);
        Task<ResponseDTO> DeleteAddress(DeleteAddressReqDTO obj);
        Task<ResponseDTO> SetPrimaryAddress(DeleteAddressReqDTO obj);
        Task<ResponseDTO> OnOffNotification(OnOffNotificationReqDTO obj);
    }
}
