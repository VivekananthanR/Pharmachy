using chc_pharma_API.Common;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using FirebaseAdmin.Messaging;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

        public string sale_eligible { get; set; }

        public long? uom_id { get; set;}
        public string uom_name { get; set; }
        public long? sale_unit_id { get; set; }
        public string sale_unit_name { get; set; }
        public string unit_short_name { get; set; }
        public long? dosage_id { get; set; }
        public string dosage_name { get; set; }
        public long? manufacturer_id { get; set; }
        public string manufacturer_name { get; set; }
        public string combination { get; set; }
        //public long? product_review_id { get; set; }
        //public long product_ratings { get; set; }

        public double? avg_rating { get; set; }
        public int review_count { get; set; }

        public List<ProductImgReqDTO> productImgReqDTOs { get; set; }
        //public List<ProductCombinationListResDTO> ProductCombinationListResDTO { get; set; }
        public List<VariantsResDTO> variantsResDTOs { get; set; }      
        public List<RelatedProductListResDTO> RelatedProductListResDTOs { get; set; }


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

    public class ProductCombinationListResDTO
    {

        public long? ProductCode { get; set; }
        public string ProductName { get; set; }
        public long? product_combination_id { get; set; }
        public string dose { get; set; }
        public long? combination_id { get; set; }
        public string combination_name { get; set; }

        #region Query

        internal static string product_combinations_select()
        {
            return $@" SELECT DISTINCT
                        p.ProductCode,
                        p.ProductName,
                        pc.product_combination_id,
                        pc.dose,
                        pc.combination_id,
                        c.combination_name
                    FROM {Tbl.product} p
                    INNER JOIN {Tbl.product_combinations} pc
                        ON pc.ProductCode = p.ProductCode
                    INNER JOIN {Tbl.combination} c
                        ON c.combination_id = pc.combination_id
                    WHERE p.is_active = 1
                      AND pc.is_active = 1
                      AND p.ProductCode = @ProductCode
                      AND pc.combination_id IN (
                            SELECT CAST(value AS BIGINT)
                            FROM STRING_SPLIT(@combination_id, ','))
                      AND pc.dose IN (
                            SELECT value
                            FROM STRING_SPLIT(@dose, ','))";
        }
        #endregion
    }

    public class VariantsResDTO
    {
        public long? ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ManufacturerName { get; set; }
        public double? MRP { get; set; }
        public double? SalesPrice { get; set; }

        //public long? product_combination_id { get; set; }
        public string dose { get; set; }
        public long? combination_id { get; set; }
        public string combination_name { get; set; }

        public List<ProductImgReqDTO> productImgReqDTOs { get; set; }


        #region Query

        internal static string variants_select()
        {
            return $@"
                    ;WITH base_set AS (
                        SELECT pc.combination_id, pc.dose
                        FROM {Tbl.product_combinations} pc
                        WHERE pc.ProductCode = @ProductCode
                          AND pc.is_active = 1
                    ),
                    base_cnt AS (
                        SELECT COUNT(1) AS cnt FROM base_set
                    ),
                    candidate_products AS (
                        SELECT pc.ProductCode
                        FROM {Tbl.product_combinations} pc
                        WHERE pc.is_active = 1
                          AND pc.ProductCode <> @ProductCode
                        GROUP BY pc.ProductCode
                        HAVING COUNT(1) = (SELECT cnt FROM base_cnt)

                           AND NOT EXISTS (
                                (SELECT combination_id, dose FROM base_set)
                                EXCEPT
                                (SELECT combination_id, dose
                                 FROM {Tbl.product_combinations}
                                 WHERE ProductCode = pc.ProductCode AND is_active = 1)
                           )

                           AND NOT EXISTS (
                                (SELECT combination_id, dose
                                 FROM {Tbl.product_combinations}
                                 WHERE ProductCode = pc.ProductCode AND is_active = 1)
                                EXCEPT
                                (SELECT combination_id, dose FROM base_set)
                           )
                    )

                    SELECT
                        b.ProductCode,
                        b.ProductName,
                        b.ManufacturerName,
                        b.MRP,
                        b.SalesPrice,

                        pc.dose,
                        pc.combination_id,
                        c.combination_name

                        -- If you add property in DTO, you can also return full combination string:
                        -- , comb.combination AS combination

                    FROM candidate_products cp
                    INNER JOIN {Tbl.product} b
                        ON b.ProductCode = cp.ProductCode
                       AND b.is_active = 1

                    INNER JOIN {Tbl.product_combinations} pc
                        ON pc.ProductCode = b.ProductCode
                       AND pc.is_active = 1

                    LEFT JOIN {Tbl.combination} c
                        ON c.combination_id = pc.combination_id

                    -- Optional: full string per product
                    -- OUTER APPLY (
                    --     SELECT STRING_AGG(CONCAT(c2.combination_name, ' (', pc2.dose, ')'), ' + ') AS combination
                    --     FROM {Tbl.product_combinations} pc2
                    --     LEFT JOIN {Tbl.combination} c2 ON c2.combination_id = pc2.combination_id
                    --     WHERE pc2.ProductCode = b.ProductCode
                    --       AND pc2.is_active = 1
                    -- ) comb

                    ORDER BY b.ProductName, pc.combination_id, pc.dose;";
        }



        //internal static string variants_select()
        //{
        //    return $@"
        //            SELECT DISTINCT
        //                a.combination_id,
        //                a.dose,
        //                b.ProductCode,
        //                b.ProductName,
        //                b.ManufacturerName,
        //                b.MRP,
        //                b.SalesPrice,
        //                c.combination_name
        //            FROM {Tbl.product_combinations} a

        //            INNER JOIN {Tbl.product} b
        //                ON a.ProductCode = b.ProductCode
        //               AND b.is_active = 1

        //            LEFT JOIN {Tbl.combination} c
        //                ON a.combination_id = c.combination_id

        //            WHERE a.ProductCode <> @ProductCode

        //              AND EXISTS (
        //                  SELECT 1
        //                  FROM {Tbl.product_combinations} base
        //                  WHERE base.ProductCode = @ProductCode
        //                    AND base.combination_id = a.combination_id
        //                    AND base.dose = a.dose
        //              );";
        //}


        #endregion 
    }


    public class RelatedProductListResDTO
    {
        public long? ProductCode { get; set; }      
        public string ProductName { get; set; }
        public string ManufacturerName { get; set; }
        public double? SalesPrice { get; set; }
        public double? MRP { get; set; }
        public string combination_id { get; set; }
        public string combination_name { get; set; }
        public string sale_eligible { get; set; }
        public List<ProductImgReqDTO> productImgReqDTOs { get; set; }



        #region Query

        internal static string related_products_select()
        {
            return $@" WITH SelectedComb AS (
                        SELECT combination_id
                        FROM {Tbl.product_combinations}
                        WHERE ProductCode = @ProductCode
                    ),
                    SelectedCombCount AS (
                        SELECT COUNT(*) AS total_count
                        FROM SelectedComb
                    ),
                    ProductMatchComb AS (
                        SELECT pc.ProductCode
                        FROM {Tbl.product_combinations} pc
                        INNER JOIN SelectedComb sc
                            ON pc.combination_id = sc.combination_id
                        GROUP BY pc.ProductCode
                        HAVING 
                            COUNT(pc.combination_id) = (SELECT total_count FROM SelectedCombCount)
                            AND (
                                SELECT COUNT(*) 
                                FROM {Tbl.product_combinations} 
                                WHERE ProductCode = pc.ProductCode
                            ) = (SELECT total_count FROM SelectedCombCount)
                    )
                    SELECT TOP 15
                        b.ProductCode,
                        b.ProductName,
                        b.ManufacturerName,
                        b.SalesPrice,
                        b.MRP,
                        b.sale_eligible,
                        c.img_name,
                        STRING_AGG(CAST(pc2.combination_id AS VARCHAR), ',') AS combination_id,
                        STRING_AGG(cb.combination_name, ',') AS combination_name
                    FROM {Tbl.product} b
                    INNER JOIN ProductMatchComb pmc
                        ON b.ProductCode = pmc.ProductCode
                    LEFT JOIN {Tbl.product_img} c
                        ON b.ProductCode = c.ProductCode
                        AND c.priority = 1
                    LEFT JOIN {Tbl.product_combinations} pc2
                        ON b.ProductCode = pc2.ProductCode
                    LEFT JOIN {Tbl.combination} cb
                        ON pc2.combination_id = cb.combination_id
                    WHERE b.is_active = 1
                        AND b.ProductCode <> @ProductCode
                    GROUP BY
                        b.ProductCode,
                        b.ProductName,
                        b.ManufacturerName,
                        b.SalesPrice,
                        b.sale_eligible,
                        b.MRP,
                        c.img_name
                    ORDER BY b.ProductCode DESC;
            ";
        }
        #endregion
    }
    //recently viewed product req and res

    public class RecentlyViewedReqDTO
    {
        public long ProductCode { get; set; }

    }



    public class RecentlyViewedProductResDTO
    {
        public long? ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ManufacturerName { get; set; }
        public double? SalesPrice { get; set; }
        public string sale_eligible { get; set; }
        public double? MRP { get; set; }
        public string img_name { get; set; }

        #region Query

        internal static string RecentlyViewedProducts()
        {
            return $@" SELECT TOP 15
                            p.ProductCode,
                            p.ProductName,
                            p.ManufacturerName,
                            p.SalesPrice,
                            p.sale_eligible,
                            p.MRP,
                            img.img_name
                        FROM { Tbl.recently_view_product} rv
                        INNER JOIN { Tbl.product} p
                            ON p.ProductCode = rv.ProductCode
                        LEFT JOIN { Tbl.product_img} img
                            ON img.ProductCode = p.ProductCode
                           AND img.priority = 1
                        WHERE rv.patient_id = @patient_id
                          AND rv.is_active = 1
                          AND p.is_active = 1
                          AND (@ProductCode IS NULL OR rv.ProductCode <> @ProductCode)
                        ORDER BY rv.viewed_datetime DESC";

        }

        #endregion
    }

    //Again Buy It Order Products

    public class BuyItAgainProductResDTO
    {
        public long ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ManufacturerName { get; set; }
        public double SalesPrice { get; set; }
        public double MRP { get; set; }
        public string img_name { get; set; }
        public string sale_eligible { get; set; }
        internal static string buy_it_again_select()
        {
            return $@"
        SELECT TOP 15
            p.ProductCode,
            p.ProductName,
            p.ManufacturerName,
            p.SalesPrice,
            p.sale_eligible,
            p.MRP,
            img.img_name,
            MAX(o.order_datetime) AS last_order_date
        FROM {Tbl.orders} o
        INNER JOIN {Tbl.order_items} oi
            ON o.order_id = oi.order_id
        INNER JOIN {Tbl.product} p
            ON oi.ProductCode = p.ProductCode
        LEFT JOIN {Tbl.product_img} img
            ON img.ProductCode = p.ProductCode
            AND img.priority = 1
            AND img.is_active = 1
        WHERE o.patient_id = @patient_id
           AND o.order_status IN ('DELIVERED', 'COMPLETED')
          AND p.is_active = 1
        GROUP BY
            p.ProductCode,
            p.ProductName,
            p.ManufacturerName,
            p.SalesPrice,
            p.sale_eligible,
            p.MRP,
            img.img_name
        ORDER BY last_order_date DESC";
        }
        //WHERE o.patient_id = @patient_id AND o.order_status IN ('DELIVERED', 'COMPLETED')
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


    

    
}
