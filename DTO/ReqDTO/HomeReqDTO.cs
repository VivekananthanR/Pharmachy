using chc_pharma_API.Common;
using Microsoft.VisualBasic;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class HomeReqDTO
    {
    }

    public class TokenValidationReqDTO
    {
        public long patient_id { get; set; }
        public long user_id { get; set; }
        public string phone_no { get; set; }
        public Guid gu_id { get; set; }
        public string token_type { get; set; }

        internal static string patients_select()
        {
            return $@"SELECT patient_id FROM {Tbl.patients} WHERE patient_id= @patient_id AND phone_no= @phone_no";
        }

        internal static string EMR_user_master_select()
        {
            return $@"SELECT user_id FROM {Tbl.EMR_user_master} WHERE user_id= @user_id AND phone_no= @phone_no;";
        }
    }

    public class CategoryReqDTO
    {
        public long category_id { get; set; }
        public Guid gu_id { get; set; }
        public string label_name { get; set; }
        public string img_name { get; set; }
        public string description { get; set; }
        public string routerLink { get; set; }
        public long priority { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }
        public List<SubCategoryTitleReqDTO> sub_title { get; set; }

        #region Query
        internal static string category_menu_insert(CategoryReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.category_menu} (label_name,description,routerLink,priority,created_datetime)
                            VALUES('{obj.label_name}','{obj.description}','{obj.routerLink}',{obj.priority},GETDATE());";
            return query;
        }
        internal static string category_menu_update(CategoryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.category_menu} 
                            SET label_name='{obj.label_name}',description='{obj.description}',routerLink='{obj.routerLink}',
                            priority={obj.priority}
                            WHERE category_id={obj.category_id};";
            return query;
        }

        internal static string category_menu_select()
        {
            string query = $@"SELECT category_id,gu_id,label_name,img_name,description,routerLink,priority,created_datetime,deleted_datetime,is_active 
                            FROM {Tbl.category_menu};";
            return query;
        }

        internal static string category_menu_delete(CategoryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.category_menu}
                                SET is_active={(obj.is_active ? 1 : 0)}
                                WHERE category_id={obj.category_id}";
            return query;
        }
        #endregion
    }

    public class UploadImgReqDTO
    {
        public long id { get; set; }
        public string gu_id { get; set; }
        public IFormFile img_file { get; set; }

        #region Query 

        internal static string category_insert()
        {
            string query = $@"UPDATE {Tbl.category_menu}
                            SET img_name= @File_path 
                            WHERE category_id= @Category_id;";
            return query;
        }

        internal static string subcategory_insert()
        {
            string query = $@"UPDATE {Tbl.sub_category}
                            SET img_name= @File_path 
                            WHERE sub_category_id= @Sub_category_id;";
            return query;
        }

        internal static string doctors_specialty_type_insert()
        {
            string query = $@"UPDATE {Tbl.doctors_specialty_type}
                            SET img_name= @File_path 
                            WHERE specialty_type_id= @Specialty_type_id;";
            return query;
        }



        #endregion
    }
    public class SubCategoryTitleReqDTO
    {
        public long sub_category_title_id { get; set; }
        public long category_id { get; set; }
        public Guid gu_id { get; set; }
        public string img_name { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string routerLink { get; set; }
        public long priority { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }
        public List<SubCategoryReqDTO> sub_category { get; set; }



        #region Query
        internal static string sub_category_title_insert(SubCategoryTitleReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.sub_category_title} (category_id,title,description,routerLink,priority,created_datetime)
                            VALUES({obj.category_id},'{obj.title}','{obj.description}','{obj.routerLink}',{obj.priority},GETDATE());";
            return query;
        }

        internal static string sub_category_title_update(SubCategoryTitleReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.sub_category_title} 
                            SET category_id={obj.category_id},title='{obj.title}',description='{obj.description}',routerLink='{obj.routerLink}',
                            priority={obj.priority}
                            WHERE sub_category_title_id={obj.sub_category_title_id};";
            return query;
        }

        internal static string sub_category_title_select(long category_id)
        {
            string query = $@"SELECT sub_category_title_id,category_id,img_name,title,description,routerLink,gu_id,priority,created_datetime,deleted_datetime,is_active 
                            FROM {Tbl.sub_category_title} 
                            WHERE category_id={category_id};";
            return query;
        }

        internal static string sub_category_title_delete(SubCategoryTitleReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.sub_category_title} 
                            SET is_active={obj.is_active},deleted_datetime=GETDATE()
                            WHERE category_id={obj.category_id} AND sub_category_title_id={obj.sub_category_title_id};";
            return query;
        }
        #endregion
    }

    public class SubCategoryReqDTO
    {
        public long sub_category_id { get; set; }
        public long sub_category_title_id { get; set; }
        public long? main_sub_category_id { get; set; }
        public Guid gu_id { get; set; }
        public string label_name { get; set; }
        public string img_name { get; set; }
        public string description { get; set; }
        public string routerLink { get; set; }
        public long priority { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }
        public List<SubCategoryReqDTO> subCategoryList {  get; set; }

        #region Query 
        internal static string sub_category_insert()
        {
            string query = $@"INSERT INTO {Tbl.sub_category} (sub_category_title_id,main_sub_category_id, label_name,description,routerLink,priority,created_datetime)
                                VALUES(@sub_category_title_id,@main_sub_category_id,@label_name,@description,@routerLink,@priority,GETDATE());";
            return query;
        }
        internal static string sub_category_update()
        {
            string query = $@"UPDATE {Tbl.sub_category} 
                            SET sub_category_title_id=@sub_category_title_id, main_sub_category_id=@main_sub_category_id, label_name=@label_name,description=@description,
                            routerLink=@routerLink,priority=@priority
                            WHERE sub_category_id=@sub_category_id;";
            return query;
        }

        internal static string sub_category_select(long sub_category_title_id)
        {
            string query = $@"SELECT sub_category_id,sub_category_title_id,main_sub_category_id,label_name,img_name,description,gu_id,routerLink,priority,created_datetime,deleted_datetime,is_active 
                                FROM {Tbl.sub_category} 
                                WHERE sub_category_title_id={sub_category_title_id} AND main_sub_category_id is null ;";
            return query;
        }
         internal static string sub_category_select(long sub_category_title_id,long main_sub_category_id)
        {
            string query = $@"SELECT sub_category_id,sub_category_title_id,main_sub_category_id,label_name,img_name,description,gu_id,routerLink,priority,created_datetime,deleted_datetime,is_active 
                                FROM {Tbl.sub_category} 
                                WHERE main_sub_category_id = {main_sub_category_id};";
            return query;
        }

        internal static string sub_category_delete(SubCategoryReqDTO obj)
        {
            string query = $@"UPDATE tbl_sub_category
                            SET is_active={(obj.is_active ? 1 : 0)}, deleted_datetime=GETDATE()
                            WHERE sub_category_title_id={obj.sub_category_title_id} AND sub_category_id={obj.sub_category_id};";
            return query;
        }

        #endregion
    }


    public class GetProductListReqDTO
    {
        public long ProductId { get; set; }
        public long ProductCode { get; set; }
        public string ProductName { get; set; }
        public long category_id { get; set; }
        public long sub_category_id { get; set; }
        public double SalesPriceMin { get; set; }
        public double SalesPriceMax { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }

        #region query
        internal static string product_select(GetProductListReqDTO obj)
        {
            string condition = $@" (@ProductId = 0 OR ProductId = @ProductId)
                                AND (@ProductCode = 0 OR ProductCode = @ProductCode)
                                AND (@ProductName IS NULL OR ProductName LIKE '%'+@ProductName+'%')
                                AND (@category_id = 0 OR category_id = @category_id)
                                AND (@sub_category_id = 0 OR sub_category_id = @sub_category_id)
                                AND (@SalesPriceMin = 0 OR @SalesPriceMax = 0 OR (SalesPrice BETWEEN @SalesPriceMin AND @SalesPriceMax))";

            string query = $@"SELECT COUNT(1)  as totalRecord 
                FROM {Tbl.product} 
                WHERE {condition};
SELECT ProductId, ProductCode, ProductName, ProductFullName, AlternateProductCode, UnitDescription, EANCode, SeasonCode, SeasonDescription, ColorCode, ColorName, 
SizeCode, SizeDescription, ToonLabelCode, ToonLabelDescription, ManufacturerCode, ManufacturerName, ManufacturerCountryCode, ManufacturerCountryName,
DepartmentCode, DepartmentName, DeptAltCode, DeptShortName, ClassCode, ClassName, category_id, ClassShortName, SubClassCode, SubClassName, sub_category_id, 
SubClassShortName, BrandCode, BrandName, AlternateBrandCode, BrandShortName, ArticleCode, ArticleDescription, ArticleNumber, HSNCode, HSNDescription, 
EffectiveTaxPercentage, CentralSalesTax, LocalSalesTax, TaxDescription, SalesPrice, MRP, ActiveStatus, CreatedOn, ModifiedOn, TaxCategoryCode, WebActiveStatus,
SaleUnit, PurchaseUnit, ScheduleCode, ScheduleTypeCode, ScheduleTypeDescription, CombinationCode, CombinationName, PackageInformation, HasMultipleUnits, 
PriceUOMCode, PriceUOMDescription, StockUOMCode, UOMDescription, WebSalesPrice, WebMRP, ProtectedProduct, DefaultDiscountPercentage 
FROM {Tbl.product}
WHERE {condition}
ORDER BY {obj.sortColumn} {obj.orderBy}";
            
            return query += (obj.pageSize == 0)?"":" OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY"+";";

        }


        internal static string product_select()
        {
            string condition = $@" (@ProductId = 0 OR ProductId = @ProductId)
                                AND (@ProductCode = 0 OR ProductCode = @ProductCode)";

            return $@"SELECT ProductId, ProductCode, ProductName, ProductFullName, AlternateProductCode, UnitDescription, EANCode, SeasonCode, SeasonDescription, ColorCode, ColorName, 
SizeCode, SizeDescription, ToonLabelCode, ToonLabelDescription, ManufacturerCode, ManufacturerName, ManufacturerCountryCode, ManufacturerCountryName,
DepartmentCode, DepartmentName, DeptAltCode, DeptShortName, ClassCode, ClassName, category_id, ClassShortName, SubClassCode, SubClassName, sub_category_id, 
SubClassShortName, BrandCode, BrandName, AlternateBrandCode, BrandShortName, ArticleCode, ArticleDescription, ArticleNumber, HSNCode, HSNDescription, 
EffectiveTaxPercentage, CentralSalesTax, LocalSalesTax, TaxDescription, SalesPrice, MRP, ActiveStatus, CreatedOn, ModifiedOn, TaxCategoryCode, WebActiveStatus,
SaleUnit, PurchaseUnit, ScheduleCode, ScheduleTypeCode, ScheduleTypeDescription, CombinationCode, CombinationName, PackageInformation, HasMultipleUnits, 
PriceUOMCode, PriceUOMDescription, StockUOMCode, UOMDescription, WebSalesPrice, WebMRP, ProtectedProduct, DefaultDiscountPercentage 
FROM {Tbl.product}
WHERE {condition};";
        }

        #endregion

    }

    public class ProductImgReqDTO
    {
        public long product_img_id { get; set; }
        public IFormFile? img_file { get; set; }
        public long ProductCode { get; set; }
        public string img_name { get; set; }
        public int? priority { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        #region query
        internal static string product_img_insert()
        {
            return $@"INSERT INTO {Tbl.product_img}
(ProductCode, priority)
VALUES(@ProductCode, @priority);";
        }

        internal static string IMG_product_img_update()
        {
            return $@"UPDATE {Tbl.product_img}
SET img_name=@img_name
WHERE product_img_id=@product_img_id;";
        }


        internal static string product_img_select()
        {
            string condition = $@" WHERE (@product_img_id =0 OR product_img_id = @product_img_id)
                                AND (ProductCode = 0 OR ProductCode = @ProductCode)";

            string query = $@"SELECT product_img_id, ProductCode, img_name, priority, created_datetime, deleted_datetime, is_active 
                                FROM {Tbl.product_img + condition}";
            return query;
        }



        #endregion



    }

    public class AddandUpdateSettingsReqDTO
    {
        public int setting_legal_id { get; set; }
        public string legal_label { get; set; }
        public string description { get; set; }
        public int priority { get; set; }
        public DateTime created_datetime { get; set; }
        public DateTime modified_datetime { get; set; }
        public bool is_active { get; set; }

        #region Query
        internal static string settings_legal_insert()
        {
            string query = $@"INSERT INTO {Tbl.settings_legal} (legal_label,description,priority)
                            VALUES(@LegalLabel, @Description, @Priority);";
            return query;
        }

        internal static string settings_legal_update(AddandUpdateSettingsReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.settings_legal} 
                            SET legal_label=@LegalLabel,description=@Description,priority=@Priority,modified_datetime=GETDATE()
                            WHERE setting_legal_id=@SettingLegalId;";
            return query;
        }

        internal static string settings_legal_select()
        {
            string query = $@"SELECT setting_legal_id,legal_label,description,priority,created_datetime,modified_datetime,is_active 
                            FROM {Tbl.settings_legal};";
            return query;
        }

        internal static string settings_legal_delete(AddandUpdateSettingsReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.settings_legal}
                            SET is_active={(obj.is_active ? 1 : 0)}
                            WHERE setting_legal_id={obj.setting_legal_id};";
            return query;
        }

        #endregion
    }

    public class EMR_AppointmentDetailsReqDTO
    {
        public long appointment_id { get; set; }
        public long patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }

        #region Query

        internal static string EMR_book_appointment_select(EMR_AppointmentDetailsReqDTO obj)
        {
            string condition = $@" (@patient_id = 0 OR a.patient_id = @patient_id)
                                AND (@patient_name IS NULL OR patient_name LIKE '%'+@patient_name+'%')
                                AND (@phone_no IS NULL OR phone_no LIKE '%'+@phone_no+'%')
                                AND (@appointment_id = 0 OR a.appointment_id = @appointment_id)
                                ADD a.is_active = 1";

            return $@"SELECT COUNT(1)  as totalRecord 
                FROM tbl_book_appointment AS a
                LEFT JOIN tbl_patients AS P
                ON a.patient_id = p.patient_id
                WHERE {condition};
SELECT appointment_id, a.patient_id as patient_id, specialty_type_id, doctors_id, patient_remarks, payment_remarks, previous_appointment_id,
                        next_date, later_pay, consult_fees, fees, payed_amount, mode_id, 
a.injection_fee, a.only_antibiotic_or_single_IV_fee, a.iv_injection_fee, a.blood_pressure_fee, a.blood_sugar_fee, a.dr_home_consultation_fee, 
a.diet_consultation_fee, a.dressing_fee, a.ecg_fee, a.nebuliser_fee, a.pathology_fee, a.physiotheraphy_consultation_id, a.physiotheraphy_consultation_fee, 
a.sutures_charges_id, a.sutures_charges_fee, a.total_amount, a.balance_amount, a.appointment_date, a.appointment_time,
                        gu_id, patient_name, profile_img, phone_no, email_id, gender, date_of_birth, age, address, country_id,
                        state_id, city_id, pincode,a.is_active as is_active
                        FROM {Tbl.EMR_book_appointment} AS a
                        LEFT JOIN {Tbl.EMR_patients} AS P
                        ON a.patient_id=p.patient_id
                        WHERE {condition} 
                        ORDER BY {obj.sortColumn} {obj.orderBy}
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }



        #endregion

    }



}
