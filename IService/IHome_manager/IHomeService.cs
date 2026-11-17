using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IHome_manager
{
    public interface IHomeService
    {
        Task<ResponseDTO> AddandUpdateCategory(CategoryReqDTO obj);
        Task<ResponseDTO> UploadImgCategory(UploadImgReqDTO obj);
        Task<ResponseDTO> GetCategory();
        Task<ResponseDTO> RemoveCategory(CategoryReqDTO obj);
        Task<ResponseDTO> AddandUpdateSubCategoryTitle(SubCategoryTitleReqDTO obj);
        Task<ResponseDTO> GetSubCategoryTitle(long category_id);
        Task<ResponseDTO> RemoveSubCategoryTitle(SubCategoryTitleReqDTO obj);
        Task<ResponseDTO> AddandUpdateSubCategory(SubCategoryReqDTO obj);
        Task<ResponseDTO> UploadImgSubCategory(UploadImgReqDTO obj);
        Task<ResponseDTO> GetSubCategory(long sub_category_title_id);
        Task<ResponseDTO> Get_Category_Master();
        Task<ResponseDTO> Get_Main_Sub_Category_Master(long? category_id);
        Task<ResponseDTO> Get_Sub_Category_Master(Get_Sub_Category_MasterReqDTO obj);
        Task<ResponseDTO> RemoveSubCategory(SubCategoryReqDTO obj);
        Task<ResponseDTO> GetProductList(GetProductListReqDTO obj);
        Task<ResponseDTO> Get_Product_List_Master(Get_Product_List_Master_ReqDTO obj);
        Task<byte[]> Get_Product_Excel_Format();
        Task<ResponseDTO> Bulk_Update_Product_Mrp(IFormFile file, long user_id);
        //Recent-Views
        Task<ResponseDTO> Get_Recent_View_Product(RecentlyViewedReqDTO obj);
        //buy-it-again 
        Task<ResponseDTO> GetBuyItAgainProducts();

        //Filter
        Task<ResponseDTO> GetSidebarFilter(SidebarFilterReqDTO obj);
        Task<ResponseDTO> FilterProductList(ProductFilterReqDTO obj);

        Task<ResponseDTO> GlobalSearch(string searchdata);
        Task<ResponseDTO> SearchProductList(SearchProductListReqDTO obj);
        Task<ProductList2ResDTO> GetProductListObj(GetProductListReqDTO obj);
        Task<ResponseDTO> AddUpdateProductImg(List<ProductImgReqDTO> obj);
        Task<List<ProductImgReqDTO>> GetProductImgList(ProductImgReqDTO obj);
        Task<ResponseDTO> AddandUpdateSettings(AddandUpdateSettingsReqDTO obj);
        Task<ResponseDTO> GetSettings();
        Task<ResponseDTO> RemoveSettings(AddandUpdateSettingsReqDTO obj);
        Task<ResponseDTO> Update_Live_Product_Detailes(List<long> ProductCode);
        Task<ResponseDTO> Add_and_Update_Product_Master(Add_and_Update_Product_MasterReqDTO obj);
        Task<ResponseDTO> Add_and_Update_Product_Approve_Master(Add_and_Update_Product_Approve_MasterReqDTO obj);
        Task<ResponseDTO> Add_and_Update_suppliers_mast(Add_and_Update_suppliers_mastReqDTO obj);
        Task<ResponseDTO> Get_Suppliers_mast();
        Task<ResponseDTO> Add_and_Update_customer_communication(Add_and_Update_customer_communicationReqDTO obj);
        Task<ResponseDTO> Get_customer_communication();
        Task<ResponseDTO> EMRAppointmentDetails(EMR_AppointmentDetailsReqDTO obj);
        Task<ResponseDTO> AddUpdateCombination(AddUpdateCombinationReqDTO obj);
        Task<ResponseDTO> GetCombinationList(AddUpdateCombinationReqDTO obj);
        Task<ResponseDTO> AddUpdateDosage(AddUpdateDosageReqDTO obj);
        Task<ResponseDTO> GetDosageList(AddUpdateDosageReqDTO obj);
        Task<ResponseDTO> AddUpdateDose(AddUpdateDoseReqDTO obj);
        Task<ResponseDTO> GetDoseList(AddUpdateDoseReqDTO obj);
        Task<ResponseDTO> AddUpdateUOM(AddUpdateUOMReqDTO obj);
        Task<ResponseDTO> GetUOMList(AddUpdateUOMReqDTO obj);
        Task<ResponseDTO> AddUpdateSaleUnit(AddUpdateSaleUnitReqDTO obj);
        Task<ResponseDTO> GetSaleUnitList(AddUpdateSaleUnitReqDTO obj);
        Task<ResponseDTO> AddUpdateManufacturer(AddUpdateManufacturerResDTO obj);
        Task<ResponseDTO> GetManufacturerList(AddUpdateManufacturerResDTO obj);
        Task<ResponseDTO> Add_Partner_With_Chc(AddPartnerDetailsReqDTO obj);
        Task<ResponseDTO> Get_Types_Of_Partnership(long id);
        Task<ResponseDTO> Send_Careers_Application(careers_job_application_ReqDTO obj);
        Task<ResponseDTO> AddUpdateNews(AddUpdateNewsReqDTO obj);
        Task<ResponseDTO> GetNewsList(GetNewsReqDTO obj);
        Task<ResponseDTO> GetNewsBatchList();

    }
}
