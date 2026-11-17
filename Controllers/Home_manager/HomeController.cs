using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IHome_manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Home_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IHomeService _homeService;

        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }


        #region HttpPost=api/Home/AddandUpdateCategory
        [HttpPost("AddandUpdateCategory")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateCategory(CategoryReqDTO obj)
        {
            return await _homeService.AddandUpdateCategory(obj);
        }
        #endregion


        #region HttpPost=api/Home/UploadImgCategory
        [HttpPost("UploadImgCategory")]
        public async Task<ActionResult<ResponseDTO>> UploadImgCategory(UploadImgReqDTO obj)
        {
            return await _homeService.UploadImgCategory(obj);
        }
        #endregion



        #region HttpGet=api/Home/GetCategory
        [HttpGet("GetCategory")]
        public async Task<ActionResult<ResponseDTO>> GetCategory()
        {
            return await _homeService.GetCategory();
        }
        #endregion

        #region HttpPost=api/Home/RemoveCategory
        [HttpPost("RemoveCategory")]
        public async Task<ActionResult<ResponseDTO>> RemoveCategory(CategoryReqDTO obj)
        {
            return await _homeService.RemoveCategory(obj);
        }
        #endregion

        #region HttpPost=api/Home/AddandUpdateSubCategoryTitle
        [HttpPost("AddandUpdateSubCategoryTitle")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateSubCategoryTitle(SubCategoryTitleReqDTO obj)
        {
            return await _homeService.AddandUpdateSubCategoryTitle(obj);
        }
        #endregion

        #region HttpGet=api/Home/GetSubCategoryTitle?category_id=
        [HttpGet("GetSubCategoryTitle")]
        public async Task<ActionResult<ResponseDTO>> GetSubCategoryTitle(long category_id)
        {
            return await _homeService.GetSubCategoryTitle(category_id);
        }
        #endregion

        #region HttpPost=api/Home/RemoveSubCategoryTitle
        [HttpPost("RemoveSubCategoryTitle")]
        public async Task<ActionResult<ResponseDTO>> RemoveSubCategoryTitle(SubCategoryTitleReqDTO obj)
        {
            return await _homeService.RemoveSubCategoryTitle(obj);
        }
        #endregion


        #region HttpPost=api/Home/AddandUpdateSubCategory
        [HttpPost("AddandUpdateSubCategory")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateSubCategory(SubCategoryReqDTO obj)
        {
            return await _homeService.AddandUpdateSubCategory(obj);
        }
        #endregion



        #region HttpPost=api/Home/UploadImgSubCategory
        [HttpPost("UploadImgSubCategory")]
        public async Task<ActionResult<ResponseDTO>> UploadImgSubCategory(UploadImgReqDTO obj)
        {
            return await _homeService.UploadImgSubCategory(obj);
        }
        #endregion

        #region HttpGet=api/Home/GetSubCategory?sub_category_title_id=
        [HttpGet("GetSubCategory")]
        public async Task<ActionResult<ResponseDTO>> GetSubCategory(long sub_category_title_id)
        {
            return await _homeService.GetSubCategory(sub_category_title_id);
        }
        #endregion




        #region HttpGet=api/Home/Get_Category_Master
        [HttpGet("Get_Category_Master")]
        public async Task<ActionResult<ResponseDTO>> Get_Category_Master()
        {
            return await _homeService.Get_Category_Master();
        }
        #endregion

        #region HttpGet=api/Home/Get_Main_Sub_Category_Master?category_id=
        [HttpGet("Get_Main_Sub_Category_Master")]
        public async Task<ActionResult<ResponseDTO>> Get_Main_Sub_Category_Master(long? category_id)
        {
            return await _homeService.Get_Main_Sub_Category_Master(category_id);
        }
        #endregion

        #region HttpPost=api/Home/Get_Sub_Category_Master
        [HttpPost("Get_Sub_Category_Master")]
        public async Task<ActionResult<ResponseDTO>> Get_Sub_Category_Master(Get_Sub_Category_MasterReqDTO obj)
        {
            return await _homeService.Get_Sub_Category_Master(obj);
        }
        #endregion

        #region HttpPost=api/Home/RemoveSubCategory
        [HttpPost("RemoveSubCategory")]
        public async Task<ActionResult<ResponseDTO>> RemoveSubCategory(SubCategoryReqDTO obj)
        {
            return await _homeService.RemoveSubCategory(obj);
        }
        #endregion


        #region HttpPost=api/Home/GetProductList
        [HttpPost("GetProductList")]
        public async Task<ActionResult<ResponseDTO>> GetProductList([FromBody] GetProductListReqDTO obj)
        {
            return await _homeService.GetProductList(obj);
        }
        #endregion


        #region HttpPost=api/Home/Get_Product_List_Master
        [HttpPost("Get_Product_List_Master"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Get_Product_List_Master(Get_Product_List_Master_ReqDTO obj)
        {
            return await _homeService.Get_Product_List_Master(obj);
        }
        #endregion

        #region HttpGet=api/Home/Get_Product_Excel_Format
        [HttpGet("Get_Product_Excel_Format")]
        public async Task<IActionResult> Get_Product_Excel_Format()
        {
            var file = await _homeService.Get_Product_Excel_Format();
            return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Product_List.xlsx");
        }
        #endregion

        #region  HttpPost=api/Home/Bulk_Update_Product_Mrp
        [HttpPost("Bulk_Update_Product_Mrp"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Bulk_Update_Product_Mrp([FromHeader] string Authorization, IFormFile file)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            return await _homeService.Bulk_Update_Product_Mrp(file, claimResult.id);
        }
        #endregion


        #region HttpPost=api/Home/Get_Recent_View_Product
        [Authorize]
        [HttpPost("Get_Recent_View_Product")]
        public async Task<ActionResult<ResponseDTO>> Get_Recent_View_Product([FromBody] RecentlyViewedReqDTO obj)
        {
            return await _homeService.Get_Recent_View_Product(obj);
        }

        #endregion

        #region HttpGet=api/Home/GetBuyItAgainProducts
        [Authorize]
        [HttpGet("GetBuyItAgainProducts")]
        public async Task<ActionResult<ResponseDTO>> GetBuyItAgainProducts()
        {

            return await _homeService.GetBuyItAgainProducts();
        }

        #endregion


        #region HttpGet=api/Home/GlobalSearch?=searchdata
        [HttpGet("GlobalSearch")]
        public async Task<ActionResult<ResponseDTO>> GlobalSearch(string searchdata)
        {
            return await _homeService.GlobalSearch(searchdata);
        }
        #endregion



        #region HttpPost=api/Home/SearchProductList
        [HttpPost("SearchProductList")]
        public async Task<ActionResult<ResponseDTO>> SearchProductList(SearchProductListReqDTO obj)
        {
            return await _homeService.SearchProductList(obj);
        }
        #endregion

        #region HttpPost=/api/Home/GetSidebarFilter
        [HttpPost("GetSidebarFilter")]
        public async Task<ActionResult<ResponseDTO>> GetSidebarFilter([FromBody] SidebarFilterReqDTO obj)
        {
            return await _homeService.GetSidebarFilter(obj);
        }
        #endregion

        #region HttpPost=api/Home/FilterProductList 
        [HttpPost("FilterProductList")]
        public async Task<ActionResult<ResponseDTO>> FilterProductList(ProductFilterReqDTO obj)
        {
            return await _homeService.FilterProductList(obj);
        }
        #endregion


        #region HttpPost=api/Home/AddUpdateProductImg
        [HttpPost("AddUpdateProductImg")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateProductImg(List<ProductImgReqDTO> obj)
        {
            return await _homeService.AddUpdateProductImg(obj);
        }
        #endregion


        #region HttpPost=api/Home/AddandUpdateSettings
        [HttpPost("AddandUpdateSettings")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateSettings(AddandUpdateSettingsReqDTO obj)
        {
            return await _homeService.AddandUpdateSettings(obj);
        }
        #endregion



        #region HttpGet=api/Home/GetSettings
        [HttpGet("GetSettings")]
        public async Task<ActionResult<ResponseDTO>> GetSettings()
        {
            return await _homeService.GetSettings();
        }
        #endregion


        #region HttpPost=api/Home/RemoveSettings
        [HttpPost("RemoveSettings")]
        public async Task<ActionResult<ResponseDTO>> RemoveSettings(AddandUpdateSettingsReqDTO obj)
        {
            return await _homeService.RemoveSettings(obj);
        }
        #endregion

        #region HttpPost=api/Home/Update_Live_Product_Detailes
        [HttpPost("Update_Live_Product_Detailes"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Update_Live_Product_Detailes([FromBody] List<long> ProductCode)
        {
            return await _homeService.Update_Live_Product_Detailes(ProductCode);
        }
        #endregion

        #region HttpPost=api/Home/Add_and_Update_Product_Master
        [HttpPost("Add_and_Update_Product_Master"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Add_and_Update_Product_Master([FromHeader] string Authorization, Add_and_Update_Product_MasterReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _homeService.Add_and_Update_Product_Master(obj);
        }
        #endregion


        #region HttpPost=api/Home/Add_and_Update_Product_Approve_Master
        [HttpPost("Add_and_Update_Product_Approve_Master"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Add_and_Update_Product_Approve_Master([FromHeader] string Authorization, Add_and_Update_Product_Approve_MasterReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.approved_by = claimResult.id;
            return await _homeService.Add_and_Update_Product_Approve_Master(obj);
        }
        #endregion


        #region HttpPost=api/Home/Add_and_Update_suppliers_mast
        [HttpPost("Add_and_Update_suppliers_mast"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Add_and_Update_suppliers_mast([FromHeader] string Authorization, Add_and_Update_suppliers_mastReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _homeService.Add_and_Update_suppliers_mast(obj);
        }
        #endregion

        #region HttpGet=api/Home/Get_Suppliers_mast
        [HttpGet("Get_Suppliers_mast"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Get_Suppliers_mast()
        {
            return await _homeService.Get_Suppliers_mast();
        }
        #endregion

        #region HttpPost=api/Home/Add_and_Update_customer_communication
        [HttpPost("Add_and_Update_customer_communication"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Add_and_Update_customer_communication([FromHeader] string Authorization, Add_and_Update_customer_communicationReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _homeService.Add_and_Update_customer_communication(obj);
        }
        #endregion

        #region HttpGet=api/Home/Get_customer_communication
        [HttpGet("Get_customer_communication"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Get_customer_communication()
        {
            return await _homeService.Get_customer_communication();
        }
        #endregion



        #region HttpGet=api/Home/AddUpdateCombination
        [HttpPost("AddUpdateCombination"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateCombination([FromHeader] string Authorization, AddUpdateCombinationReqDTO obj)
        {
            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _homeService.AddUpdateCombination(obj);
        }
        #endregion


        #region HttpGet=api/Home/GetCombinationList
        [HttpPost("GetCombinationList")]
        public async Task<ActionResult<ResponseDTO>> GetCombinationList(AddUpdateCombinationReqDTO obj)
        {
            return await _homeService.GetCombinationList(obj);
        }
        #endregion


        #region HttpGet=api/Home/AddUpdateDosage
        [HttpPost("AddUpdateDosage")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateDosage(AddUpdateDosageReqDTO obj)
        {
            return await _homeService.AddUpdateDosage(obj);
        }
        #endregion


        #region HttpGet=api/Home/GetDosageList
        [HttpPost("GetDosageList")]
        public async Task<ActionResult<ResponseDTO>> GetDosageList(AddUpdateDosageReqDTO obj)
        {
            return await _homeService.GetDosageList(obj);
        }
        #endregion


        #region HttpGet=api/Home/AddUpdateDose
        [HttpPost("AddUpdateDose")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateDose(AddUpdateDoseReqDTO obj)
        {
            return await _homeService.AddUpdateDose(obj);
        }
        #endregion


        #region HttpGet=api/Home/GetDoseList
        [HttpPost("GetDoseList")]
        public async Task<ActionResult<ResponseDTO>> GetDoseList(AddUpdateDoseReqDTO obj)
        {
            return await _homeService.GetDoseList(obj);
        }
        #endregion



        #region HttpGet=api/Home/AddUpdateUOM
        [HttpPost("AddUpdateUOM")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateUOM(AddUpdateUOMReqDTO obj)
        {
            return await _homeService.AddUpdateUOM(obj);
        }
        #endregion


        #region HttpGet=api/Home/GetUOMList
        [HttpPost("GetUOMList")]
        public async Task<ActionResult<ResponseDTO>> GetUOMList(AddUpdateUOMReqDTO obj)
        {
            return await _homeService.GetUOMList(obj);
        }
        #endregion



        #region HttpGet=api/Home/AddUpdateSaleUnit
        [HttpPost("AddUpdateSaleUnit")]
        public async Task<ActionResult<ResponseDTO>> AddUpdateSaleUnit(AddUpdateSaleUnitReqDTO obj)
        {
            return await _homeService.AddUpdateSaleUnit(obj);
        }
        #endregion


        #region HttpGet=api/Home/GetSaleUnitList
        [HttpPost("GetSaleUnitList")]
        public async Task<ActionResult<ResponseDTO>> GetSaleUnitList(AddUpdateSaleUnitReqDTO obj)
        {
            return await _homeService.GetSaleUnitList(obj);
        }
        #endregion


        #region HttpGet=api/Home/AddUpdateManufacturer
        [HttpPost("AddUpdateManufacturer"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateManufacturer([FromHeader] string Authorization, AddUpdateManufacturerResDTO obj)
        {

            TokenClaim claimResult = Validation.ClaimValues(Authorization);
            obj.created_by = claimResult.id;
            return await _homeService.AddUpdateManufacturer(obj);
        }
        #endregion

        #region HttpGet=api/Home/GetManufacturerList
        [HttpPost("GetManufacturer")]
        public async Task<ActionResult<ResponseDTO>> GetManufacturer(AddUpdateManufacturerResDTO obj)
        {
            return await _homeService.GetManufacturerList(obj);
        }
        #endregion


        #region EMR

        #region HttpPost=api/Home/EMRAppointmentDetails
        [HttpPost("EMRAppointmentDetails")]
        public async Task<ActionResult<ResponseDTO>> EMRAppointmentDetails(EMR_AppointmentDetailsReqDTO obj)
        {
            return await _homeService.EMRAppointmentDetails(obj);
        }
        #endregion

        #endregion

        #region HttpGet=api/Home/Get_Types_Of_Partnership

        [HttpGet("Get_Types_Of_Partnership"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Get_Types_Of_Partnership([FromHeader] string Authorization)
        {
            TokenClaim tokenClaim = Validation.ClaimValues(Authorization);

            return await _homeService.Get_Types_Of_Partnership(tokenClaim.id);
        }
        #endregion

        #region HttpPost = api/Home/Add_Partner_With_Chc
        [HttpPost("Add_Partner_With_Chc"), Authorize]
        public async Task<ActionResult<ResponseDTO>> Add_Partner_With_Chc([FromHeader] string Authorization, AddPartnerDetailsReqDTO obj)
        {
            TokenClaim tokenClaim = Validation.ClaimValues(Authorization);
            obj.created_by = tokenClaim.id;
            return await _homeService.Add_Partner_With_Chc(obj);
        }
        #endregion

        #region HttpPost=api/Home/Send_Careers_Application
        [HttpPost("Send_Careers_Application")]
        public async Task<ActionResult<ResponseDTO>> Send_Careers_Application([FromForm] careers_job_application_ReqDTO obj)
        {
            return await _homeService.Send_Careers_Application(obj);
        }

        #endregion

        #region HttpPost = api/Home/AddUpdateNews
        [HttpPost("AddUpdateNews"), Authorize]
        public async Task<ActionResult<ResponseDTO>> AddUpdateNews([FromHeader] string Authorization, AddUpdateNewsReqDTO obj)
        {
            TokenClaim tokenClaim = Validation.ClaimValues(Authorization);
            obj.created_by = tokenClaim.id;
            return await _homeService.AddUpdateNews(obj);
        }
        #endregion

        #region HttpGet=api/Home/GetNewsList
        [HttpPost("GetNewsList")]
        public async Task<ActionResult<ResponseDTO>> GetNewsList(GetNewsReqDTO obj)
        {
            return await _homeService.GetNewsList(obj);
        }
        #endregion

        #region HttpGet=api/Home/GetNewsBatchList
        [HttpGet("GetNewsBatchList")]
        public async Task<ActionResult<ResponseDTO>> GetNewsBatchList()
        {
            return await _homeService.GetNewsBatchList();
        }
        #endregion

    }
}
