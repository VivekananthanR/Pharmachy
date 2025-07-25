using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.Emr_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IToken;
using Nancy;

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

                    foreach (var item in obj.prescriptions)
                    {
                        item.bill_id = obj.bill_id;
                    }

                    query = Presciprtions.EMR_bill_prescriptions_insert();
                    await _dp.Execute(query, obj.prescriptions, EMR_db);
                }

                return new ResponseDTO(new { bill_id = obj.bill_id }, false);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EMRBillDelete(EMRBillDeleteReqDTO obj)
        {
             ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = EMRBillDeleteReqDTO.EMR_medical_bill_update();
                int a= await _dp.Execute(query, obj, EMR_db);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Remove_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EMRBillDetails_SP(MedicalBillListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                query = MedicalBillListReqDTO.MedicalBillList_select(obj);
                var (summary, bills) = await _dp.SelectQuery<dynamic, BillListResDTO>(query, obj, EMR_db);


                if (bills != null)
                {
                    foreach (var bill in bills)
                    {
                        query = MedicalBillListReqDTO.EMR_bill_prescriptions_select(bill.bill_id);
                        bill.productList = (await _dp.SelectQuery<ProductListResDTO>(query, connectionString: EMR_db)).ToList();
                    }
                }

                // Check if data is returned and prepare the response
                if (summary != null && summary.Any() && bills != null)
                {
                    var response = new
                    {
                        totalRecord = summary.FirstOrDefault()?.totalRecord ?? 0,
                        totalAmount = summary.FirstOrDefault()?.totalAmount ?? 0,
                        items = bills
                    };

                    return new ResponseDTO(response, false);
                }
                return new ResponseDTO(true,ResponseMessage.Results_NotFound);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EMRDeleteAppointment(DeleteAppointment obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = DeleteAppointment.EMR_book_appointment_delete();
                int c= await _dp.Execute(query, obj, EMR_db);
                return new ResponseDTO(c>0,c>0?ResponseMessage.Remove_Successfully:ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EMRDownLoadExcelAppointment(EMRDownLoadExcelAppointmentReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = EMRDownLoadExcelAppointmentReqDTO.AppointmentExcel_select();
                var data = (await _dp.SelectQuery<EMRDownLoadExcelAppointmentResDTO>(query, obj, EMR_db)).ToList();
                return new ResponseDTO(data, false);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EMRDownLoadExcelPatientReport(long? clinic_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = EMRDownLoadExcelPatientReportResDTO.EMR_patients_select();
                var data = (await _dp.SelectQuery<EMRDownLoadExcelPatientReportResDTO>(query, new {clinic_id = clinic_id}, EMR_db)).ToList();
                return new ResponseDTO(data, false);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(clinic_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> EMRClinicDetails(long clinic_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = userReqDTO.EMR_clinic_master_select();
                var data = await _dp.SelectQuery<ClinicReqDTO>(query, new { clinic_id = clinic_id }, EMR_db);
                return new ResponseDTO(clinic_id == 0 ? data.ToList():data.FirstOrDefault(), false);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(clinic_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
    }
}
