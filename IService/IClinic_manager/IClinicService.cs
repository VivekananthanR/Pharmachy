using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IClinic_manager
{
    public interface IClinicService
    {
        Task<ResponseDTO> AddUpdateClinic(ClinicReqDTO obj);
        Task<ResponseDTO> GetClinics(ClinicReqDTO obj);
        Task<List<ClinicReqDTO>> GetClinicList(ClinicReqDTO obj);
        Task<ResponseDTO> AddUpdateEmployeeType(EmployeeTypeReqDTO obj);
        Task<ResponseDTO> GetEmployeeType(EmployeeTypeReqDTO obj);
        Task<List<EmployeeTypeReqDTO>> GetEmployeeTypeList(EmployeeTypeReqDTO obj);
        Task<ResponseDTO> AddUpdateEmployee(AddUpdateEmployeeReqDTO obj);
        Task<ResponseDTO> GetEmployeeList(AddUpdateEmployeeReqDTO obj);
        Task<ResponseDTO> GetEmployeeNameList(string EmployeeName);
        Task<ResponseDTO> GetEmployeeObj(AddUpdateEmployeeReqDTO obj);
        Task<ResponseDTO> Change_Employee_Account_Status(AddUpdateEmployeeReqDTO obj);
        Task<ResponseDTO> GetClinicCity();
    }
}
