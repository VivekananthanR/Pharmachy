using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using Microsoft.AspNetCore.Mvc;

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
        Task<AddUpdateEmployeeReqDTO> GetEmployeeObj(long emp_id);
        Task<ResponseDTO> Change_Employee_Account_Status(AddUpdateEmployeeReqDTO obj);
        Task<ResponseDTO> GetClinicCity();
        Task<ResponseDTO> Get_User_Type_Permissions();  
        Task<ResponseDTO> Save_User_Type_Permissions(MasterCategory_ResDTO[] obj);
        Task<ResponseDTO> Add_Update_Master_Category(MasterCategory_ResDTO obj);
        Task<ResponseDTO> Save_User_Type_DragDrop_Priority(UpdateMasterCategoryPriorityReqDTO obj);
        Task<ResponseDTO> GetEmployeeListBaseOnRole(GetEmployeeListBaseOnRoleReqDTO obj);
        Task<ResponseDTO> DeliveryPersonLogin(DeliveryPersonLoginReqDTO obj);
        Task<ResponseDTO> UpcomingDeliveryList(long emp_id);
        Task<ResponseDTO> StartDelivery(StartDeliveryReqDTO obj);
        Task<ResponseDTO> EndDelivery(EndDeliveryReqDTO obj);
        Task<ResponseDTO> DeliveryHistoryList(long emp_id, string status);
        Task<ResponseDTO> GetOrderHoldReasonList();
        Task<ResponseDTO> OrderDeliveredByList();
        Task<ResponseDTO> GetDosageList();
        Task<ResponseDTO> Get_City_Area(long? main_city_id);
        Task<ResponseDTO> Create_Commitment_Request(Create_Commitment_RequestReqDTO obj);
        Task<ResponseDTO> Get_Commitment_Request_List(Get_Commitment_Request_ListReqDTO obj);
        Task<ResponseDTO> Create_Bounce_Request(Create_Bounce_RequestReqDTO obj);
        Task<ResponseDTO> Get_Bounce_Request_List(Get_Bounce_Request_ListReqDTO obj);
        Task<ResponseDTO> Insert_ROL_excel(Rol_Excel_Insert_ResDTO obj);
        Task<ResponseDTO> Update_Rol_request(Rol_Update_Item_Master_ResDTO obj);
        Task<ResponseDTO> Get_Rol_List(Get_Rol_Request_ListReqDTO obj);
        Task<ResponseDTO> Update_Tele_Order_Request(Create_Tele_Order_RequestReqDTO obj);
        Task<ResponseDTO> Get_Tele_Order_List(Get_Tele_Order_ResDTO obj);
    }
}
