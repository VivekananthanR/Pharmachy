using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class HomeReqDTO
    {

    }

    public class TokenValidationReqDTO
    {
        public long patient_id { get; set; }
        public long user_id { get; set; }
        public long emp_id { get; set; }
        public string phone_no { get; set; }
        public Guid gu_id { get; set; }
        public string token_type { get; set; }

        internal static string patients_select()
        {
            return $@"SELECT patient_id FROM {Tbl.patients} WHERE patient_id= @patient_id AND phone_no= @phone_no AND is_active = 1;";
        }

        internal static string EMR_user_master_select()
        {
            return $@"SELECT user_id FROM {Tbl.EMR_user_master} WHERE user_id= @user_id AND phone_no= @phone_no AND is_active = 1;";
        }

        internal static string employee_master_select()
        {
            return $@"SELECT emp_code
                    FROM {Tbl.employee_master}
                    WHERE emp_id = @emp_id 
                    AND phone_no = @phone_no 
                    AND is_active = 1";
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
                            FROM {Tbl.category_menu} where is_active = 1;";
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

        internal static string doctors_insert()
        {
            return $@"UPDATE {Tbl.doctors}
                    SET img_name = @File_path
                    WHERE gu_id = @gu_id;";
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
                            WHERE category_id={category_id} and is_active =1;";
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

    public class Get_Sub_Category_MasterReqDTO
    {
        public List<long> sub_category_id { get; set; }
    }

    // DTOs/SidebarFilterDTO.cs
    public class SidebarFilterReqDTO
    {
        public long sub_category_title_id { get; set; }

        public List<long>? main_sub_category_id_list { get; set; }
        public List<long>? sub_category_id_list { get; set; }
        public List<long>? dosage_id_list { get; set; }
        public List<string>? manufacturerName_list { get; set; }

        public string? main_sub_category_id { get; set; }
        public string? sub_category_id { get; set; }
        public string? dosage_id { get; set; }
        public string? manufacturerName { get; set; }

        public decimal? min_price { get; set; }
        public decimal? max_price { get; set; }
    }

    public class SubCategoryFilterDTO
    {
        public long sub_category_id { get; set; }
        public long? main_sub_category_id { get; set; }
        public string label_name { get; set; }
        public long product_count { get; set; }
        public bool is_selected { get; set; }
    }

    public class MainCategoryFilterDTO
    {
        public long sub_category_id { get; set; }
        public string label_name { get; set; }
        public long product_count { get; set; }
        public bool is_selected { get; set; }
        public List<SubCategoryFilterDTO> sub_categories { get; set; } = new();
    }
    public class SidebarFilterResDTO
    {
        public SidebarCategoryTitleDTO category { get; set; }
        public List<SidebarDosageDTO> dosages { get; set; } = new();
        public List<SidebarBrandDTO> brands { get; set; } = new();
    }

    public class SidebarCategoryTitleDTO
    {
        public long sub_category_title_id { get; set; }
        public long product_count { get; set; }
        public List<MainCategoryFilterDTO> main_categories { get; set; }


        // Title Total Count - Only affected by main_category filter
        internal static string TitleTotalProducts()
        {
            return $@"
                    SELECT ISNULL(COUNT(DISTINCT p.ProductCode), 0) AS product_count
                    FROM {Tbl.product} p
                    WHERE p.is_active = 1 and p.productName is not null
                      AND p.product_approve_status = 'Product live'
                      AND EXISTS (
                            SELECT 1 
                            FROM {Tbl.product_img} img
                            WHERE img.ProductCode = p.ProductCode
                      )
                      AND EXISTS (
                            SELECT 1
                            FROM {Tbl.product_sub_category} psc
                            INNER JOIN {Tbl.sub_category} s
                                ON s.sub_category_id = psc.sub_category_id
                               AND s.is_active = 1
                            WHERE psc.ProductCode = p.ProductCode
                              AND psc.is_active = 1
                              AND (
                                    s.sub_category_title_id = @sub_category_title_id
                                    OR s.main_sub_category_id IN (
                                        SELECT sc.sub_category_id
                                        FROM {Tbl.sub_category} sc
                                        WHERE sc.sub_category_title_id = @sub_category_title_id
                                          AND sc.main_sub_category_id IS NULL
                                          AND sc.is_active = 1
                                    )
                              )
                      );";
        }

        // Main Categories with Count - Affected by sub_category, dosage, manufacturer filters
        internal static string MainCategoriesWithCount()
        {
            return $@"
                    SELECT
                        main.sub_category_id,
                        main.label_name,
                        COUNT(DISTINCT p.ProductCode) AS product_count,
                        CASE 
                            WHEN @main_sub_category_id IS NOT NULL
                                 AND main.sub_category_id IN (SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@main_sub_category_id, ','))
                            THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT)
                        END AS is_selected
                    FROM {Tbl.sub_category} main
                    INNER JOIN (
                        -- Products mapped DIRECTLY to main
                        SELECT psc.ProductCode, psc.sub_category_id AS cat_id
                        FROM {Tbl.product_sub_category} psc
                        WHERE psc.is_active = 1

                        UNION

                        -- Products mapped via child (roll up to main)
                        SELECT psc.ProductCode, child.main_sub_category_id
                        FROM {Tbl.sub_category} child 
                        INNER JOIN {Tbl.product_sub_category} psc 
                            ON psc.sub_category_id = child.sub_category_id 
                           AND psc.is_active = 1
                        WHERE child.is_active = 1 
                          AND child.main_sub_category_id IS NOT NULL
                    ) combined ON combined.cat_id = main.sub_category_id
                    INNER JOIN {Tbl.product} p ON p.ProductCode = combined.ProductCode AND p.is_active = 1 and p.product_approve_status = 'Product live'
                    WHERE main.is_active = 1
                      AND main.main_sub_category_id IS NULL
                      AND main.sub_category_title_id = @sub_category_title_id
                      AND (@dosage_id IS NULL OR p.dosage_id IN (
                              SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@dosage_id, ',')))
                      AND (@min_price IS NULL OR p.SalesPrice >= @min_price)
                      AND (@max_price IS NULL OR p.SalesPrice <= @max_price)
                    GROUP BY main.sub_category_id, main.label_name
                    HAVING COUNT(DISTINCT p.ProductCode) > 0
                    ORDER BY main.label_name;";
        }


        // Sub Categories with Count - Affected by main, dosage, manufacturer filters
        internal static string SubCategoriesWithCount()
        {
            return $@"
                WITH base_products AS (
                    SELECT DISTINCT
                        p.ProductCode,
                        combined.child_id,
                        combined.main_id,
                        p.dosage_id,
                        p.ManufacturerName
                    FROM (
                        -- Products mapped to a CHILD category only
                        SELECT 
                            psc.ProductCode, 
                            child.sub_category_id AS child_id, 
                            child.main_sub_category_id AS main_id
                        FROM {Tbl.product_sub_category} psc
                        INNER JOIN {Tbl.sub_category} child
                            ON child.sub_category_id = psc.sub_category_id
                           AND child.is_active = 1
                           AND child.main_sub_category_id IS NOT NULL
                        WHERE psc.is_active = 1
                    ) combined
                    INNER JOIN {Tbl.sub_category} main
                        ON main.sub_category_id = combined.main_id
                       AND main.main_sub_category_id IS NULL
                       AND main.is_active = 1
                    INNER JOIN {Tbl.product} p
                        ON p.ProductCode = combined.ProductCode AND p.is_active = 1 and p.product_approve_status = 'Product live'
                    WHERE main.sub_category_title_id = @sub_category_title_id
                      AND (@main_sub_category_id IS NULL OR main.sub_category_id IN (
                              SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@main_sub_category_id, ',')
                              WHERE TRY_CAST(value AS BIGINT) IS NOT NULL))
                      AND (@dosage_id IS NULL OR p.dosage_id IN (
                              SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@dosage_id, ',')
                              WHERE TRY_CAST(value AS BIGINT) IS NOT NULL))
                      AND (@manufacturerName IS NULL OR
                           UPPER(LTRIM(RTRIM(p.ManufacturerName))) IN (
                               SELECT UPPER(LTRIM(RTRIM(value))) FROM STRING_SPLIT(@manufacturerName, '|')))
                      AND (@min_price IS NULL OR p.SalesPrice >= @min_price)
                      AND (@max_price IS NULL OR p.SalesPrice <= @max_price)
                )
                SELECT
                    child.sub_category_id,
                    child.main_sub_category_id,
                    child.label_name,
                    COUNT(DISTINCT bp.ProductCode) AS product_count
                FROM {Tbl.sub_category} child
                LEFT JOIN base_products bp ON bp.child_id = child.sub_category_id
                WHERE child.is_active = 1
                  AND child.main_sub_category_id IS NOT NULL
                  AND (@main_sub_category_id IS NULL OR child.main_sub_category_id IN (
                          SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@main_sub_category_id, ',')
                          WHERE TRY_CAST(value AS BIGINT) IS NOT NULL))
                  AND (@sub_category_id IS NULL OR child.sub_category_id IN (
                                     SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@sub_category_id, ',')
                          WHERE TRY_CAST(value AS BIGINT) IS NOT NULL))
                GROUP BY child.sub_category_id, child.main_sub_category_id, child.label_name
                HAVING COUNT(DISTINCT bp.ProductCode) > 0
                ORDER BY child.label_name;";
        }
    }

    public class SidebarDosageDTO
    {
        public long dosage_id { get; set; }
        public string dosage_name { get; set; }
        public long product_count { get; set; }

        //Dosage with Count - Affected by main, sub, manufacturer filters
        internal static string DosageWithCount()
        {
            return $@"
                    WITH base_products AS (
                        SELECT DISTINCT
                            p.ProductCode,
                            p.dosage_id
                        FROM (
                            -- Products mapped DIRECTLY to a main category
                            SELECT psc.ProductCode, psc.sub_category_id AS main_id, NULL AS child_id
                            FROM {Tbl.product_sub_category} psc
                            INNER JOIN {Tbl.sub_category} main
                                ON main.sub_category_id = psc.sub_category_id
                               AND main.main_sub_category_id IS NULL
                               AND main.is_active = 1
                            WHERE psc.is_active = 1

                            UNION

                            -- Products mapped to a CHILD category (roll up to main)
                            SELECT psc.ProductCode, child.main_sub_category_id AS main_id, child.sub_category_id AS child_id
                            FROM {Tbl.product_sub_category} psc
                            INNER JOIN {Tbl.sub_category} child
                                ON child.sub_category_id = psc.sub_category_id
                               AND child.is_active = 1
                               AND child.main_sub_category_id IS NOT NULL
                            WHERE psc.is_active = 1
                        ) combined
                        INNER JOIN {Tbl.sub_category} main
                            ON main.sub_category_id = combined.main_id
                           AND main.main_sub_category_id IS NULL
                           AND main.is_active = 1
                        INNER JOIN {Tbl.product} p
                            ON p.ProductCode = combined.ProductCode AND p.is_active = 1 and p.product_approve_status = 'Product live'
                        WHERE main.sub_category_title_id = @sub_category_title_id
                          AND (@main_sub_category_id IS NULL OR main.sub_category_id IN (
                                  SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@main_sub_category_id, ',')
                                  WHERE TRY_CAST(value AS BIGINT) IS NOT NULL))
                          -- ✅ direct-to-main products (child_id IS NULL) always pass sub filter
                          AND (
                                @sub_category_id IS NULL
                                OR combined.child_id IS NULL
                                OR combined.child_id IN (
                                    SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@sub_category_id, ',')
                                    WHERE TRY_CAST(value AS BIGINT) IS NOT NULL)
                              )
                          AND (@manufacturerName IS NULL OR
                               UPPER(LTRIM(RTRIM(p.ManufacturerName))) IN (
                                   SELECT UPPER(LTRIM(RTRIM(value))) FROM STRING_SPLIT(@manufacturerName, '|')))
                          AND (@min_price IS NULL OR p.SalesPrice >= @min_price)
                          AND (@max_price IS NULL OR p.SalesPrice <= @max_price)
                          -- ❌ SKIP dosage filter here
                    )
                    SELECT
                        d.dosage_id,
                        d.dosage_name,
                        COUNT(DISTINCT bp.ProductCode) AS product_count,
                        CASE
                            WHEN @dosage_id IS NOT NULL
                             AND d.dosage_id IN (
                                SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@dosage_id, ',')
                                WHERE TRY_CAST(value AS BIGINT) IS NOT NULL)
                            THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT)
                        END AS is_selected
                    FROM {Tbl.dosage} d
                    LEFT JOIN base_products bp ON bp.dosage_id = d.dosage_id
                    WHERE d.is_active = 1
                    GROUP BY d.dosage_id, d.dosage_name
                    HAVING COUNT(DISTINCT bp.ProductCode) > 0
                    ORDER BY d.dosage_name;";
        }
    }
    public class SidebarBrandDTO
    {
        public string manufacturerName { get; set; }
        public long product_count { get; set; }



        internal static string BrandsWithCount()
        {
            return $@"
                    WITH base_products AS (
                        SELECT DISTINCT
                            p.ProductCode,
                            UPPER(LTRIM(RTRIM(p.ManufacturerName))) AS manufacturer_name_norm
                        FROM (
                            -- Products mapped DIRECTLY to a main category
                            SELECT psc.ProductCode, psc.sub_category_id AS main_id, NULL AS child_id
                            FROM {Tbl.product_sub_category} psc
                            INNER JOIN {Tbl.sub_category} main
                                ON main.sub_category_id = psc.sub_category_id
                               AND main.main_sub_category_id IS NULL
                               AND main.is_active = 1
                            WHERE psc.is_active = 1

                            UNION

                            -- Products mapped to a CHILD category (roll up to main)
                            SELECT psc.ProductCode, child.main_sub_category_id AS main_id, child.sub_category_id AS child_id
                            FROM {Tbl.product_sub_category} psc
                            INNER JOIN {Tbl.sub_category} child
                                ON child.sub_category_id = psc.sub_category_id
                               AND child.is_active = 1
                               AND child.main_sub_category_id IS NOT NULL
                            WHERE psc.is_active = 1
                        ) combined
                        INNER JOIN {Tbl.sub_category} main
                            ON main.sub_category_id = combined.main_id
                           AND main.main_sub_category_id IS NULL
                           AND main.is_active = 1
                        INNER JOIN {Tbl.product} p
                            ON p.ProductCode = combined.ProductCode AND p.is_active = 1 and p.product_approve_status = 'Product live'
                        WHERE main.sub_category_title_id = @sub_category_title_id
                          AND (@main_sub_category_id IS NULL OR main.sub_category_id IN (
                                  SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@main_sub_category_id, ',')
                                  WHERE TRY_CAST(value AS BIGINT) IS NOT NULL))
                          -- ✅ direct-to-main products (child_id IS NULL) always pass sub filter
                          AND (
                                @sub_category_id IS NULL
                                OR combined.child_id IS NULL
                                OR combined.child_id IN (
                                    SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@sub_category_id, ',')
                                    WHERE TRY_CAST(value AS BIGINT) IS NOT NULL)
                              )
                          AND (@dosage_id IS NULL OR p.dosage_id IN (
                                  SELECT TRY_CAST(value AS BIGINT) FROM STRING_SPLIT(@dosage_id, ',')
                                  WHERE TRY_CAST(value AS BIGINT) IS NOT NULL))
                          AND (@min_price IS NULL OR p.SalesPrice >= @min_price)
                          AND (@max_price IS NULL OR p.SalesPrice <= @max_price)
                          -- ❌ SKIP manufacturer filter here
                    )
                    SELECT
                        bp.manufacturer_name_norm AS manufacturerName,
                        COUNT(DISTINCT bp.ProductCode) AS product_count,
                        CASE
                            WHEN @manufacturerName IS NOT NULL
                             AND bp.manufacturer_name_norm IN (
                                SELECT UPPER(LTRIM(RTRIM(value))) FROM STRING_SPLIT(@manufacturerName, '|'))
                            THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT)
                        END AS is_selected
                    FROM base_products bp
                    WHERE bp.manufacturer_name_norm IS NOT NULL
                      AND bp.manufacturer_name_norm <> ''
                    GROUP BY bp.manufacturer_name_norm
                    HAVING COUNT(DISTINCT bp.ProductCode) > 0
                    ORDER BY bp.manufacturer_name_norm;";
        }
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
        public List<SubCategoryReqDTO> subCategoryList { get; set; }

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
        internal static string sub_category_select(long sub_category_title_id, long main_sub_category_id)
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


    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class SearchProductListResDTO : ProductList2ResDTO
    {
        //public int ProductCode { get; set; }
        //public string ProductFullName { get; set; }
        //public int category_id { get; set; }
        public string category_label_name { get; set; }
        public int sub_category_title_id { get; set; }
        public string sub_category_title { get; set; }
        //public int sub_category_id { get; set; }
        public string sub_category_label_name { get; set; }
        public int main_sub_category_id { get; set; }
        public string main_sub_category_label_name { get; set; }
    }


    public class GlobalSearchResDTO
    {
        public int id { get; set; }
        public string label { get; set; }
        public string value_type { get; set; }
        public string img_name { get; set; }
        public string routerLink { get; set; }
        public long? categoryId { get; set; }
        public long? mainCategoryId { get; set; }
        public string? mainCategoryName { get; set; }
        public long? subCategoryID { get; set; }
    }





    public class SearchProductListReqDTO
    {
        public long category_id { get; set; }
        public long sub_category_title_id { get; set; }
        public long main_sub_category_id { get; set; }
        public long sub_category_id { get; set; }
        public string label_name { get; set; }

        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }

        #region Query

        internal static string product_select(SearchProductListReqDTO obj)
        {
            string tables = $@" {Tbl.category_menu} AS A
                            INNER JOIN 
                                {Tbl.sub_category_title} AS B ON A.category_id = B.category_id
                            INNER JOIN 
                                {Tbl.sub_category} AS C ON B.sub_category_title_id = C.sub_category_title_id 
                                AND C.main_sub_category_id IS NULL
                            INNER JOIN 
                                {Tbl.sub_category} AS D ON C.sub_category_id = D.main_sub_category_id
                            INNER JOIN 
                                {Tbl.product_sub_category} AS E ON D.sub_category_id = E.sub_category_id
                            INNER JOIN 
                            {Tbl.product} AS F ON E.ProductCode = F.ProductCode";

            string condition = $@" (@category_id = 0 OR A.category_id = @category_id)
                          AND (@sub_category_title_id = 0 OR B.sub_category_title_id = @sub_category_title_id)
                          AND (@main_sub_category_id = 0 OR C.sub_category_id = @main_sub_category_id)
                          AND (@sub_category_id = 0 OR D.sub_category_id = @sub_category_id)
                          AND (
                                 (@label_name IS NULL OR A.label_name LIKE '%' + @label_name + '%') 
                              OR (@label_name IS NULL OR B.title LIKE '%' + @label_name + '%') 
                              OR (@label_name IS NULL OR C.label_name LIKE '%' + @label_name + '%')
                              OR (@label_name IS NULL OR D.label_name LIKE '%' + @label_name + '%')
                              OR (@label_name IS NULL OR F.ProductName LIKE '%' + @label_name + '%')
                              OR (@label_name IS NULL OR F.ManufacturerName LIKE '%' + @label_name + '%')
                           )
                          AND E.is_active = 1 
                          AND A.is_active = 1 
                          AND B.is_active = 1 
                          AND C.is_active = 1 
                          AND D.is_active = 1
                          AND F.is_active = 1";

            // Select count query
            string query = $@"SELECT COUNT(DISTINCT F.ProductCode) AS totalRecord 
                      FROM {tables} 
                      WHERE {condition};

                      -- Select product details with ROW_NUMBER() to remove duplicates
                      WITH RankedProducts AS (
                          SELECT 
                             F.ProductId,  F.ProductCode,  F.ProductName,  F.ProductFullName,  F.AlternateProductCode,  F.UnitDescription,  F.EANCode,  F.SeasonCode,  F.SeasonDescription,  F.ColorCode,  F.ColorName, 
                             F.SizeCode,  F.SizeDescription,  F.ToonLabelCode,  F.ToonLabelDescription,  F.ManufacturerCode,  F.ManufacturerName,  F.ManufacturerCountryCode,  F.ManufacturerCountryName,
                             F.DepartmentCode,  F.DepartmentName,  F.DeptAltCode,  F.DeptShortName,  F.ClassCode,  F.ClassName,    F.ClassShortName,  F.SubClassCode,  F.SubClassName, 
                             F.SubClassShortName,  F.BrandCode,  F.BrandName,  F.AlternateBrandCode,  F.BrandShortName,  F.ArticleCode,  F.ArticleDescription,  F.ArticleNumber,  F.HSNCode,  F.HSNDescription, 
                             F.EffectiveTaxPercentage,  F.CentralSalesTax,  F.LocalSalesTax,  F.TaxDescription,  F.SalesPrice,  F.MRP,  F.ActiveStatus,  F.CreatedOn,  F.ModifiedOn,  F.TaxCategoryCode,  F.WebActiveStatus,
                             F.SaleUnit,  F.PurchaseUnit,  F.ScheduleCode,  F.ScheduleTypeCode,  F.ScheduleTypeDescription,  F.CombinationCode,  F.CombinationName,  F.PackageInformation,  F.HasMultipleUnits, 
                             F.PriceUOMCode,  F.PriceUOMDescription,  F.StockUOMCode,  F.UOMDescription,  F.WebSalesPrice,  F.WebMRP,  F.ProtectedProduct,  F.DefaultDiscountPercentage,
                             F.LastModifiedOn, F.PerUnitSalesPrice,
                              A.category_id,
                              A.label_name AS category_label_name,
                              B.sub_category_title_id,
                              B.title AS sub_category_title,
                              C.sub_category_id AS sub_category_id,
                              C.label_name AS sub_category_label_name,
                              D.sub_category_id AS main_sub_category_id,
                              D.label_name AS main_sub_category_label_name,
                              ROW_NUMBER() OVER (PARTITION BY F.ProductCode ORDER BY D.sub_category_id) AS rn
                          FROM {tables}
                          WHERE {condition}
                      )
                      SELECT 
                          ProductId, ProductCode, ProductName, ProductFullName, AlternateProductCode, UnitDescription, EANCode, SeasonCode, SeasonDescription, ColorCode, ColorName, 
                            SizeCode, SizeDescription, ToonLabelCode, ToonLabelDescription, ManufacturerCode, ManufacturerName, ManufacturerCountryCode, ManufacturerCountryName,
                            DepartmentCode, DepartmentName, DeptAltCode, DeptShortName, ClassCode, ClassName, ClassShortName, SubClassCode, SubClassName, 
                            SubClassShortName, BrandCode, BrandName, AlternateBrandCode, BrandShortName, ArticleCode, ArticleDescription, ArticleNumber, HSNCode, HSNDescription, 
                            EffectiveTaxPercentage, CentralSalesTax, LocalSalesTax, TaxDescription, SalesPrice, MRP, ActiveStatus, CreatedOn, ModifiedOn, TaxCategoryCode, WebActiveStatus,
                            SaleUnit, PurchaseUnit, ScheduleCode, ScheduleTypeCode, ScheduleTypeDescription, CombinationCode, CombinationName, PackageInformation, HasMultipleUnits, 
                            PriceUOMCode, PriceUOMDescription, StockUOMCode, UOMDescription, WebSalesPrice, WebMRP, ProtectedProduct, DefaultDiscountPercentage,
                          category_id,
                          category_label_name,
                          sub_category_title_id,
                          sub_category_title,
                          sub_category_id,
                          sub_category_label_name,
                          main_sub_category_id,
                          main_sub_category_label_name
                      FROM RankedProducts
                      WHERE rn = 1
                      ORDER BY {obj.sortColumn} {obj.orderBy}";

            // Add pagination if needed
            if (obj.pageSize > 0)
            {
                query += " OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";
            }

            return query + ";";
        }


        #endregion

    }

    public class ProductFilterReqDTO
    {
        public long sub_category_title_id { get; set; }

        // UI sends these
        public List<long>? main_sub_category_id_list { get; set; }
        public List<long>? sub_category_id_list { get; set; }
        public List<long>? dosage_id_list { get; set; }
        public List<string>? manufacturer_names_list { get; set; }

        public string? search { get; set; }

        // SQL uses these (CSV)
        public string? main_sub_category_id { get; set; }
        public string? sub_category_id { get; set; }
        public string? dosage_id { get; set; }
        public string? manufacturer_names { get; set; }
        // Price Range
        public decimal? min_price { get; set; }
        public decimal? max_price { get; set; }

        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;

        public string? sortColumn { get; set; }
        public string? orderBy { get; set; }



        internal static string ProductListWithCount(ProductFilterReqDTO obj)
        {
            string tables = $@"
                        {Tbl.product} F
                        INNER JOIN (
                            SELECT DISTINCT ProductCode, sub_category_id
                            FROM {Tbl.product_sub_category}
                            WHERE is_active = 1
                        ) E ON E.ProductCode = F.ProductCode and f.product_approve_status = 'Product live'
                        INNER JOIN {Tbl.sub_category} SC
                            ON SC.sub_category_id = E.sub_category_id AND SC.is_active = 1
                        INNER JOIN {Tbl.sub_category} MAIN
                            ON MAIN.sub_category_id = COALESCE(SC.main_sub_category_id, SC.sub_category_id)
                           AND MAIN.main_sub_category_id IS NULL
                           AND MAIN.is_active = 1
                        INNER JOIN {Tbl.sub_category_title} B
                            ON B.sub_category_title_id = MAIN.sub_category_title_id AND B.is_active = 1
                        INNER JOIN {Tbl.category_menu} A
                            ON A.category_id = B.category_id AND A.is_active = 1 ";

            string condition = $@"
                        F.is_active = 1  and F.ProductName is not null 
                        AND B.sub_category_title_id = @sub_category_title_id

                        AND (
                            @search IS NULL OR @search = '' OR
                            F.ProductName LIKE '%' + @search + '%' OR
                            F.ProductFullName LIKE '%' + @search + '%' OR
                            F.ManufacturerName LIKE '%' + @search + '%' OR
                            CAST(F.ProductCode AS VARCHAR(50)) LIKE '%' + @search + '%'
                        )

                        AND (
                            @main_sub_category_id IS NULL OR MAIN.sub_category_id IN (
                                SELECT TRY_CAST(value AS BIGINT)
                                FROM STRING_SPLIT(@main_sub_category_id, ',')
                                WHERE TRY_CAST(value AS BIGINT) IS NOT NULL
                            )
                        )

                        AND (
                            @sub_category_id IS NULL OR SC.sub_category_id IN (
                                SELECT TRY_CAST(value AS BIGINT)
                                FROM STRING_SPLIT(@sub_category_id, ',')
                                WHERE TRY_CAST(value AS BIGINT) IS NOT NULL
                            )
                        )

                        AND (
                            @dosage_id IS NULL OR F.dosage_id IN (
                                SELECT TRY_CAST(value AS BIGINT)
                                FROM STRING_SPLIT(@dosage_id, ',')
                                WHERE TRY_CAST(value AS BIGINT) IS NOT NULL
                            )
                        )

                        AND (
                            @manufacturer_names IS NULL OR
                            UPPER(LTRIM(RTRIM(F.ManufacturerName))) IN (
                                SELECT UPPER(LTRIM(RTRIM(value)))
                                FROM STRING_SPLIT(@manufacturer_names, '|')
                            )
                        )
                    AND (
                          @min_price IS NULL OR F.SalesPrice >= @min_price
                        )
                    AND (
                          @max_price IS NULL OR F.SalesPrice <= @max_price
                        )
                     ";

            return $@"
                        SELECT COUNT(DISTINCT F.ProductCode) AS totalCount
                        FROM {tables}
                        WHERE {condition};

                       WITH BaseProducts AS (
                        SELECT DISTINCT F.ProductCode
                        FROM {tables}
                        WHERE {condition}
                    ),
                    DedupProduct AS (
                        SELECT *
                        FROM (
                            SELECT
                                p.*,
                                ROW_NUMBER() OVER (
                                    PARTITION BY p.ProductCode
                                    ORDER BY p.ProductId DESC   -- or ModifiedOn DESC / CreatedOn DESC
                                ) AS prn
                            FROM {Tbl.product} p
                            WHERE p.is_active = 1 and p.product_approve_status = 'Product live'
                        ) x
                        WHERE x.prn = 1
                    ),
                    ReviewData AS (
                        SELECT
                            ProductCode,
                            AVG(CAST(product_ratings AS FLOAT)) AS avg_rating,
                            COUNT(*) AS review_count
                        FROM {Tbl.product_order_review}
                        WHERE is_active = 1
                        GROUP BY ProductCode
                    ),
                    Ranked AS (
                        SELECT
                            F.*,
                            u.uom_name,
                            s.sale_unit_name,
                            s.unit_short_name,
                            d.dosage_name,

                            ROW_NUMBER() OVER (
                                ORDER BY
                                    CASE WHEN @sortColumn = 'Price' AND @orderBy = 'ASC'  THEN F.SalesPrice END ASC,
                                    CASE WHEN @sortColumn = 'Price' AND @orderBy = 'DESC' THEN F.SalesPrice END DESC,
                                    CASE WHEN @sortColumn = 'ProductName' AND @orderBy = 'ASC'  THEN F.ProductName END ASC,
                                    CASE WHEN @sortColumn = 'ProductName' AND @orderBy = 'DESC' THEN F.ProductName END DESC,
                                    F.ProductCode ASC
                            ) AS rn
                        FROM BaseProducts bp
                        JOIN DedupProduct F
                            ON F.ProductCode = bp.ProductCode
                        LEFT JOIN {Tbl.uom} u
                            ON F.uom_id = u.uom_id
                        LEFT JOIN {Tbl.sale_unit} s
                            ON F.sale_unit_id = s.sale_unit_id
                        LEFT JOIN {Tbl.dosage} d
                            ON d.dosage_id = F.dosage_id
                    )
                        SELECT
                            R.*,

                            map.category_id,
                            map.category_label_name,
                            map.sub_category_title_id,
                            map.sub_category_title,
                            map.main_sub_category_id,
                            map.main_sub_category_label_name,
                            map.sub_category_id,
                            map.sub_category_label_name,

                            ISNULL(rd.avg_rating, 0) AS avg_rating,
                            ISNULL(rd.review_count, 0) AS review_count

                        FROM Ranked R

                        OUTER APPLY (
                            SELECT TOP 1
                                A.category_id,
                                A.label_name AS category_label_name,
                                B.sub_category_title_id,
                                B.title AS sub_category_title,
                                MAIN.sub_category_id AS main_sub_category_id,
                                MAIN.label_name      AS main_sub_category_label_name,
                                SC.sub_category_id   AS sub_category_id,
                                SC.label_name        AS sub_category_label_name
                            FROM {Tbl.product_sub_category} E
                            LEFT JOIN {Tbl.sub_category} SC
                                ON SC.sub_category_id = E.sub_category_id AND SC.is_active = 1
                            LEFT JOIN {Tbl.sub_category} MAIN
                                ON MAIN.sub_category_id = COALESCE(SC.main_sub_category_id, SC.sub_category_id)
                               AND MAIN.main_sub_category_id IS NULL
                               AND MAIN.is_active = 1
                            JOIN {Tbl.sub_category_title} B
                                ON B.sub_category_title_id = MAIN.sub_category_title_id AND B.is_active = 1
                            JOIN {Tbl.category_menu} A
                                ON A.category_id = B.category_id AND A.is_active = 1
                            WHERE E.ProductCode = R.ProductCode AND E.is_active = 1
                              AND B.sub_category_title_id = @sub_category_title_id
                            ORDER BY E.product_sub_category_id DESC
                        ) map

                        LEFT JOIN ReviewData rd ON rd.ProductCode = R.ProductCode

                        WHERE R.rn > @offset AND R.rn <= (@offset + @pageSize)
                        ORDER BY R.rn;";
        }
    }

    public class ProductListItemDTO : ProductList2ResDTO
    {
        public long category_id { get; set; }
        public string category_label_name { get; set; }

        public int sub_category_title_id { get; set; }
        public string sub_category_title { get; set; }

        public int sub_category_id { get; set; }
        public string sub_category_label_name { get; set; }

        public int main_sub_category_id { get; set; }
        public string main_sub_category_label_name { get; set; }

    }

    public class PagedResultDTO<T>
    {
        public long totalCount { get; set; }
        public List<T> items { get; set; } = new();
    }


    public class Get_Product_List_Master_ReqDTO
    {
        public long ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ManufacturerName { get; set; }
        public string imageStatus { get; set; }
        public string product_approve_status { get; set; }
        public string subCategoryStatus { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }


    }
    public class Get_Product_List_Master_ResDTO
    {
        public long ProductCode { get; set; }
        public long imageCount { get; set; }
        public long subCategoryCount { get; set; }
        public string ProductName { get; set; }
        public long ManufacturerCode { get; set; }
        public string ManufacturerName { get; set; }
        public string HSNCode { get; set; }
        public double EffectiveTaxPercentage { get; set; }
        public double CentralSalesTax { get; set; }
        public double LocalSalesTax { get; set; }
        public double SaleUnit { get; set; }
        public double SalesPrice { get; set; }
        public double MRP { get; set; }
        public long CombinationCode { get; set; }
        public string CombinationName { get; set; }
        public double PurchaseUnit { get; set; }
        public double PerUnitSalesPrice { get; set; }
        public double DefaultDiscountPercentage { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? sale_unit_id { get; set; }
        public string sale_unit_name { get; set; }
        public long? uom_id { get; set; }
        public string uom_name { get; set; }

        public long? modified_by { get; set; }
        public DateTime? modified_datetime { get; set; }
        public long? approved_by { get; set; }
        public DateTime? approved_datetime { get; set; }
        public string remarks { get; set; }
        public string product_approve_status { get; set; }

        public long? dosage_id { get; set; }
        public string dosage_name { get; set; }
        public string class_name { get; set; }
        public string description { get; set; }
        public long categories_id { get; set; }
        public string sale_eligible { get; set; }
        public List<SubCategoryResDTO> mainSubCategories { get; set; }
        public List<SubCategoryResDTO> subCategories { get; set; }
        public List<featuresResDTO> featuresResDTOs { get; set; }
        public List<ProductImgReqDTO> productImgReqDTOs { get; set; }
        public List<ProductCombinationResDTO> productCombinationResDTOs { get; set; }
        public bool is_active { get; set; }
        public bool with_prescription { get; set; }

        #region Query

        //internal static string product_select(Get_Product_List_Master_ReqDTO obj)
        //{
        //    string condition = $@" (@ProductCode = 0 OR ProductCode = @ProductCode)
        //                    AND (@ProductName IS NULL OR ProductName LIKE '%' + @ProductName + '%')
        //                    AND (@ManufacturerName IS NULL OR ManufacturerName LIKE '%' + @ManufacturerName + '%')";

        //    string query = $@"SELECT COUNT(DISTINCT ProductCode) AS totalRecord 
        //                                          FROM {Tbl.product}
        //                                          WHERE {condition};
        //                    SELECT DISTINCT ProductCode,
        //                                        ProductName,
        //                                        ManufacturerCode,
        //                                        ManufacturerName,
        //                                        HSNCode,
        //                                        EffectiveTaxPercentage,
        //                                        CentralSalesTax,
        //                                        LocalSalesTax,
        //                                        SaleUnit,
        //                                        SalesPrice,
        //                                        MRP,
        //                                        CombinationCode,
        //                                        CombinationName,
        //                                        PurchaseUnit,
        //                                        PerUnitSalesPrice,
        //                                        DefaultDiscountPercentage,
        //                                        created_datetime,
        //                                        description,
        //                         is_active
        //                                        FROM {Tbl.product}
        //                                        WHERE {condition}
        //                                        ORDER BY ProductCode asc";

        //    // Add pagination if needed
        //    if (obj.pageSize > 0)
        //    {
        //        query += " OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";
        //    }

        //    return query;
        //}

        internal static string product_select(Get_Product_List_Master_ReqDTO obj)
        {
            string condition = $@"
                         a.ProductName is not null  
                        AND (@ProductCode = 0 OR a.ProductCode = @ProductCode)
                        AND (@ProductName IS NULL OR a.ProductName LIKE '%' + @ProductName + '%')
                        AND (@ManufacturerName IS NULL OR a.ManufacturerName LIKE '%' + @ManufacturerName + '%')
                        AND (
                            @product_approve_status = 'all'
                            OR (
                                @product_approve_status = 'Not Live' 
                                AND ISNULL(a.product_approve_status, 'Not Live') = 'Not Live'
                            )
                            OR (
                                @product_approve_status NOT IN ('all','Not Live')
                                AND a.product_approve_status = @product_approve_status 
                                AND (
                                        @product_approve_status <> 'Product live' 
                                        OR a.is_active = 1
                                    )
                            )
                        )
                        AND (@subCategoryStatus = 'both'
                            OR (@subCategoryStatus = 'selected'    AND EXISTS (SELECT 1 FROM {Tbl.product_sub_category} WHERE ProductCode = a.ProductCode))
                            OR (@subCategoryStatus = 'notSelected' AND NOT EXISTS (SELECT 1 FROM {Tbl.product_sub_category} WHERE ProductCode = a.ProductCode))
                        )
                        AND (@imageStatus = 'both'
                            OR (@imageStatus = 'selected'    AND EXISTS (SELECT 1 FROM {Tbl.product_img} WHERE ProductCode = a.ProductCode))
                            OR (@imageStatus = 'notSelected' AND NOT EXISTS (SELECT 1 FROM {Tbl.product_img} WHERE ProductCode = a.ProductCode))
                        )";

            string query = $@"
                    SELECT COUNT(DISTINCT a.ProductCode) AS totalRecord
                    FROM {Tbl.product} AS a
                    WHERE {condition};

                    SELECT * FROM (
                        SELECT
                            a.*,d.uom_name,f.dosage_name,
                            (SELECT COUNT(*) FROM {Tbl.product_sub_category} WHERE ProductCode = a.ProductCode) AS subCategoryCount,
                            (SELECT COUNT(*) FROM {Tbl.product_img}          WHERE ProductCode = a.ProductCode) AS imageCount,
                            ROW_NUMBER() OVER (PARTITION BY a.ProductCode ORDER BY a.ProductCode) AS rn
                        FROM {Tbl.product} AS a
                        LEFT JOIN {Tbl.uom}       AS d ON d.uom_id       = a.uom_id
                        LEFT JOIN {Tbl.sale_unit} AS e ON e.sale_unit_id = a.sale_unit_id
                        LEFT JOIN {Tbl.dosage}    AS f ON f.dosage_id    = a.dosage_id
                        WHERE {condition}
                    ) AS ranked
                    WHERE rn = 1
                    ORDER BY ProductCode ASC";

            if (obj.pageSize > 0)
            {
                int offset = (obj.pageNumber > 0 ? obj.pageNumber - 1 : 0) * obj.pageSize;
                query += $" OFFSET {offset} ROWS FETCH NEXT {obj.pageSize} ROWS ONLY;";
            }

            return query;
        }

        //internal static string product_select(Get_Product_List_Master_ReqDTO obj)
        //{
        //    string condition = $@"
        //         a.ProductName is not null  
        //        AND (@ProductCode = 0 OR a.ProductCode = @ProductCode)
        //        AND (@ProductName IS NULL OR a.ProductName LIKE '%' + @ProductName + '%')
        //        AND (@ManufacturerName IS NULL OR a.ManufacturerName LIKE '%' + @ManufacturerName + '%')
        //        AND (
        //            @product_approve_status = 'all'
        //            OR (
        //                @product_approve_status = 'Not Live' 
        //                AND ISNULL(a.product_approve_status, 'Not Live') = 'Not Live'
        //            )
        //            OR (
        //                @product_approve_status NOT IN ('all','Not Live')
        //                AND a.product_approve_status = @product_approve_status
        //            )
        //        )
        //        AND (@subCategoryStatus = 'both'
        //            OR (@subCategoryStatus = 'selected'    AND EXISTS (SELECT 1 FROM {Tbl.product_sub_category} WHERE ProductCode = a.ProductCode))
        //            OR (@subCategoryStatus = 'notSelected' AND NOT EXISTS (SELECT 1 FROM {Tbl.product_sub_category} WHERE ProductCode = a.ProductCode))
        //        )
        //        AND (@imageStatus = 'both'
        //            OR (@imageStatus = 'selected'    AND EXISTS (SELECT 1 FROM {Tbl.product_img} WHERE ProductCode = a.ProductCode))
        //            OR (@imageStatus = 'notSelected' AND NOT EXISTS (SELECT 1 FROM {Tbl.product_img} WHERE ProductCode = a.ProductCode))
        //        )";

        //    string query = $@"
        //    SELECT COUNT(DISTINCT a.ProductCode) AS totalRecord
        //    FROM {Tbl.product} AS a
        //    WHERE {condition};

        //    SELECT
        //        a.*, d.uom_name, f.dosage_name,
        //        (SELECT COUNT(*) FROM {Tbl.product_sub_category} WHERE ProductCode = a.ProductCode) AS subCategoryCount,
        //        (SELECT COUNT(*) FROM {Tbl.product_img}          WHERE ProductCode = a.ProductCode) AS imageCount
        //    FROM {Tbl.product} AS a
        //    LEFT JOIN {Tbl.uom}       AS d ON d.uom_id       = a.uom_id
        //    LEFT JOIN {Tbl.sale_unit} AS e ON e.sale_unit_id = a.sale_unit_id
        //    LEFT JOIN {Tbl.dosage}    AS f ON f.dosage_id    = a.dosage_id
        //    WHERE {condition}
        //    ORDER BY a.ProductCode ASC";

        //    if (obj.pageSize > 0)
        //    {
        //        int offset = (obj.pageNumber > 0 ? obj.pageNumber - 1 : 0) * obj.pageSize;
        //        query += $" OFFSET {offset} ROWS FETCH NEXT {obj.pageSize} ROWS ONLY;";
        //    }

        //    return query;
        //}
        #endregion

    }

    public class SubCategoryResDTO
    {
        public long category_id { get; set; }
        public long ProductCode { get; set; }
        public string category_label_name { get; set; }
        public long main_sub_category_id { get; set; }
        public string main_sub_category_lable_name { get; set; }
        public long sub_category_id { get; set; }
        public string sub_category_lable_name { get; set; }

        #region Query

        internal static string sub_category_select_bulk()
        {
            return $@"SELECT 
                b.ProductCode,
                a.sub_category_id,
                a.label_name AS sub_category_lable_name,
                a.main_sub_category_id,
                c.label_name AS main_sub_category_lable_name,
                e.category_id,
                e.label_name AS category_label_name
            FROM {Tbl.sub_category} AS a
            LEFT JOIN {Tbl.product_sub_category} AS b					
                ON a.sub_category_id = b.sub_category_id
            LEFT JOIN {Tbl.sub_category} AS c
                ON a.main_sub_category_id = c.sub_category_id AND c.main_sub_category_id IS NULL
            LEFT JOIN {Tbl.sub_category_title} AS d
                ON c.sub_category_title_id = d.sub_category_title_id
            LEFT JOIN {Tbl.category_menu} AS e
                ON d.category_id = e.category_id
            WHERE a.main_sub_category_id IS NOT NULL
            AND b.ProductCode IN @ProductCodes;";
        }
        internal static string sub_category_select()
        {
            return $@"SELECT 
                        a.sub_category_id,
                        a.label_name AS sub_category_lable_name,
						a.main_sub_category_id,
						c.label_name AS main_sub_category_lable_name,
						e.category_id,
						e.label_name AS category_label_name
                    FROM {Tbl.sub_category} AS a
                    LEFT JOIN {Tbl.product_sub_category} AS b					
                        ON a.sub_category_id = b.sub_category_id
					LEFT JOIN {Tbl.sub_category} AS c
						ON a.main_sub_category_id = c.sub_category_id AND c.main_sub_category_id IS NULL
					LEFT JOIN {Tbl.sub_category_title} AS d
						ON c.sub_category_title_id = d.sub_category_title_id
					LEFT JOIN {Tbl.category_menu} AS e
						ON d.category_id = e.category_id
                    WHERE a.main_sub_category_id IS NOT NULL
                    AND b.ProductCode =  @ProductCode;";
        }

        #endregion
    }

    public class featuresResDTO
    {
        public long features_id { get; set; }
        public string? features { get; set; }
        public long created_by { get; set; }
        public long ProductCode { get; set; }

        #region Query
        internal static string product_features_select_bulk()
        {
            return $@"SELECT ProductCode, features_id, features
            FROM {Tbl.product_features}
            WHERE ProductCode IN @ProductCodes;";
        }
        internal static string product_features_select()
        {
            return $@"SELECT features_id,
                    features
                    FROM {Tbl.product_features}
                    WHERE ProductCode = @ProductCode;";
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
            string condition = $@"
            (@ProductId = 0 OR a.ProductId = @ProductId) 
            AND (@ProductCode = 0 OR a.ProductCode = @ProductCode)
            AND (@ProductName IS NULL OR a.ProductName LIKE '%'+@ProductName+'%')
            AND (@category_id = 0 OR a.category_id = @category_id)
            AND (@sub_category_id = 0 OR a.sub_category_id = @sub_category_id)
            AND (@SalesPriceMin = 0 OR @SalesPriceMax = 0 OR (a.SalesPrice BETWEEN @SalesPriceMin AND @SalesPriceMax))
            AND a.is_active = 1 and a.product_approve_status = 'Product live' AND  a.ProductName is not null";

            string query = $@"
        SELECT COUNT(1) AS totalRecord
        FROM {Tbl.product} AS a
        WHERE {condition};

        SELECT
            a.ProductId,
            a.ProductCode,
            a.ProductName,
            a.product_approve_status,
            a.ProductFullName,
            a.AlternateProductCode,
            a.UnitDescription,
            a.EANCode,
            a.SeasonCode,
            a.SeasonDescription,
            a.ColorCode,
            a.ColorName,
            a.SizeCode,
            a.SizeDescription,
            a.ToonLabelCode,
            a.ToonLabelDescription,
            a.ManufacturerCode,
            a.ManufacturerCountryCode,
            a.ManufacturerName,
            a.ManufacturerCountryName,
            a.DepartmentCode,
            a.DepartmentName,
            a.DeptAltCode,
            a.DeptShortName,
            a.ClassCode,
            a.ClassName,
            a.category_id,
            a.ClassShortName,
            a.SubClassCode,
            a.SubClassName,
            a.sub_category_id,
            a.SubClassShortName,
            a.BrandCode,
            a.BrandName,
            a.AlternateBrandCode,
            a.BrandShortName,
            a.ArticleCode,
            a.ArticleDescription,
            a.ArticleNumber,
            a.HSNCode,
            a.HSNDescription,
            a.EffectiveTaxPercentage,
            a.CentralSalesTax,
            a.LocalSalesTax,
            a.TaxDescription,
            a.SalesPrice,
            a.MRP,
            a.ActiveStatus,
            a.CreatedOn,
            a.ModifiedOn,
            a.TaxCategoryCode,
            a.WebActiveStatus,
            a.SaleUnit,
            a.PurchaseUnit,
            a.ScheduleCode,
            a.ScheduleTypeCode,
            a.ScheduleTypeDescription,
            a.CombinationCode,
            a.CombinationName,
            a.PackageInformation,
            a.HasMultipleUnits,
            a.PriceUOMCode,
            a.PriceUOMDescription,
            a.StockUOMCode,
            a.UOMDescription,
            a.WebSalesPrice,
            a.WebMRP,
            a.ProtectedProduct,
            a.DefaultDiscountPercentage,
            a.LastModifiedOn,
            a.PerUnitSalesPrice,
            a.description,
            a.is_active,
            a.with_prescription,
            a.sale_eligible,

            u.uom_id,
            u.uom_name,

            s.sale_unit_id,
            s.sale_unit_name,
            s.unit_short_name,

            d.dosage_id,
            d.dosage_name,

            comb.combination AS combination,

            rv.avg_rating AS avg_rating,
            ISNULL(rv.review_count, 0) AS review_count

        FROM {Tbl.product} AS a
        LEFT JOIN {Tbl.uom} u
            ON a.uom_id = u.uom_id
        LEFT JOIN {Tbl.sale_unit} s
            ON a.sale_unit_id = s.sale_unit_id
        LEFT JOIN {Tbl.dosage} d
            ON d.dosage_id = a.dosage_id

        OUTER APPLY (
            SELECT
                STRING_AGG(CONCAT(c.combination_name, ' (', pc.dose, ')'), ' + ') AS combination
            FROM {Tbl.product_combinations} pc
            LEFT JOIN {Tbl.combination} c
                ON c.combination_id = pc.combination_id
            WHERE pc.ProductCode = a.ProductCode
              AND pc.is_active = 1
        ) comb

        OUTER APPLY (
            SELECT
                AVG(CAST(r.product_ratings AS FLOAT)) AS avg_rating,
                COUNT(1) AS review_count
            FROM {Tbl.product_order_review} r
            WHERE r.ProductCode = a.ProductCode
              AND r.is_active = 1
        ) rv

        WHERE {condition}
        ORDER BY {obj.sortColumn} {obj.orderBy}";

            return query + ((obj.pageSize == 0) ? ";" : " OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;");
        }



        //internal static string product_select(GetProductListReqDTO obj)
        //{
        //    string condition = $@" (@ProductId = 0 OR a.ProductId = @ProductId)
        //                        AND (@ProductCode = 0 OR a.ProductCode = @ProductCode)
        //                        AND (@ProductName IS NULL OR a.ProductName LIKE '%'+@ProductName+'%')
        //                        AND (@category_id = 0 OR a.category_id = @category_id)
        //                        AND (@sub_category_id = 0 OR a.sub_category_id = @sub_category_id)
        //                        AND (@SalesPriceMin = 0 OR @SalesPriceMax = 0 OR (a.SalesPrice BETWEEN @SalesPriceMin AND @SalesPriceMax))";



        //    string query = $@"SELECT COUNT(1) AS totalRecord 

        //              FROM {Tbl.product} AS a

        //                left join {Tbl.uom} as u on a.uom_id = u.uom_id 
        //                left join {Tbl.sale_unit} as s on a.sale_unit_id = s.sale_unit_id
        //                left join {Tbl.dosage} as d on d.dosage_id = a.dosage_id                      


        //              WHERE {condition};          

        //                select  a.ProductId, a.ProductCode, a.ProductName, a.ProductFullName, a.AlternateProductCode, a.UnitDescription, a.EANCode, a.SeasonCode, a.SeasonDescription, a.ColorCode, a.ColorName, 
        //                a.SizeCode, a.SizeDescription, a.ToonLabelCode, a.ToonLabelDescription, a.ManufacturerCode, a.ManufacturerCountryCode,a.ManufacturerName, a.ManufacturerCountryName,
        //                a.DepartmentCode, a.DepartmentName, a.DeptAltCode, a.DeptShortName, a.ClassCode, a.ClassName, a.category_id, a.ClassShortName, a.SubClassCode, a.SubClassName, a.sub_category_id, 
        //                SubClassShortName, BrandCode, BrandName, AlternateBrandCode, BrandShortName, ArticleCode, ArticleDescription, ArticleNumber, HSNCode, HSNDescription, 
        //                a.EffectiveTaxPercentage, a.CentralSalesTax, a.LocalSalesTax, a.TaxDescription, a.SalesPrice, a.MRP, a.ActiveStatus, a.CreatedOn, a.ModifiedOn, a.TaxCategoryCode, a.WebActiveStatus,
        //                a.SaleUnit, a.PurchaseUnit, a.ScheduleCode, a.ScheduleTypeCode, a.ScheduleTypeDescription, a.CombinationCode, a.CombinationName, a.PackageInformation, a.HasMultipleUnits, 
        //                a.PriceUOMCode, a.PriceUOMDescription, a.StockUOMCode, a.UOMDescription, a.WebSalesPrice, a.WebMRP, a.ProtectedProduct, a.DefaultDiscountPercentage, a.LastModifiedOn,a.PerUnitSalesPrice ,
        //                a.description, a.is_active, a.with_prescription,
        //                u.uom_id, u.uom_name, s.sale_unit_id, s.sale_unit_name, s.unit_short_name, d.dosage_id, d.dosage_name,
        //                STRING_AGG(c.combination_name + ' (' + pc.dose + ')', ' + ') AS combination,

        //                rv.avg_rating AS avg_rating,
        //                ISNULL(rv.review_count,0) AS review_count



        //              FROM {Tbl.product} AS a

        //                left join {Tbl.uom} as u on a.uom_id = u.uom_id 
        //                left join {Tbl.sale_unit} as s on a.sale_unit_id = s.sale_unit_id
        //                left join {Tbl.dosage} as d on d.dosage_id = a.dosage_id                
        //                left JOIN {Tbl.product_combinations} pc ON pc.ProductCode = a.ProductCode AND pc.is_active = 1
        //                left JOIN {Tbl.combination} c ON c.combination_id = pc.combination_id

        //                OUTER APPLY (
        //                    SELECT
        //                        AVG(CAST(r.product_ratings AS FLOAT)) AS avg_rating,
        //                        COUNT(1) AS review_count
        //                    FROM {Tbl.product_order_review} r
        //                    WHERE r.ProductCode = a.ProductCode
        //                      AND r.is_active = 1
        //                ) rv

        //                WHERE {condition}


        //                GROUP BY
        //                a.ProductId, a.ProductCode, a.ProductName, a.ProductFullName, a.AlternateProductCode, a.UnitDescription, a.EANCode, a.SeasonCode, a.SeasonDescription, a.ColorCode, a.ColorName, 
        //                a.SizeCode, a.SizeDescription, a.ToonLabelCode, a.ToonLabelDescription, a.ManufacturerCode, a.ManufacturerCountryCode,a.ManufacturerName, a.ManufacturerCountryName,
        //                a.DepartmentCode, a.DepartmentName, a.DeptAltCode, a.DeptShortName, a.ClassCode, a.ClassName, a.category_id, a.ClassShortName, a.SubClassCode, a.SubClassName, a.sub_category_id, 
        //                SubClassShortName, BrandCode, BrandName, AlternateBrandCode, BrandShortName, ArticleCode, ArticleDescription, ArticleNumber, HSNCode, HSNDescription, 
        //                a.EffectiveTaxPercentage, a.CentralSalesTax, a.LocalSalesTax, a.TaxDescription, a.SalesPrice, a.MRP, a.ActiveStatus, a.CreatedOn, a.ModifiedOn, a.TaxCategoryCode, a.WebActiveStatus,
        //                a.SaleUnit, a.PurchaseUnit, a.ScheduleCode, a.ScheduleTypeCode, a.ScheduleTypeDescription, a.CombinationCode, a.CombinationName, a.PackageInformation, a.HasMultipleUnits, 
        //                a.PriceUOMCode, a.PriceUOMDescription, a.StockUOMCode, a.UOMDescription, a.WebSalesPrice, a.WebMRP, a.ProtectedProduct, a.DefaultDiscountPercentage, a.LastModifiedOn,a.PerUnitSalesPrice ,
        //                a.description, a.is_active, a.with_prescription,
        //                u.uom_id, u.uom_name, s.sale_unit_id, s.sale_unit_name, s.unit_short_name, d.dosage_id, d.dosage_name,avg_rating,review_count

        //                ORDER BY {obj.sortColumn} {obj.orderBy}";

        //    return query += (obj.pageSize == 0) ? "" : " OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY" + ";";

        //}


        internal static string product_select()
        {
            string condition = $@" (@ProductId = 0 OR a.ProductId = @ProductId)
                                AND (@ProductCode = 0 OR a.ProductCode = @ProductCode)   AND a.ProductName IS NOT NULL  AND a.ProductName != ''  and a.is_active = 1";

            return $@"WITH ProductCombination AS (
                            SELECT 
                                pc.ProductCode,
                                STRING_AGG(c.combination_name + ' (' + pc.dose + ')', ' + ') AS combination
                            FROM tbl_product_combinations pc
                            INNER JOIN tbl_combination c 
                                ON c.combination_id = pc.combination_id
                            WHERE pc.is_active = 1
                            GROUP BY pc.ProductCode
                        )
                        SELECT  
                            a.ProductId, a.ProductCode, a.ProductName, a.ProductFullName,
                            a.AlternateProductCode, a.UnitDescription, a.EANCode,
                            a.SeasonCode, a.SeasonDescription, a.ColorCode, a.ColorName,
                            a.SizeCode, a.SizeDescription, a.ToonLabelCode, a.ToonLabelDescription,
                            a.ManufacturerCode, a.ManufacturerName, a.ManufacturerCountryCode,
                            a.ManufacturerCountryName, a.DepartmentCode, a.DepartmentName,
                            a.DeptAltCode, a.DeptShortName, a.ClassCode, a.ClassName,
                            a.category_id, a.ClassShortName, a.SubClassCode, a.SubClassName,
                            a.sub_category_id, a.SubClassShortName, a.BrandCode, a.BrandName,
                            a.AlternateBrandCode, a.BrandShortName, a.ArticleCode,
                            a.ArticleDescription, a.ArticleNumber, a.HSNCode, a.HSNDescription,
                            a.EffectiveTaxPercentage, a.CentralSalesTax, a.LocalSalesTax,
                            a.TaxDescription, a.SalesPrice, a.MRP, a.ActiveStatus,
                            a.CreatedOn, a.ModifiedOn, a.TaxCategoryCode, a.WebActiveStatus,
                            a.SaleUnit, a.PurchaseUnit, a.ScheduleCode, a.ScheduleTypeCode,
                            a.ScheduleTypeDescription, a.CombinationCode, a.CombinationName,
                            a.PackageInformation, a.HasMultipleUnits, a.PriceUOMCode,
                            a.PriceUOMDescription, a.StockUOMCode, a.UOMDescription,
                            a.WebSalesPrice, a.WebMRP, a.ProtectedProduct,
                            a.DefaultDiscountPercentage, a.LastModifiedOn,
                            a.PerUnitSalesPrice, a.description, a.is_active, a.with_prescription,a.sale_eligible,

                            u.uom_id, u.uom_name,
                            s.sale_unit_id, s.sale_unit_name, s.unit_short_name,
                            d.dosage_id, d.dosage_name,
                            m.manufacturer_id, m.manufacturer_name,

                            pc.combination

                                               FROM {Tbl.product} a
                        LEFT JOIN {Tbl.uom} u ON a.uom_id = u.uom_id
                        LEFT JOIN {Tbl.sale_unit} s ON a.sale_unit_id = s.sale_unit_id
                        LEFT JOIN {Tbl.dosage} d ON d.dosage_id = a.dosage_id
                        LEFT JOIN {Tbl.manufacturer} m ON m.manufacturer_name = a.ManufacturerName
                        LEFT JOIN ProductCombination pc ON pc.ProductCode = a.ProductCode

                        WHERE {condition};";
        }

        #endregion
    }

    public class ProductExcelDTO
    {
        public long ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal MRP { get; set; }
        public decimal SalesPrice { get; set; }
        public string product_approve_status { get; set; }

        #region query
        public static string Select_Excel_Query()
        {
            return $@"select ProductId,ProductCode,ProductName,MRP,SalesPrice,product_approve_status from {Tbl.product} where ProductName is not null and product_approve_status='Product live'";
        }

        #endregion
    }
    public class ProductMRPUpdateDTO
    {
        public long ProductCode { get; set; }
        public decimal MRP { get; set; }
        public decimal SalesPrice { get; set; }

        #region query
        public static string Update_Mrp_Query()
        {
            return $@"update {Tbl.product} set MRP=@MRP, SalesPrice = @SalesPrice  where ProductCode=@ProductCode;";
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
        internal static string product_img_select_bulk()
        {
            string query = $@"SELECT product_img_id, ProductCode, img_name, priority, created_datetime, deleted_datetime, is_active 
                        FROM {Tbl.product_img}
                        WHERE ProductCode IN @ProductCodes
                        AND is_active = 1;";   // remove is_active filter if not needed — check your original intent
            return query;
        }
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


    public class Add_and_Update_Product_Approve_MasterReqDTO
    {
        public long ProductCode { get; set; }
        public long? approved_by { get; set; }
        public DateTime? approved_datetime { get; set; }
        public string remarks { get; set; }
        public string product_approve_status { get; set; }
        public bool? is_active { get; set; }

        #region Query

        internal static string update()
        {
            return $@"UPDATE {Tbl.product} 
                    SET approved_by = @approved_by, approved_datetime = GETDATE(),  remarks = @remarks, product_approve_status = @product_approve_status, is_active = @is_active
                    WHERE ProductCode = @ProductCode and ProductName is not null ;";
        }

        #endregion

        internal static string update_product_approve_status()
        {
            return $@"UPDATE {Tbl.product} 
                    SET approved_by = null, approved_datetime = null,  remarks = null, product_approve_status = null
                    WHERE ProductCode in @ProductCode";
        }



    }



    public class Add_and_Update_Product_MasterReqDTO
    {
        public long ProductCode { get; set; }
        public string ProductName { get; set; }
        //public long? ManufacturerCode { get; set; }
        public string ManufacturerName { get; set; }
        public string HSNCode { get; set; }
        public double EffectiveTaxPercentage { get; set; }
        public double CentralSalesTax { get; set; }
        public double LocalSalesTax { get; set; }
        public long? SaleUnit { get; set; }
        public double SalesPrice { get; set; }
        public double MRP { get; set; }
        public long? CombinationCode { get; set; }
        public string CombinationName { get; set; }
        public double PurchaseUnit { get; set; }
        public double PerUnitSalesPrice { get; set; }
        public double DefaultDiscountPercentage { get; set; }
        public string description { get; set; }
        public bool with_prescription { get; set; }
        public long? sale_unit_id { get; set; }
        public long? uom_id { get; set; }
        public long? dosage_id { get; set; }
        public string class_name { get; set; }
        public long created_by { get; set; }
        public string sale_eligible { get; set; }
        public long? modified_by { get; set; }
        public DateTime? modified_datetime { get; set; }
        public long? approved_by { get; set; }
        public DateTime? approved_datetime { get; set; }
        public string remarks { get; set; }
        public string product_approve_status { get; set; }

        // ADD MAIN SUB CATEGORY FIELD
        public List<long> main_sub_category { get; set; }
        public List<long> sub_category { get; set; }
        public List<featuresResDTO> featuresResDTOs { get; set; }
        public List<productimgReqDTO> productimgReqDTOs { get; set; }
        public List<ProductCombinationResDTO>? productCombinationResDTOs { get; set; }
        public bool is_active { get; set; }

        #region Query

        internal static string product_insert()
        {
            return $@"INSERT INTO {Tbl.product}
                        (ProductName,ManufacturerName, HSNCode, EffectiveTaxPercentage, CentralSalesTax, LocalSalesTax,
                        SaleUnit, SalesPrice, MRP, CombinationCode, CombinationName, PurchaseUnit, PerUnitSalesPrice, DefaultDiscountPercentage,
                        description, created_by, with_prescription, is_active, sale_unit_id, uom_id, dosage_id, class_name, sale_eligible)

                        VALUES (@ProductName, @ManufacturerName, @HSNCode, @EffectiveTaxPercentage, @CentralSalesTax, @LocalSalesTax,
                         @SaleUnit, @SalesPrice, @MRP, @CombinationCode, @CombinationName, @PurchaseUnit, @PerUnitSalesPrice, @DefaultDiscountPercentage,
                         @description, @created_by , @with_prescription, @is_active, @sale_unit_id, @uom_id, @dosage_id, @class_name, @sale_eligible);";
        }

        internal static string product_update()
        {
            return $@"UPDATE {Tbl.product}
                        SET ProductName = @ProductName,ManufacturerName=@ManufacturerName,
                        EffectiveTaxPercentage = @EffectiveTaxPercentage, CentralSalesTax = @CentralSalesTax, LocalSalesTax = @LocalSalesTax,
                        SaleUnit = @SaleUnit, SalesPrice = @SalesPrice, MRP = @MRP, CombinationCode = @CombinationCode, CombinationName = @CombinationName, 
                        PurchaseUnit = @PurchaseUnit, PerUnitSalesPrice = @PerUnitSalesPrice, DefaultDiscountPercentage = @DefaultDiscountPercentage,
                        description = @description, created_by = @created_by ,is_active = 0, with_prescription = @with_prescription,
                        sale_unit_id = @sale_unit_id, uom_id = @uom_id, dosage_id = @dosage_id, class_name = @class_name, sale_eligible = @sale_eligible,
                        modified_by = @created_by, modified_datetime = GETDATE(), approved_by = NULL,approved_datetime = NULL, remarks = NULL,product_approve_status = @product_approve_status                        
                        WHERE ProductCode = @ProductCode and ProductName is not null ";
        }
        //internal static string manufacturer_insert()
        //{
        //    return $@"INSERT INTO {Tbl.manufacturer} (manufacturer_name,created_by,)
        //                        VALUES (@manufacturer_name, @created_by)";
        //}


        internal static string product_sub_category_insert()
        {
            return $@"INSERT INTO {Tbl.product_sub_category}
                (ProductCode, sub_category_id, created_by)
                SELECT @ProductCode, @sub_category_id, @created_by
                -- main_sub_category_id will come from tbl_sub_category lookup if needed
                -- No need to store it if it's already in tbl_sub_category";
        }

        internal static string product_sub_category_delete()
        {
            return $@"DELETE FROM {Tbl.product_sub_category}
                WHERE ProductCode = @ProductCode
                AND sub_category_id NOT IN (
                    SELECT TRY_CAST(value AS BIGINT)
                    FROM STRING_SPLIT(@sub_category, ',')
                    WHERE TRY_CAST(value AS BIGINT) IS NOT NULL
                );";
        }

        internal static string product_features_insert()
        {
            return $@" INSERT INTO {Tbl.product_features}
                        (ProductCode,features,created_by)
                        VALUES(@ProductCode, @features, @created_by);";
        }

        internal static string product_combinations_insert()
        {
            return $@" INSERT INTO {Tbl.product_combinations}
                        (ProductCode, combination_id, dose)
                        VALUES(@ProductCode, @combination_id, @dose);";
        }
        internal static string product_features_update()
        {
            return $@"UPDATE {Tbl.product_features}
                    SET ProductCode = @ProductCode, features = @features
                    WHERE features_id = @features_id;";
        }
        internal static string product_combination_update()
        {
            return $@"
    UPDATE {Tbl.product_combinations}
    SET dose = @dose
    WHERE ProductCode = @ProductCode
      AND combination_id = @combination_id;";
        }


        internal static string product_features_delete()
        {
            return $@"DELETE FROM {Tbl.product_features}
                    WHERE ProductCode = @ProductCode
                    AND features_id NOT IN
                    (
                        SELECT CAST(value AS INT)
                        FROM STRING_SPLIT(CAST(@features_id AS VARCHAR(MAX)), ',')
                    );";
        }

        internal static string product_combinations_delete()
        {
            return $@"
    DELETE {Tbl.product_combinations}
    WHERE ProductCode = @ProductCode
      AND combination_id NOT IN (
          SELECT TRY_CAST(value AS BIGINT)
          FROM STRING_SPLIT(@combination_id, ',')
          WHERE TRY_CAST(value AS BIGINT) IS NOT NULL
      );";
        }

        //internal static string product_img_select()
        //{
        //    return $@"SELECT img_name 
        //            FROM {Tbl.product_img}
        //            WHERE ProductCode = @ProductCode
        //            AND product_img_id NOT IN(SELECT value FROM STRING_SPLIT(@product_img_id, ','));";
        //}
        internal static string product_img_select()
        {
            return $@"
        SELECT img_name
        FROM {Tbl.product_img}
        WHERE ProductCode = @ProductCode
        AND product_img_id NOT IN @product_img_ids";
        }

        //internal static string product_img_delete()
        //{
        //    return $@"DELETE {Tbl.product_img}
        //            WHERE ProductCode = @ProductCode
        //            AND product_img_id NOT IN (SELECT value FROM STRING_SPLIT(@product_img_id, ','));";
        //}
        internal static string product_img_delete()
        {
            return $@"
        DELETE FROM {Tbl.product_img}
        WHERE ProductCode = @ProductCode
        AND product_img_id NOT IN @product_img_ids";
        }

        #endregion

    }

    public class ProductCombinationResDTO
    {
        public long? product_combination_id { get; set; }
        public long? ProductCode { get; set; }
        public string dose { get; set; }
        public long? combination_id { get; set; }
        public string combination_name { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }

        public bool? is_active { get; set; }

        #region Query
        internal static string product_combinations_select_bulk()
        {
            return $@"SELECT a.product_combination_id, a.ProductCode, a.dose,
                     b.combination_id, b.combination_name, b.created_by, b.created_datetime, b.deleted_by, b.deleted_datetime, b.is_active 
            FROM {Tbl.product_combinations} AS a
            LEFT JOIN {Tbl.combination} AS b
            ON a.combination_id = b.combination_id
            WHERE a.ProductCode IN @ProductCodes;";
        }
        internal static string product_combinations_select()
        {
            return $@"SELECT a.product_combination_id, a.ProductCode, a.dose,
                             b.combination_id, b.combination_name, b.created_by, b.created_datetime, b.deleted_by, b.deleted_datetime, b.is_active 
                              
                    FROM {Tbl.product_combinations} AS a
                    LEFT JOIN {Tbl.combination} AS b
                    ON a.combination_id = b.combination_id
                    WHERE a.ProductCode = @ProductCode;";
        }

        #endregion


    }

    public class productimgReqDTO
    {
        public long product_img_id { get; set; }
        public string img_file { get; set; }
        public long? ProductCode { get; set; }
        public string img_name { get; set; }
        public int priority { get; set; }


        #region Query

        #endregion

    }
    //main_sub_category_id, main_sub_category_lable_name, sub_category_id, sub_category_lable_name

    public class main_sub_categoryReqDTO
    {
        public long ProductCode { get; set; }
        public long main_sub_category_id { get; set; }
        public long created_by { get; set; }
    }


    public class product_sub_category_ReqDTO
    {
        public long ProductCode { get; set; }
        public long sub_category_id { get; set; }
        public long? main_sub_category_id { get; set; }
        public long created_by { get; set; }

    }
    public class EMR_AppointmentDetailsReqDTO
    {
        public long appointment_id { get; set; }
        public long clinic_id { get; set; }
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
                                AND (@clinic_id = 0 OR a.clinic_id = @clinic_id)
                                AND (@patient_name IS NULL OR patient_name LIKE '%'+@patient_name+'%')
                                AND (@phone_no IS NULL OR P.phone_no LIKE '%'+@phone_no+'%')
                                AND (@appointment_id = 0 OR a.appointment_id = @appointment_id)
                                AND a.is_active = 1";

            return $@"SELECT COUNT(1)  as totalRecord 
                FROM tbl_book_appointment AS a
                LEFT JOIN tbl_patients AS P
                ON a.patient_id = p.patient_id
                WHERE {condition};
SELECT appointment_id, a.clinic_id, a.patient_id as patient_id, specialty_type_id, doctors_id, patient_remarks, payment_remarks, previous_appointment_id,
                        next_date, later_pay, consult_fees, fees, payed_amount, mode_id, 
a.injection_fee, a.only_antibiotic_or_single_IV_fee, a.iv_injection_fee, a.blood_pressure_fee, a.blood_sugar_fee, a.dr_home_consultation_fee, 
a.diet_consultation_fee, a.dressing_fee, a.ecg_fee, a.nebuliser_fee, a.pathology_fee, a.physiotheraphy_consultation_id, a.physiotheraphy_consultation_fee, 
a.sutures_charges_id, a.sutures_charges_fee, a.total_amount, a.balance_amount, a.appointment_date, a.appointment_time,
                        P.gu_id, patient_name, profile_img, P.phone_no, P.email_id, gender, date_of_birth, age, address, P.country_id,
                        P.state_id, city_id, postal_code,a.is_active as is_active, d.area_name as clinic_location
                        FROM {Tbl.EMR_book_appointment} AS a
                        LEFT JOIN {Tbl.EMR_patients} AS P
                        ON a.patient_id=p.patient_id
                        LEFT JOIN {Tbl.EMR_clinic_master} AS d
                        ON a.clinic_id = d.clinic_id
                        WHERE {condition} 
                        ORDER BY {obj.sortColumn} {obj.orderBy}
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }



        #endregion

    }

    public class Add_and_Update_suppliers_mastReqDTO
    {
        public long? supplier_id { get; set; }
        public string supplier_name { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public string address { get; set; }
        public string gst_no { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool? is_active { get; set; }

        #region

        internal static string suppliers_mast_insert()
        {
            return $@"INSERT INTO {Tbl.suppliers_mast}
                    ( supplier_name, phone_no, email_id, address, gst_no, created_by)
                    VALUES( @supplier_name, @phone_no, @email_id, @address, @gst_no, @created_by);";
        }

        internal static string suppliers_mast_select()
        {
            return $@"SELECT supplier_id, supplier_name, phone_no, email_id, address, gst_no, created_by, created_datetime 
                    FROM {Tbl.suppliers_mast}
                    WHERE is_active = 1;";
        }

        internal static string suppliers_mast_update()
        {
            return $@"UPDATE {Tbl.suppliers_mast}
                    SET supplier_name = @supplier_name, phone_no = @phone_no, email_id = @email_id, address = @address, gst_no = @gst_no, created_by = @created_by, is_active = @is_active
                    WHERE supplier_id = @supplier_id;";
        }



        #endregion
    }

    public class Add_and_Update_customer_communicationReqDTO
    {
        public long? customer_communication_id { get; set; }
        public string description { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool? is_active { get; set; }

        #region Query

        internal static string customer_communication_insert()
        {
            return $@"INSERT INTO {Tbl.customer_communication_mast}
                    (description, created_by)
                    VALUES(@description, @created_by);";
        }

        internal static string customer_communication_select()
        {
            return $@"SELECT customer_communication_id, description, created_by, created_datetime, is_active 
                    FROM {Tbl.customer_communication_mast}
                    WHERE is_active = 1;";
        }


        internal static string customer_communication_update()
        {
            return $@"UPDATE {Tbl.customer_communication_mast}
                    SET description = @description, created_by = @created_by, is_active = @is_active
                    WHERE customer_communication_id = @customer_communication_id;";
        }

        #endregion
    }


    public class AddUpdateDosageReqDTO
    {
        public long? dosage_id { get; set; }
        public string dosage_name { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        #region Query

        internal static string dosage_insert()
        {
            return $@"INSERT INTO {Tbl.dosage}
                    (dosage_name, created_by)
                    VALUES(@dosage_name, @created_by);";
        }

        internal static string dosage_update()
        {
            return $@"UPDATE {Tbl.dosage}
                    SET dosage_name= @dosage_name, is_active = @is_active,
                        deleted_by = @deleted_by, deleted_datetime = @deleted_datetime
                        WHERE dosage_id = @dosage_id;";
        }


        internal static string dosage_select()
        {
            return $@"SELECT dosage_id, dosage_name, created_by, created_datetime, deleted_by, deleted_datetime, is_active
                    FROM {Tbl.dosage}
                    WHERE  (@dosage_name IS NULL OR  @dosage_name = '')OR
                    dosage_name  LIKE '%'+@dosage_name+'%';";
        }

        internal static string Validate_dosage_select()
        {
            return $@"SELECT dosage_id
                    FROM {Tbl.dosage}
                    WHERE dosage_name = @dosage_name
                    AND (@dosage_id IS NULL OR dosage_id <> @dosage_id);";
        }

        #endregion

    }

    public class AddUpdateDoseReqDTO
    {

        public long? dose_id { get; set; }
        public string dose_name { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        #region Query

        internal static string dose_insert()
        {
            return $@"INSERT INTO {Tbl.dose}
                    (dose_name, created_by)
                    VALUES(@dose_name, @created_by);";
        }

        internal static string dose_update()
        {
            return $@"UPDATE {Tbl.dose}
                    SET dose_name= @dose_name, is_active = @is_active,
                        deleted_by = @deleted_by, deleted_datetime = @deleted_datetime
                        WHERE dose_id = @dose_id;";
        }


        internal static string dose_select()
        {
            return $@"SELECT dose_id, dose_name, created_by, created_datetime, deleted_by, deleted_datetime, is_active
                    FROM {Tbl.dose}
                    WHERE  (@dose_name IS NULL OR  @dose_name = '')OR
                    dose_name  LIKE '%'+@dose_name+'%';";
        }

        internal static string Validate_dose_select()
        {
            return $@"SELECT dose_id
                    FROM {Tbl.dose}
                    WHERE dose_name = @dose_name
                    AND (@dose_id IS NULL OR dose_id <> @dose_id);";
        }


        #endregion
    }

    public class AddUpdateUOMReqDTO
    {

        public long? uom_id { get; set; }
        public string uom_name { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        #region Query

        internal static string uom_insert()
        {
            return $@"INSERT INTO {Tbl.uom}
                    (uom_name, created_by)
                    VALUES(@uom_name, @created_by);";
        }

        internal static string uom_update()
        {
            return $@"UPDATE {Tbl.uom}
                    SET uom_name= @uom_name, is_active = @is_active,
                        deleted_by = @deleted_by, deleted_datetime = @deleted_datetime
                        WHERE uom_id = @uom_id;";
        }


        internal static string uom_select()
        {
            return $@"SELECT uom_id, uom_name, created_by, created_datetime, deleted_by, deleted_datetime, is_active
                    FROM {Tbl.uom}
                    WHERE  (@uom_name IS NULL OR  @uom_name = '')OR
                    uom_name  LIKE '%'+@uom_name+'%';";
        }
        internal static string Validate_uom_select()
        {
            return $@"SELECT uom_id
                    FROM {Tbl.uom}
                    WHERE uom_name = @uom_name
                    AND (@uom_id IS NULL OR uom_id <> @uom_id);";
        }


        #endregion
    }
    public class AddUpdateSaleUnitReqDTO
    {
        public long? sale_unit_id { get; set; }
        public string sale_unit_name { get; set; }
        public string unit_short_name { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        #region Query

        internal static string sale_unit_insert()
        {
            return $@"INSERT INTO {Tbl.sale_unit}
                    (sale_unit_name,unit_short_name, created_by)
                    VALUES(@sale_unit_name,@unit_short_name, @created_by);";
        }

        internal static string sale_unit_update()
        {
            return $@"UPDATE {Tbl.sale_unit}
                    SET sale_unit_name= @sale_unit_name,unit_short_name = @unit_short_name, is_active = @is_active,
                        deleted_by = @deleted_by, deleted_datetime = @deleted_datetime
                        WHERE sale_unit_id = @sale_unit_id;";
        }


        internal static string sale_unit_select()
        {
            return $@"SELECT sale_unit_id, sale_unit_name,unit_short_name, created_by, created_datetime, deleted_by, deleted_datetime, is_active
                    FROM {Tbl.sale_unit}
                    WHERE  (@sale_unit_name IS NULL OR  @sale_unit_name = '')OR
                    sale_unit_name  LIKE '%'+@sale_unit_name+'%';";
        }
        internal static string Validate_sale_unit_select()
        {
            return $@"SELECT sale_unit_id
                    FROM {Tbl.sale_unit}
                    WHERE sale_unit_name = @sale_unit_name
                    AND (@sale_unit_id IS NULL OR sale_unit_id <> @sale_unit_id);";
        }


        #endregion
    }

    public class AddUpdateManufacturerResDTO
    {
        public long? manufacturer_id { get; set; }
        public string manufacturer_name { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        #region Query

        //Insert Manufacturer
        internal static string manufacturer_insert()
        {
            return $@"INSERT INTO {Tbl.manufacturer}
                               (manufacturer_name,created_by)
                     VALUES (@manufacturer_name,@created_by);";
        }

        //Update Manufacturer
        internal static string manufacturer_update()
        {
            return $@"UPDATE {Tbl.manufacturer}
                     SET manufacturer_name  = @manufacturer_name ,
                         deleted_by = @deleted_by,
                         deleted_datetime = @deleted_datetime,
                         is_active = @is_active
                        WHERE manufacturer_id = @manufacturer_id;";
        }

        //Select Manufacturer
        internal static string manufacturer_select()
        {
            return $@"SELECT  manufacturer_id,manufacturer_name,created_by,created_datetime,deleted_by,deleted_datetime,is_active
                      FROM {Tbl.manufacturer}
                      WHERE (@manufacturer_name IS NULL OR @manufacturer_name='') OR 
                             manufacturer_name LIKE '%' + @manufacturer_name + '%';";
        }


        //Valid Manufacturer 
        internal static string Validate_manufacturer_select()
        {
            return $@"SELECT manufacturer_id
                      FROM {Tbl.manufacturer}
                      WHERE manufacturer_name = @manufacturer_name
                      AND (@manufacturer_id IS NULL OR manufacturer_id <> @manufacturer_id); ";
        }

        #endregion


    }

    //Partner With CHC Pharmacy
    public class AddPartnerDetailsReqDTO
    {
        public long partner_with_id { get; set; }
        public string s1_full_name { get; set; }
        public string s1_mobile_no { get; set; }
        public string s1_email_address { get; set; }
        public string s1_pincode { get; set; }
        public string s1_city { get; set; }
        public string s1_state { get; set; }
        public string s3_professional_background { get; set; }
        public bool s4_currently_operate_any { get; set; }
        public string? s4_name_of_clinic { get; set; }
        public string? s4_specialty { get; set; }
        public string s5_location_details { get; set; }
        public string s6_additional_information { get; set; }

        public bool is_verified { get; set; }
        public long? verified_by { get; set; }
        public DateTime? verified_datetime { get; set; }
        public string verified_remarks { get; set; }
        public long created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }

        public List<types_of_partnership_ReqDTO> types_of_partnership { get; set; }


        #region Query
        internal static string Check_Partner_Already_Exists()
        {
            return $@"SELECT TOP 1 partner_with_id FROM {Tbl.partner_with}
              WHERE created_by = @created_by and is_active = 1";
        }
        internal static string Partner_with_chc_insert()
        {
            return $@"insert into {Tbl.partner_with}
                 (s1_full_name, s1_mobile_no, s1_email_address, s1_pincode, s1_city, s1_state,
                  s3_professional_background, s4_currently_operate_any,
                  s4_name_of_clinic, s4_specialty, s5_location_details,
                  s6_additional_information, is_verified,created_by)
              values 
                 (@s1_full_name, @s1_mobile_no, @s1_email_address, @s1_pincode, @s1_city, @s1_state,
                  @s3_professional_background, @s4_currently_operate_any,
                  @s4_name_of_clinic, @s4_specialty, @s5_location_details,
                  @s6_additional_information, @is_verified , @created_by);";
        }

        internal static string types_of_partnership_trans_insert()
        {
            return $@"insert into {Tbl.types_of_partnership_trans}
                         (partner_with_id, types_of_partnership_id)
                        values(@partner_with_id, @types_of_partnership_id);";
        }
        #endregion
    }


    public class types_of_partnership_ReqDTO
    {
        public long types_of_partnership_id { get; set; }
        public string patnership_name { get; set; }
        public string patnership_desciption { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }

        #region Query
        internal static string Get_Types_Of_Partnership_List()
        {
            return $@"Select * from {Tbl.types_of_partnership} where is_active = 1";
        }
        #endregion
    }



    //Careers 
    public class careers_job_application_ReqDTO
    {
        public string name { get; set; }
        public string email { get; set; }
        public string contactNo { get; set; }
        public string qualification { get; set; }
        public string experience { get; set; }
        public string? currentCTC { get; set; }
        public string gender { get; set; }
        public string currentLocation { get; set; }
        public string jobCategory { get; set; }
        public string? description { get; set; }
        public IFormFile resume { get; set; }
    }

    public class GetNewsReqDTO
    {
        public long? news_id { get; set; }
        public long? news_batch_id { get; set; }
        public bool? is_active { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string? sortColumn { get; set; }
        public string? orderBy { get; set; }

    }
    public class NewsResDTO
    {
        public long news_id { get; set; }
        public Guid? gu_id { get; set; }
        public string title { get; set; }
        public string card_title { get; set; }
        public string description { get; set; }
        public string footer { get; set; }
        public string img_name { get; set; }
        public string? reference_url { get; set; }
        public DateTime? release_date { get; set; }
        public long news_batch_id { get; set; }
        public string? batch_name { get; set; }
        public long created_by { get; set; }
        public long modified_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? modified_datetime { get; set; }
        public bool is_active { get; set; }

        public List<AlbumImgResDTO> album_image_list { get; set; }
    }
    public class AlbumImgResDTO
    {
        public long album_img_id { get; set; }
        public long news_id { get; set; }
        public Guid? gu_id { get; set; }
        public string img_name { get; set; }
        public IFormFile? img_file { get; set; }

        #region Query
        internal static string album_img_insert()
        {
            return $@"INSERT INTO {Tbl.album_img}
            (news_id, img_name, gu_id)
            VALUES(@news_id, @img_name, @gu_id)";
        }

        internal static string album_img_update()
        {
            return $@"UPDATE {Tbl.album_img}
                        SET img_name=@img_name
                        WHERE album_img_id=@album_img_id;";
        }
        internal static string album_img_select()
        {
            return $@"SELECT album_img_id, news_id, img_name
              FROM {Tbl.album_img}
              WHERE news_id = @news_id
              AND album_img_id NOT IN @album_img_ids";
        }

        internal static string album_img_delete()
        {
            return $@"DELETE FROM {Tbl.album_img}
              WHERE news_id = @news_id
              AND album_img_id NOT IN @album_img_ids";
        }

        #endregion
    }

    public class AddUpdateNewsReqDTO
    {
        public long news_id { get; set; }
        public Guid? gu_id { get; set; }
        public string title { get; set; }
        public string card_title { get; set; }
        public string description { get; set; }
        public string footer { get; set; }
        public string? img_name { get; set; }
        public List<AlbumImgResDTO>? album_img { get; set; }
        public string reference_url { get; set; }
        public DateTime? release_date { get; set; }
        public long news_batch_id { get; set; }
        public string? batch_name { get; set; }
        public long created_by { get; set; }
        public long modified_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? modified_datetime { get; set; }
        public bool? is_active { get; set; }

        #region Query

        internal static string news_insert()
        {
            return $@"INSERT INTO {Tbl.news_mast}
                    (gu_id,title,card_title, description, img_name, footer,reference_url, release_date, news_batch_id, created_by)
                    VALUES(@gu_id,@title,@card_title, @description, @img_name,@footer, @reference_url, @release_date, @news_batch_id, @created_by);";
        }
        internal static string news_update()
        {
            return $@"UPDATE {Tbl.news_mast}
                    SET title = @title, card_title = @card_title, description = @description, img_name = @img_name,footer =@footer, reference_url = @reference_url, release_date = @release_date,
                        news_batch_id = @news_batch_id, modified_by = @modified_by,modified_datetime = @modified_datetime, is_active =@is_active
                    WHERE news_id = @news_id;";
        }

        internal static string news_select(GetNewsReqDTO obj)
        {
            string condition = "1 = 1";

            if (obj.news_id.HasValue)
            {
                condition += " AND n.news_id = @news_id";
            }
            if (obj.news_batch_id.HasValue)
            {
                condition += " AND n.news_batch_id = @news_batch_id";
            }
            if (obj.is_active.HasValue)
            {
                condition += " AND n.is_active = @is_active";
            }

            string sortColumn = obj.sortColumn?.ToLower() switch
            {
                "news_id" => "n.news_id",
                "release_date" => "n.release_date",
                "title" => "n.title",
                _ => "n.news_id"
            };

            string orderBy = obj.orderBy?.ToUpper() == "ASC" ? "ASC" : "DESC";

            return $@"
                SELECT COUNT(DISTINCT n.news_id) 
                FROM {Tbl.news_mast} n
                WHERE {condition};

                SELECT
                    n.news_id,
                    n.gu_id,
                    n.title,
                    n.card_title,
                    n.description,
                    n.footer,
                    n.img_name,
                    n.reference_url,
                    n.release_date,
                    n.news_batch_id,
                    nb.batch_name,
                    n.created_by,
                    n.modified_by,
                    n.created_datetime,
                    n.modified_datetime,
                    n.is_active
                FROM {Tbl.news_mast} n
                LEFT JOIN {Tbl.news_batch} nb 
                    ON n.news_batch_id = nb.news_batch_id      
                WHERE {condition}
                ORDER BY {sortColumn} {orderBy}
                OFFSET @offset ROWS 
                FETCH NEXT @pageSize ROWS ONLY;

                SELECT
                    ai.album_img_id,
                    ai.news_id,
                    ai.img_name
                FROM {Tbl.album_img} ai
                INNER JOIN {Tbl.news_mast} n
                    ON ai.news_id = n.news_id
                WHERE {condition.Replace("n.news_id", "ai.news_id")}";
        }



        #endregion
    }

    public class GetNewsBatchResDTO()
    {
        public long news_batch_id { get; set; }
        public string batch_name { get; set; }
        public bool is_active { get; set; }

        #region Query
        internal static string GetNewsList()
        {
            return $@"select news_batch_id,batch_name,is_active from {Tbl.news_batch} where is_active = 1";
        }
        #endregion
    }

}
