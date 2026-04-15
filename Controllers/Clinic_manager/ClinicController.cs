using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IClinic_manager;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Net;

namespace chc_pharma_API.Controllers.Clinic_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        #region HttpPost=api/Clinic/AddUpdateClinic
        [HttpPost("AddUpdateClinic"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateClinic(ClinicReqDTO obj)
        {
            return await _clinicService.AddUpdateClinic(obj);
        }
        #endregion

        #region HttpPost=api/Clinic/GetClinics
        [HttpPost("GetClinics")]
        public async Task<ActionResult<ResponseDTO>> GetClinics(ClinicReqDTO obj)
        {
            return await _clinicService.GetClinics(obj);
        }
        #endregion

        #region HttpPost=api/Clinic/AddUpdateEmployeeType
        [HttpPost("AddUpdateEmployeeType")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateEmployeeType(EmployeeTypeReqDTO obj)
        {
            return await _clinicService.AddUpdateEmployeeType(obj);
        }
        #endregion
        
        #region HttpPost=api/Clinic/GetEmployeeType
        [HttpPost("GetEmployeeType")]
        public async Task<ActionResult<ResponseDTO>> GetEmployeeType(EmployeeTypeReqDTO obj)
        {
            return await _clinicService.GetEmployeeType(obj);
        }
        #endregion
        
        #region HttpPost=api/Clinic/AddUpdateEmployee
        [HttpPost("AddUpdateEmployee"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateEmployee([FromHeader] string Authorization, AddUpdateEmployeeReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _clinicService.AddUpdateEmployee(obj);
        }
        #endregion

        #region HttpPost=api/Clinic/GetEmployeeList
        [HttpPost("GetEmployeeList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetEmployeeList(AddUpdateEmployeeReqDTO obj)
        {
            return await _clinicService.GetEmployeeList(obj);
        }
        #endregion

        #region HttpGet=api/Clinic/GetEmployeeNameList?EmployeeName=
        [HttpGet("GetEmployeeNameList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetEmployeeNameList(string EmployeeName)
        {
            return await _clinicService.GetEmployeeNameList(EmployeeName);
        }
        #endregion


        #region HttpPost=api/Clinic/GetEmployeeObj
        [HttpPost("GetEmployeeObj")]
        public async Task<ActionResult<ResponseDTO>> GetEmployeeObj(AddUpdateEmployeeReqDTO obj)
        {
            return await _clinicService.GetEmployeeObj(obj);
        }
        #endregion

        #region HttpPost=api/Clinic/Change_Employee_Account_Status
        [HttpPost("Change_Employee_Account_Status"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Change_Employee_Account_Status([FromHeader] string Authorization, AddUpdateEmployeeReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.deleted_by = claimResult.id;
            return await _clinicService.Change_Employee_Account_Status(obj);
        }
        #endregion


        #region HttpGet=api/Clinic/GetClinicCity
        [HttpGet("GetClinicCity")]
        public async Task<ActionResult<ResponseDTO>> GetClinicCity()
        {
            return await _clinicService.GetClinicCity();
        }
        #endregion


        #region HttpGet=api/Clinic/Get_User_Type_Permissions
        [HttpGet("Get_User_Type_Permissions"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Get_User_Type_Permissions([FromHeader] string Authorization)
        {
            return await _clinicService.Get_User_Type_Permissions();
        }
        #endregion

        #region HttpPost=api/Clinic/Save_User_Type_Permissions
        [HttpPost("Save_User_Type_Permissions"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Save_User_Type_Permissions(MasterCategory_ResDTO[] obj)
        {
            return await _clinicService.Save_User_Type_Permissions(obj);
        }
        #endregion

        #region HttpPost = api/Clinic/Add_Update_Master_Category
        [HttpPost ("Add_Update_Master_Category"), Authorize]
        public async Task<ResponseDTO> Add_Update_Master_Category([FromHeader] string Authorization,[FromBody]MasterCategory_ResDTO obj)
        {
            TokenClaim tokenClaim = Validation.ClaimValues(Authorization);
            obj.created_by = tokenClaim.id;
            return await _clinicService.Add_Update_Master_Category(obj);
        }
        #endregion


        #region HttpPost = api/Clinic/Save_User_Type_DragDrop_Priority
        [HttpPost("Save_User_Type_DragDrop_Priority"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Save_User_Type_DragDrop_Priority([FromBody] UpdateMasterCategoryPriorityReqDTO obj)
        {
            return await _clinicService.Save_User_Type_DragDrop_Priority(obj);
        }
        #endregion


        #region HttpPost=api/Clinic/GetEmployeeListBaseOnRole
        [HttpPost("GetEmployeeListBaseOnRole"), Authorize]
        public async Task<ActionResult<ResponseDTO>> GetEmployeeListBaseOnRole(GetEmployeeListBaseOnRoleReqDTO obj)
        {
            return await _clinicService.GetEmployeeListBaseOnRole(obj);
        }
        #endregion

        #region HttpPost=api/Clinic/DeliveryPersonLogin
        [HttpPost("DeliveryPersonLogin")]
        public async Task<ActionResult<ResponseDTO>> DeliveryPersonLogin(DeliveryPersonLoginReqDTO obj)
        {
            return await _clinicService.DeliveryPersonLogin(obj);
        }
        #endregion

        #region HttpGet=api/Clinic/UpcomingDeliveryList
        [HttpGet("UpcomingDeliveryList"),Authorize]
        public async Task<ActionResult<ResponseDTO>> UpcomingDeliveryList([FromHeader] string Authorization)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _clinicService.UpcomingDeliveryList(claimResult.id);
        }
        #endregion


        #region HttpPost=api/Clinic/StartDelivery
        [HttpPost("StartDelivery"), Authorize]
        public async Task<ActionResult<ResponseDTO>> StartDelivery([FromHeader] string Authorization, StartDeliveryReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.shipped_by = claimResult.id;
            return await _clinicService.StartDelivery(obj);
        }
        #endregion

        #region HttpPost=api/Clinic/EndDelivery
        [HttpPost("EndDelivery"), Authorize]
        public async Task<ActionResult<ResponseDTO>> EndDelivery([FromHeader] string Authorization, EndDeliveryReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.delivered_by_id = claimResult.id;
            return await _clinicService.EndDelivery(obj);
        }
        #endregion

        #region HttpGet=api/Clinic/DeliveryHistoryList
        [HttpGet("DeliveryHistoryList"), Authorize]
        public async Task<ActionResult<ResponseDTO>> DeliveryHistoryList([FromHeader] string Authorization, string status)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _clinicService.DeliveryHistoryList(claimResult.id, status);
        }
        #endregion

        
        #region HttpGet=api/Clinic/GetOrderHoldReasonList
        [HttpGet("GetOrderHoldReasonList")]
        public async Task<ActionResult<ResponseDTO>> GetOrderHoldReasonList()
        {
            return await _clinicService.GetOrderHoldReasonList();
        }
        #endregion

        
        #region HttpGet=api/Clinic/OrderDeliveredByList
        [HttpGet("OrderDeliveredByList")]
        public async Task<ActionResult<ResponseDTO>> OrderDeliveredByList()
        {
            return await _clinicService.OrderDeliveredByList();
        }
        #endregion
          
        #region HttpGet=api/Clinic/GetDosageList
        [HttpGet("GetDosageList")]
        public async Task<ActionResult<ResponseDTO>> GetDosageList()
        {
            return await _clinicService.GetDosageList();
        }
        #endregion

         #region HttpGet=api/Clinic/Get_City_Area
        [HttpGet("Get_City_Area")]
        public async Task<ActionResult<ResponseDTO>> Get_City_Area(long? main_city_id)
        {
            return await _clinicService.Get_City_Area(main_city_id);
        }
        #endregion

        #region HttpPost=api/Clinic/Create_Commitment_Request
        [HttpPost("Create_Commitment_Request"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Add_Commitment_details([FromHeader] string Authorization, Create_Commitment_RequestReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _clinicService.Create_Commitment_Request(obj);
        }
        #endregion


        #region HttpPost=api/Clinic/Get_Commitment_Request_List
        [HttpPost("Get_Commitment_Request_List")]
        public async Task<ActionResult<ResponseDTO>> Get_Commitment_Request_List([FromHeader] string Authorization, Get_Commitment_Request_ListReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _clinicService.Get_Commitment_Request_List(obj);
        }
        #endregion


        #region HttpPost=api/Clinic/Create_Bounce_Request
        [HttpPost("Create_Bounce_Request"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Create_Bounce_Request([FromHeader] string Authorization, Create_Bounce_RequestReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _clinicService.Create_Bounce_Request(obj);
        }
        #endregion

        #region HttpPost=api/Clinic/Get_Bounce_Request_List
        [HttpPost("Get_Bounce_Request_List")]
        public async Task<ActionResult<ResponseDTO>> Get_Bounce_Request_List([FromHeader] string Authorization, Get_Bounce_Request_ListReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _clinicService.Get_Bounce_Request_List(obj);
        }
        #endregion



        #region HttpPost=api/Clinic/Download_ROL_Excel_Format


        //rol
        [HttpGet("Download_ROL_Excel_Format")]
        public IActionResult Download_ROL_Excel_Format()
        {
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("ROL_Format");

                // Headers
                ws.Cell(1, 1).Value = "product_code";
                ws.Cell(1, 2).Value = "product_name";
                ws.Cell(1, 3).Value = "warehouse_stock";
                ws.Cell(1, 4).Value = "order_qty";
                ws.Cell(1, 5).Value = "sale_unit";

                // Style Header
                var headerRange = ws.Range(1, 1, 1, 5);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;

                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "ROL_Format.xlsx"
                    );
                }
            }
        }
        #endregion

        #region HttpPost=api/Clinic/Insert_ROL_excel
        [HttpPost("Insert_ROL_excel")]
        public async Task<ActionResult<ResponseDTO>> Insert_ROL_excel([FromHeader] string Authorization, Rol_Excel_Insert_ResDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _clinicService.Insert_ROL_excel(obj);
        }
        #endregion

        #region HTttpPost=api/Clinic/Update_Rol_request
        [HttpPost("Update_Rol_request")]
        public async Task<ActionResult<ResponseDTO>> Update_Rol_request([FromHeader] string Authorization, Rol_Update_Item_Master_ResDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _clinicService.Update_Rol_request(obj);
        }
        #endregion

        #region HTttpPost= api/Clinic/Get_Rol_List
        [HttpPost("Get_Rol_List")]
        public async Task<ActionResult<ResponseDTO>> Get_Rol_List([FromHeader] string Authorization, Get_Rol_Request_ListReqDTO obj)
        {
            return await _clinicService.Get_Rol_List(obj);
        }
        #endregion
        #region HttpPost=api/Clinic/Update_Tele_Order_Request
        [HttpPost("Update_Tele_Order_Request")]
        public async Task<ActionResult<ResponseDTO>> Update_Tele_Order_Request([FromHeader] string Authorization, Create_Tele_Order_RequestReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _clinicService.Update_Tele_Order_Request(obj);
        }
        #endregion
        #region HttpPost=api/Clinic/Get_Tele_Order_List
        [HttpPost("Get_Tele_Order_List")]
        public async Task<ActionResult<ResponseDTO>> Get_Tele_Order_List([FromHeader] string Authorization, Get_Tele_Order_ResDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _clinicService.Get_Tele_Order_List(obj);
        }
        #endregion

    }
}
