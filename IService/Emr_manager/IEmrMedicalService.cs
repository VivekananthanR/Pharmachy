using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.Emr_manager
{
    public interface IEmrMedicalService
    {
        Task<ResponseDTO> EMRAddAndUpdateBill(CreateBillReqDTO obj);
        Task<ResponseDTO> EMRBillDetails_SP(MedicalBillListReqDTO obj);
        Task<ResponseDTO> EMRBillDelete(EMRBillDeleteReqDTO obj);
        Task<ResponseDTO> EMRDownLoadExcelAppointment(EMRDownLoadExcelAppointmentReqDTO obj);
        Task<ResponseDTO> EMRDownLoadExcelPatientReport(long? clinic_id);
        Task<ResponseDTO> EMRDeleteAppointment(DeleteAppointment obj);
        Task<ResponseDTO> EMRClinicDetails(long clinic_id);
    }
}
