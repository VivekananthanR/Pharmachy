using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System.Text.Json;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class StandardReqDTO
    {
    }
    public class GetProductsReqDTO
    {

    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ImageURL
    {
        public string URL { get; set; }
    }

    public class ProductList2ResDTO
    {
        public long ProductId {  get; set; }
        public long ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductFullName { get; set; }
        public string AlternateProductCode { get; set; }
        public string UnitDescription { get; set; }
        public string EANCode { get; set; }
        public string SeasonCode { get; set; }
        public string SeasonDescription { get; set; }
        public string ColorCode { get; set; }
        public string ColorName { get; set; }
        public string SizeCode { get; set; }
        public string SizeDescription { get; set; }
        public string ToonLabelCode { get; set; }
        public string ToonLabelDescription { get; set; }
        public string ManufacturerCode { get; set; }
        public string ManufacturerName { get; set; }
        public string ManufacturerCountryCode { get; set; }
        public string ManufacturerCountryName { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string DeptAltCode { get; set; }
        public string DeptShortName { get; set; }
        public string ClassCode { get; set; }
        public string ClassName { get; set; }
        public string ClassAltCode { get; set; }
        public string ClassShortName { get; set; }
        public string SubClassCode { get; set; }
        public string SubClassName { get; set; }
        public string SubClassAltCode { get; set; }
        public string SubClassShortName { get; set; }
        public long BrandCode { get; set; }
        public string BrandName { get; set; }
        public string AlternateBrandCode { get; set; }
        public string BrandShortName { get; set; }
        public string ArticleCode { get; set; }
        public string ArticleDescription { get; set; }
        public string ArticleNumber { get; set; }
        public string HSNCode { get; set; }
        public string HSNDescription { get; set; }
        public double EffectiveTaxPercentage { get; set; }
        public double CentralSalesTax { get; set; }
        public double LocalSalesTax { get; set; }
        public string TaxDescription { get; set; }
        public double SalesPrice { get; set; }
        public double MRP { get; set; }
        //public string ActiveStatus { get; set; }
        public bool ActiveStatus { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public string TaxCategoryCode { get; set; }
        public bool WebActiveStatus { get; set; }
        public double SaleUnit { get; set; }
        public double PurchaseUnit { get; set; }
        public string ScheduleCode { get; set; }
        public string ScheduleTypeCode { get; set; }
        public string ScheduleTypeDescription { get; set; }
        public string CombinationCode { get; set; }
        public string CombinationName { get; set; }
        public string PackageInformation { get; set; }
        public string HasMultipleUnits { get; set; }
        public string PriceUOMCode { get; set; }
        public string PriceUOMDescription { get; set; }
        public string StockUOMCode { get; set; }
        public string UOMDescription { get; set; }
        public double WebSalesPrice { get; set; }
        public double WebMRP { get; set; }
        public string ProtectedProduct { get; set; }
        public double DefaultDiscountPercentage { get; set; }
    }


}
