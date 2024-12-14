using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.Emr_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IToken;

namespace chc_pharma_API.Service.Emr_manager
{
    public class EmrMedicalService : IEmrMedicalService
    {

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");

        public EmrMedicalService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
        }

        public async Task<ResponseDTO> EMRAddAndUpdateBill(CreateBillReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                if (obj.bill_id == 0)
                {
                    query = CreateBillReqDTO.EMR_medical_bill_insert();
                    obj.bill_id = await _dp.ExecuteAndGetId(query, obj, EMR_db);

                    foreach(var item in obj.prescriptions)
                    {
                        item.bill_id = obj.bill_id;
                    }

                    query = Presciprtions.EMR_bill_prescriptions_insert();
                    await _dp.Execute(query, obj.prescriptions, EMR_db);
                }

                return new ResponseDTO(new {bill_id=obj.bill_id},false);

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
