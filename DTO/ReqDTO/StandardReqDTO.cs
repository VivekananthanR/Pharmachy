using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System.Text.Json;
using Microsoft.Extensions.Primitives;
using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class StandardReqDTO
    {
    }
    public class GetProductsReqDTO
    {

    }

    public class ImageURL
    {
        public string URL { get; set; }
    }

    public class ProductList2ResDTO
    {
        public long ProductId { get; set; }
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
        public long? category_id { get; set; }
        public string ClassShortName { get; set; }
        public string SubClassCode { get; set; }
        public string SubClassName { get; set; }
        public long? sub_category_id { get; set; }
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
        public DateTime? LastModifiedOn {  get; set; }
        public double PerUnitSalesPrice {  get; set; }
        public string description { get; set; }
        public bool? is_active { get; set; }
        public bool? with_prescription { get; set; }

        public long? uom_id { get; set;}
        public string uom_name { get; set; }
        public long? sale_unit_id { get; set; }
        public string sale_unit_name { get; set; }
        public string unit_short_name { get; set; }
        public long? dosage_id { get; set; }
        public string dosage_name { get; set; }

        public List<ProductCombinationListResDTO> ProductCombinationListResDTOs { get; set; }

        public List<ProductImgReqDTO> productImgReqDTOs { get; set; }

        #region Query
        internal static string product_insert()
        {
            return $@"INSERT INTO {Tbl.product}
(ProductCode, ProductName, ProductFullName, AlternateProductCode, UnitDescription, EANCode, SeasonCode, SeasonDescription, ColorCode, ColorName, 
SizeCode, SizeDescription, ToonLabelCode, ToonLabelDescription, ManufacturerCode, ManufacturerName, ManufacturerCountryCode, ManufacturerCountryName,
DepartmentCode, DepartmentName, DeptAltCode, DeptShortName, ClassCode, ClassName, category_id, ClassShortName, SubClassCode, SubClassName, sub_category_id, 
SubClassShortName, BrandCode, BrandName, AlternateBrandCode, BrandShortName, ArticleCode, ArticleDescription, ArticleNumber, HSNCode, HSNDescription, 
EffectiveTaxPercentage, CentralSalesTax, LocalSalesTax, TaxDescription, SalesPrice, MRP, ActiveStatus, CreatedOn, ModifiedOn, TaxCategoryCode, WebActiveStatus,
SaleUnit, PurchaseUnit, ScheduleCode, ScheduleTypeCode, ScheduleTypeDescription, CombinationCode, CombinationName, PackageInformation, HasMultipleUnits, 
PriceUOMCode, PriceUOMDescription, StockUOMCode, UOMDescription, WebSalesPrice, WebMRP, ProtectedProduct, DefaultDiscountPercentage)
VALUES
(@ProductCode, @ProductName, @ProductFullName, @AlternateProductCode, @UnitDescription, @EANCode, @SeasonCode, @SeasonDescription, @ColorCode, @ColorName, 
@SizeCode, @SizeDescription, @ToonLabelCode, @ToonLabelDescription, @ManufacturerCode, @ManufacturerName, @ManufacturerCountryCode, @ManufacturerCountryName,
@DepartmentCode, @DepartmentName, @DeptAltCode, @DeptShortName, @ClassCode, @ClassName, @category_id, @ClassShortName, @SubClassCode, @SubClassName, @sub_category_id, 
@SubClassShortName, @BrandCode, @BrandName, @AlternateBrandCode, @BrandShortName, @ArticleCode, @ArticleDescription, @ArticleNumber, @HSNCode, @HSNDescription, 
@EffectiveTaxPercentage, @CentralSalesTax, @LocalSalesTax, @TaxDescription, @SalesPrice, @MRP, @ActiveStatus, @CreatedOn, @ModifiedOn, @TaxCategoryCode, @WebActiveStatus,
@SaleUnit, @PurchaseUnit, @ScheduleCode, @ScheduleTypeCode, @ScheduleTypeDescription, @CombinationCode, @CombinationName, @PackageInformation, @HasMultipleUnits, 
@PriceUOMCode, @PriceUOMDescription, @StockUOMCode, @UOMDescription, @WebSalesPrice, @WebMRP, @ProtectedProduct, @DefaultDiscountPercentage)";
        }
        #endregion
    }


    public class SearchCustomerReqDTO
    {
        public string SearchBy { get; set; }
        public string SearchFor { get; set; }
    }


    public class GetInventoryReqDTO
    {
        public string Location{ get; set; } = string.Empty;
        public string DateFilter{ get; set; } = string.Empty;
        public string ProductCode{ get; set; } = string.Empty;

        #region Query

        internal static string product_updateInventory()
        {
            return $@"UPDATE {Tbl.product}
                    set MRP= @MRP,
                    SalesPrice = @SalesPrice,
                    LastModifiedOn = @LastModifiedOn,
                    SaleUnit = @SaleUnit,
                    PerUnitSalesPrice = @PerUnitSalesPrice
                    WHERE ProductCode =  @ProductCode";
        }

        #endregion
    }


    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class GetInventoryResDTO
    {
        public long ProductCode { get; set; }
        public string EANCode { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string BatchDescription { get; set; }
        public string ExpiryDate { get; set; }
        public double MRP { get; set; }
        public double Stock { get; set; }
        public string StockUOM { get; set; }
        public double SalesPrice { get; set; }
        public double TaxRate { get; set; }
        public DateTime? LastModifiedOn { get; set; }
        public double SaleUnit { get; set; }
        public double PerUnitSalesPrice { get; set; }
        public string SizeDescription { get; set; }
        public double SafetyStockPercentage { get; set; }
        public string HSNCode { get; set; }
        public string BrandName { get; set; }
        public string DepartmentName { get; set; }
        public string DivisionName { get; set; }
        public string SeasonDescription { get; set; }
        public string SupplierName { get; set; }
        public string AlternateProductCodes { get; set; }
        public string ArticleNumber { get; set; }
        public string ProductCategoryName { get; set; }
    }





    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Customer
    {
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string AlternateCode { get; set; }
        public string TitleName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string MobileNumber { get; set; }
        public string EmailID { get; set; }
        public string UIN { get; set; }
        public string GSTIN { get; set; }
        public string CustomerAddressLine1 { get; set; }
        public string CustomerAddressLine2 { get; set; }
        public string CustomerAddressLine3 { get; set; }
        public string CustomerCityName { get; set; }
        public string CustomerStateName { get; set; }
        public string PinCode { get; set; }
        public string DeliveryAddressLine1 { get; set; }
        public string DeliveryAddressLine2 { get; set; }
        public string DeliveryAddressLine3 { get; set; }
        public string DeliveryCityName { get; set; }
        public string DeliveryStateName { get; set; }
        public string DeliveryPinCode { get; set; }
        public string DOBDay { get; set; }
        public string DOBMonth { get; set; }
        public string DOBYear { get; set; }
    }

    public class CustomerReqDTO
    {
        public Customer Customer { get; set; }
    }


    public class ProductCombinationListResDTO   
    { 
        public long? ProductCode { get; set; }
        public string ProductName { get; set; }
        public List<ProductImgReqDTO> productImgReqDTOs { get; set; }

        public double? MRP { get; set; }




        #region Query

        internal static string product_combinations_select()
        {
            return $@"select b.ProductCode , b.ProductName, b.MRP
                    from {Tbl.product_combinations}  as a
                    left join {Tbl.product} as b
                    on a.ProductCode = b.ProductCode
                    where combination_id in (SELECT value FROM STRING_SPLIT(@combination_id, ','))
                    and dose in (SELECT value FROM STRING_SPLIT(@dose, ','))
                    group by b.ProductCode , b.ProductName, b.MRP";


        }

        #endregion 


    }

}
