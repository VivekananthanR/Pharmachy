using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IClinic_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IStandard_api;
using chc_pharma_API.Service.Home_manager;

namespace chc_pharma_API.Service.Clinic_manager
{
    public class ClinicService : IClinicService
    {

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public ClinicService(IDapperSqlService dp, IConfiguration config)
        {
            _dp = dp;
            _config = config;

            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
        }

        public async Task<ResponseDTO> AddUpdateClinic(ClinicReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;  
            try
            {

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
    }
}
