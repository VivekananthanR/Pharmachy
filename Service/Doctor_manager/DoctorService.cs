using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IDoctor_manager;
using chc_pharma_API.IService.IToken;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Doctor_manager
{
    public class DoctorService : IDoctorService
    {

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public string ErrorMessage = string.Empty;

        public DoctorService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
        }

        public async Task<ResponseDTO> AddSpecialityType(AddSpecialityTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if(obj.specialty_type_id == 0) query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_insert(obj);
                else query= AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_Update(obj);
                await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(ResponseMessage.Saved_Successfully);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetSpecialityType(string speciality_type)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_select(speciality_type);
                var data = await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(speciality_type, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> RemoveSpecialityType(long speciality_type_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_delete(speciality_type_id);
                await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(ResponseMessage.Remove_Successfully);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(speciality_type_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
    }
}
