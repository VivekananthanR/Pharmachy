using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IToken;
using ClosedXML.Excel;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Home_manager
{
    public class HomeService : IHomeService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDeviceTokenService _deviceTokenService;
        public HomeService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService, IHttpContextAccessor httpContextAccessor, IDeviceTokenService deviceTokenService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _httpContextAccessor = httpContextAccessor;
            _deviceTokenService = deviceTokenService;
        }

        public async Task<ResponseDTO> AddandUpdateCategory(CategoryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.category_id == 0) query = CategoryReqDTO.category_menu_insert(obj);
                else query = CategoryReqDTO.category_menu_update(obj);

                int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> UploadImgCategory(UploadImgReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (Validation.FileValidation(obj.img_file) != null)
                {
                    return new ResponseDTO(false, Validation.FileValidation(obj.img_file));
                }

                var extension = Path.GetExtension(obj.img_file.FileName).ToLowerInvariant();
                var newFileName = obj.gu_id + extension;
                var folderPath = CommonFunctions.FolderPath("Img\\Category");
                string path = await CommonFunctions.InsertImage(obj.img_file, folderPath, newFileName);

                if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                query = UploadImgReqDTO.category_insert();

                var parameters = new
                {
                    Category_id = obj.id,
                    File_path = path.Replace(Directory.GetCurrentDirectory() + "\\", "")
                };

                int a = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.File_Uploaded : ResponseMessage.Failed);


            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);

        }

        public async Task<ResponseDTO> GetCategory()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = CategoryReqDTO.category_menu_select();

                var data = (await _dp.SelectQuery<CategoryReqDTO>(query, connectionString: _config[App.Conn])).ToList();
                if (data.Count > 0)
                {
                    foreach (var item in data)
                    {
                        item.sub_title = await subCategoryTitle(item.category_id);
                    }
                }
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> RemoveCategory(CategoryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = CategoryReqDTO.category_menu_delete(obj);

                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(c > 0, c > 0 ? ResponseMessage.Remove_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddandUpdateSubCategoryTitle(SubCategoryTitleReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.sub_category_title_id == 0) query = SubCategoryTitleReqDTO.sub_category_title_insert(obj);
                else query = SubCategoryTitleReqDTO.sub_category_title_update(obj);

                int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetSubCategoryTitle(long category_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var data = await subCategoryTitle(category_id);
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<SubCategoryTitleReqDTO>> subCategoryTitle(long category_id)
        {
            string query = SubCategoryTitleReqDTO.sub_category_title_select(category_id);
            var data = (await _dp.SelectQuery<SubCategoryTitleReqDTO>(query, connectionString: _config[App.Conn])).ToList();
            if (data.Count > 0)
            {
                foreach (var item in data)
                {
                    item.sub_category = await subCategory(item.sub_category_title_id);
                }
            }
            return data ?? new List<SubCategoryTitleReqDTO>();
        }

        public async Task<ResponseDTO> RemoveSubCategoryTitle(SubCategoryTitleReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = SubCategoryTitleReqDTO.sub_category_title_delete(obj);

                int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Remove_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddandUpdateSubCategory(SubCategoryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.sub_category_id == 0) query = SubCategoryReqDTO.sub_category_insert();
                else query = SubCategoryReqDTO.sub_category_update();

                int a = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> UploadImgSubCategory(UploadImgReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (Validation.FileValidation(obj.img_file) != null)
                {
                    return new ResponseDTO(false, Validation.FileValidation(obj.img_file));
                }

                var extension = Path.GetExtension(obj.img_file.FileName).ToLowerInvariant();
                var newFileName = obj.gu_id + extension;
                var folderPath = CommonFunctions.FolderPath("Img\\Subcategory");
                string path = await CommonFunctions.InsertImage(obj.img_file, folderPath, newFileName);
                if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                query = UploadImgReqDTO.subcategory_insert();
                var parameters = new
                {
                    Sub_category_id = obj.id,
                    File_path = path.Replace(Directory.GetCurrentDirectory() + "\\", "")
                };

                int a = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.File_Uploaded : ResponseMessage.Failed);


            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> GetSubCategory(long sub_category_title_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var data = await subCategory(sub_category_title_id);
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Get_Category_Master()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = $@"SELECT category_id,label_name,img_name
                        FROM {Tbl.category_menu}
                        WHERE category_id NOT IN (3,4)
                        AND is_active =1
                        ORDER BY priority ASC";

                var data = await _dp.SelectQuery<dynamic>(query, connectionString: Ecom_db);

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Get_Main_Sub_Category_Master(long? category_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = $@"SELECT a.sub_category_id,a.label_name,a.img_name, b.category_id
                            FROM {Tbl.sub_category} AS a
                            RIGHT JOIN {Tbl.sub_category_title} AS b
                            ON a.sub_category_title_id = b.sub_category_title_id
                            WHERE main_sub_category_id IS NULL
                            AND a.is_active = 1
                            AND (@category_id IS NULL OR b.category_id = @category_id)
                            ORDER BY a.label_name ASC";

                var data = await _dp.SelectQuery<dynamic>(query, new { category_id = category_id }, Ecom_db);

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Get_Sub_Category_Master(Get_Sub_Category_MasterReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var subCategoryIds = string.Join(",", obj.sub_category_id);

                query = $@"SELECT sub_category_id, label_name, img_name
                           FROM {Tbl.sub_category}
                           WHERE is_active = 1
                           AND main_sub_category_id IS NOT NULL
                           AND main_sub_category_id IN (SELECT value FROM STRING_SPLIT(@sub_category_id, ','))
                           ORDER BY label_name ASC";

                var parameters = new { sub_category_id = subCategoryIds }; // Pass as string
                var data = await _dp.SelectQuery<dynamic>(query, parameters, Ecom_db);

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<SubCategoryReqDTO>> subCategory(long sub_category_title_id)
        {
            string query = SubCategoryReqDTO.sub_category_select(sub_category_title_id);
            var data = (await _dp.SelectQuery<SubCategoryReqDTO>(query, connectionString: _config[App.Conn])).ToList();
            if (data != null && data.Count > 0)
            {
                foreach (var item in data)
                {
                    query = SubCategoryReqDTO.sub_category_select(sub_category_title_id, item.sub_category_id);
                    item.subCategoryList = (await _dp.SelectQuery<SubCategoryReqDTO>(query, connectionString: _config[App.Conn])).ToList();
                }
            }
            return data ?? new List<SubCategoryReqDTO>();
        }

        public async Task<ResponseDTO> RemoveSubCategory(SubCategoryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = SubCategoryReqDTO.sub_category_delete(obj);
                int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Remove_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }




        public async Task<ResponseDTO> GlobalSearch(string searchdata)
        {
            ErrorMessage = string.Empty;
            try
            {
                var names = new List<GlobalSearchResDTO>();

                // Define the SQL queries
                var query = new List<string>{
                    @"SELECT category_id as id, label_name as label, 'Category' as value_type, img_name, routerLink
                      FROM tbl_category_menu
                      WHERE label_name LIKE '%' + @label_name + '%' AND is_active = 1;",

                     @"   SELECT a.sub_category_id as id, a.label_name as label, 'Main_Sub_Category' as value_type, 
                       a.img_name, a.routerLink, c.category_id as categoryId, 
                       a.sub_category_id as mainCategoryId, 
                       a.label_name as mainCategoryName,   
                       0 as subCategoryID
                FROM tbl_sub_category as a
                    LEFT JOIN tbl_sub_category_title as b ON a.sub_category_title_id = b.sub_category_title_id
                    LEFT JOIN tbl_category_menu as c ON b.category_id = c.category_id
                WHERE a.main_sub_category_id IS NULL 
                  AND a.label_name LIKE '%' + @label_name + '%' 
                  AND a.is_active = 1;",

                    @"SELECT a.sub_category_id as id, a.label_name as label, 'Sub_Category' as value_type, 
                   a.img_name, a.routerLink, d.category_id as categoryId, 
                   a.main_sub_category_id as mainCategoryId,
                   b.label_name as mainCategoryName,  
                   a.sub_category_id as subCategoryID
            FROM tbl_sub_category AS a
                LEFT JOIN tbl_sub_category AS b 
                    ON a.main_sub_category_id = b.sub_category_id AND a.main_sub_category_id IS NOT NULL
                LEFT JOIN tbl_sub_category_title as c ON b.sub_category_title_id = c.sub_category_title_id
                LEFT JOIN tbl_category_menu as d ON c.category_id = d.category_id
            WHERE a.main_sub_category_id IS NOT NULL 
              AND a.label_name LIKE '%' + @label_name + '%' 
              AND a.is_active = 1;",


             @"SELECT a.ProductCode as id, 
                         a.ProductName as label, 
                         'Product' as value_type,
                         (SELECT TOP 1 img_name 
                    FROM tbl_product_img
                          WHERE ProductCode = a.ProductCode) as img_name,
                         '' as routerLink,
                         (SELECT TOP 1 b2.sub_category_id 
                          FROM tbl_product_sub_category b2 
                          WHERE b2.ProductCode = a.ProductCode) as subCategoryID,
                         (SELECT TOP 1 e2.category_id 
                          FROM tbl_product_sub_category b3
                              JOIN tbl_sub_category c2 ON b3.sub_category_id = c2.sub_category_id
                              JOIN tbl_sub_category_title d2 ON c2.sub_category_title_id = d2.sub_category_title_id
                              JOIN tbl_category_menu e2 ON d2.category_id = e2.category_id
                          WHERE b3.ProductCode = a.ProductCode) as categoryId
                  FROM tbl_product AS a
                WHERE a.is_active = 1
                    AND (a.ProductName LIKE '%' + @label_name + '%'
                      OR a.ManufacturerName LIKE '%' + @label_name + '%');"




 // Define the SQL queries
            //    var query = new List<string>{
            //        @"SELECT category_id as id, label_name as label, 'Category' as value_type, img_name, routerLink
            //          FROM tbl_category_menu
            //          WHERE label_name LIKE '%' + @label_name + '%' AND is_active = 1;",

            //         @"   SELECT a.sub_category_id as id, a.label_name as label, 'Main_Sub_Category' as value_type, 
            //           a.img_name, a.routerLink, c.category_id as categoryId, 
            //           a.sub_category_id as mainCategoryId, 
            //           a.label_name as mainCategoryName,   
            //           0 as subCategoryID
            //    FROM tbl_sub_category as a
            //        LEFT JOIN tbl_sub_category_title as b ON a.sub_category_title_id = b.sub_category_title_id
            //        LEFT JOIN tbl_category_menu as c ON b.category_id = c.category_id
            //    WHERE a.main_sub_category_id IS NULL 
            //      AND a.label_name LIKE '%' + @label_name + '%' 
            //      AND a.is_active = 1;",

            //        @"SELECT a.sub_category_id as id, a.label_name as label, 'Sub_Category' as value_type, 
            //       a.img_name, a.routerLink, d.category_id as categoryId, 
            //       a.main_sub_category_id as mainCategoryId,
            //       b.label_name as mainCategoryName,  
            //       a.sub_category_id as subCategoryID
            //FROM tbl_sub_category AS a
            //    LEFT JOIN tbl_sub_category AS b 
            //        ON a.main_sub_category_id = b.sub_category_id AND a.main_sub_category_id IS NOT NULL
            //    LEFT JOIN tbl_sub_category_title as c ON b.sub_category_title_id = c.sub_category_title_id
            //    LEFT JOIN tbl_category_menu as d ON c.category_id = d.category_id
            //WHERE a.main_sub_category_id IS NOT NULL 
            //  AND a.label_name LIKE '%' + @label_name + '%' 
            //  AND a.is_active = 1;",

            //    @"SELECT 
            //        a.ProductCode AS id, 
            //        a.ProductName AS label, 
            //        'Product' AS value_type,
            //        pi.img_name,
            //        '' AS routerLink,
            //        psc.sub_category_id AS subCategoryID,
            //        COALESCE(sc.main_sub_category_id, psc.sub_category_id) AS mainCategoryId,
            //        e.category_id AS categoryId

            //    FROM tbl_product AS a

            //    LEFT JOIN (
            //        SELECT ProductCode, MIN(sub_category_id) AS sub_category_id
            //        FROM tbl_product_sub_category
            //        GROUP BY ProductCode
            //    ) psc ON psc.ProductCode = a.ProductCode

            //    LEFT JOIN tbl_sub_category sc 
            //        ON sc.sub_category_id = psc.sub_category_id

            //    LEFT JOIN tbl_sub_category_title sct 
            //        ON sct.sub_category_title_id = COALESCE(
            //            sc.sub_category_title_id,
            //            (SELECT sub_category_title_id 
            //             FROM tbl_sub_category 
            //             WHERE sub_category_id = sc.main_sub_category_id)
            //        )

            //    LEFT JOIN tbl_category_menu e 
            //        ON e.category_id = sct.category_id

            //    LEFT JOIN (
            //        SELECT ProductCode, MIN(img_name) AS img_name
            //        FROM tbl_product_img
            //        GROUP BY ProductCode
            //    ) pi ON pi.ProductCode = a.ProductCode

            //    WHERE a.is_active = 1
            //      AND (
            //        a.ProductName LIKE '%' + @label_name + '%'
            //        OR a.ManufacturerName LIKE '%' + @label_name + '%'
            //      );"
            //    };

                };

                foreach (var que in query)
                {
                    var data = (await _dp.SelectQuery<GlobalSearchResDTO>(que, new { label_name = searchdata?.Trim() }, Ecom_db)).ToList();

                    if (data.Count > 0)
                    {
                        names.AddRange(data);
                    }
                }

                //var randomNames = names.OrderBy(x => Guid.NewGuid()).Take(20).ToList();
                return new ResponseDTO(names.Take(30));

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(searchdata, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetProductList(GetProductListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null)
                    return new ResponseDTO(false, "Invalid request");

                query = GetProductListReqDTO.product_select(obj);

                var (totalCount, data) = await _dp.SelectQueryWithCount<long, ProductList2ResDTO>(query, obj, connectionString: Ecom_db);

                if (data != null && data.Any())
                {
                    foreach (var item in data)
                    {

                        ProductImgReqDTO productimgObj = new ProductImgReqDTO();
                        productimgObj.ProductCode = item.ProductCode;
                        item.productImgReqDTOs = await GetProductImgList(productimgObj);

                        #region
                        //item.productCombinationResDTOs = (await _dp.SelectQuery<ProductCombinationResDTO>(ProductCombinationResDTO.product_combinations_select(),
                        //                                        new { ProductCode = item.ProductCode }, Ecom_db)).ToList();

                        //var combinationList = (await _dp.SelectQuery<ProductCombinationResDTO>(ProductCombinationResDTO.product_combinations_select(),
                        //                                        new { ProductCode = item.ProductCode }, Ecom_db)).ToList();

                        //List<long> combination_id = new List<long>();
                        //List<string> dose = new List<string>();

                        //foreach (var obj_sub in combinationList)
                        //{
                        //    combination_id.Add(obj_sub.combination_id.Value);
                        //    dose.Add(obj_sub.dose);
                        //}
                        //var combination_ids = string.Join(",", combination_id);
                        //var doses = string.Join(",", dose);
                        //query = ProductCombinationListResDTO.product_combinations_select();

                        //item.ProductCombinationListResDTO = (await _dp.SelectQuery<ProductCombinationListResDTO>(query, new { ProductCode = item.ProductCode, dose = doses, combination_id = combination_ids }, Ecom_db)).ToList();


                        //foreach (var comb in item.ProductCombinationListResDTOs)
                        //{
                        //    ProductImgReqDTO productimgObj2 = new ProductImgReqDTO();
                        //    productimgObj2.ProductCode = comb.ProductCode.Value;
                        //    comb.productImgReqDTOs = await GetProductImgList(productimgObj2);
                        //}
                        #endregion

                        query = VariantsResDTO.variants_select();

                        item.variantsResDTOs = (await _dp.SelectQuery<VariantsResDTO>(query, new { ProductCode = item.ProductCode }, Ecom_db)).ToList();

                        foreach (var comb in item.variantsResDTOs)
                        {
                            ProductImgReqDTO productimgObj2 = new ProductImgReqDTO();
                            productimgObj2.ProductCode = comb.ProductCode.Value;
                            comb.productImgReqDTOs = await GetProductImgList(productimgObj2);
                        }

                        query = RelatedProductListResDTO.related_products_select();
                        item.RelatedProductListResDTOs = (await _dp.SelectQuery<RelatedProductListResDTO>(query, new { ProductCode = item.ProductCode }, Ecom_db)).ToList();

                        foreach (var comb in item.RelatedProductListResDTOs)
                        {
                            ProductImgReqDTO productimgObj2 = new ProductImgReqDTO();
                            productimgObj2.ProductCode = comb.ProductCode.Value;
                            comb.productImgReqDTOs = await GetProductImgList(productimgObj2);
                        }


                    }
                }
                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };

                return new ResponseDTO(response);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        //public async Task<ResponseDTO> Get_Product_List_Master(Get_Product_List_Master_ReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {

        //        query = Get_Product_List_Master_ResDTO.product_select(obj);
        //        var (totalCount, data) = await _dp.SelectQueryWithCount<long, Get_Product_List_Master_ResDTO>(query, obj, connectionString: Ecom_db);
        //        if (data != null && data.Any())
        //        {
        //            foreach (var item in data)
        //            {
        //                var categoriesList = (await _dp.SelectQuery<SubCategoryResDTO>(SubCategoryResDTO.sub_category_select(), new { ProductCode = item.ProductCode }, Ecom_db)).ToList();

        //                if (categoriesList != null && categoriesList.Any())
        //                {
        //                    item.categories_id = categoriesList[0].category_id;
        //                }

        //                item.mainSubCategories = categoriesList.GroupBy(x => x.main_sub_category_id).Select(g => new SubCategoryResDTO
        //                {
        //                    category_id = g.Key,
        //                    category_label_name = g.First().category_label_name,
        //                    main_sub_category_id = g.Key,
        //                    main_sub_category_lable_name = g.First().main_sub_category_lable_name
        //                }).ToList();

        //                item.subCategories = categoriesList;

        //                item.featuresResDTOs = (await _dp.SelectQuery<featuresResDTO>(featuresResDTO.product_features_select(), new { ProductCode = item.ProductCode }, Ecom_db)).ToList();
        //                item.productCombinationResDTOs = (await _dp.SelectQuery<ProductCombinationResDTO>(ProductCombinationResDTO.product_combinations_select(), new { ProductCode = item.ProductCode }, Ecom_db)).ToList();

        //                ProductImgReqDTO productimgObj = new ProductImgReqDTO();
        //                productimgObj.ProductCode = item.ProductCode;

        //                item.productImgReqDTOs = await GetProductImgList(productimgObj);
        //            }

        //        }
        //        var response = new
        //        {
        //            totalCount = totalCount,
        //            items = data
        //        };

        //        return new ResponseDTO(response);

        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }
        //    return new ResponseDTO(false, ErrorMessage);
        //}

        public async Task<ResponseDTO> Get_Product_List_Master(Get_Product_List_Master_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = Get_Product_List_Master_ResDTO.product_select(obj);

                var (totalCount, data) = await _dp.SelectQueryWithCount<long, Get_Product_List_Master_ResDTO>(query, obj, connectionString: Ecom_db);

                if (data != null && data.Any())
                {
                    var productCodes = data.Select(x => x.ProductCode).ToList();

                    var allCategoriesTask = _dp.SelectQuery<SubCategoryResDTO>(SubCategoryResDTO.sub_category_select_bulk(), new { ProductCodes = productCodes }, Ecom_db);

                    var allFeaturesTask = _dp.SelectQuery<featuresResDTO>(featuresResDTO.product_features_select_bulk(), new { ProductCodes = productCodes }, Ecom_db);

                    var allCombinationsTask = _dp.SelectQuery<ProductCombinationResDTO>(ProductCombinationResDTO.product_combinations_select_bulk(), new { ProductCodes = productCodes }, Ecom_db);

                    var allImagesTask = GetProductImgListBulk(productCodes);

                    await Task.WhenAll(allCategoriesTask, allFeaturesTask, allCombinationsTask, allImagesTask);

                    var categoriesLookup = (await allCategoriesTask).GroupBy(x => x.ProductCode).ToDictionary(g => g.Key, g => g.ToList());

                    var featuresLookup = (await allFeaturesTask).GroupBy(x => x.ProductCode).ToDictionary(g => g.Key, g => g.ToList());

                    var combinationsLookup = (await allCombinationsTask).GroupBy(x => x.ProductCode ?? 0).ToDictionary(g => g.Key, g => g.ToList());

                    var imagesLookup = await allImagesTask;

                    foreach (var item in data)
                    {
                        var categoriesList = categoriesLookup.TryGetValue(item.ProductCode, out var cats) ? cats : new List<SubCategoryResDTO>();

                        if (categoriesList.Any())
                        {
                            item.categories_id = categoriesList[0].category_id;
                        }

                        item.mainSubCategories = categoriesList.GroupBy(x => x.main_sub_category_id).Select(g => new SubCategoryResDTO
                        {
                            category_id = g.Key,
                            category_label_name = g.First().category_label_name,
                            main_sub_category_id = g.Key,
                            main_sub_category_lable_name = g.First().main_sub_category_lable_name

                        }).ToList();

                        item.subCategories = categoriesList;

                        item.featuresResDTOs = featuresLookup.TryGetValue(item.ProductCode, out var feats) ? feats : new List<featuresResDTO>();

                        item.productCombinationResDTOs = combinationsLookup.TryGetValue(item.ProductCode, out var combos) ? combos : new List<ProductCombinationResDTO>();

                        item.productImgReqDTOs = imagesLookup.TryGetValue(item.ProductCode, out var imgs) ? imgs : new List<ProductImgReqDTO>();
                    }
                }

                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };

                return new ResponseDTO(response);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<byte[]> Get_Product_Excel_Format()
        {
            try
            {
                string query = ProductExcelDTO.Select_Excel_Query();

                var data = (await _dp.SelectQuery<ProductExcelDTO>(query, new { }, Ecom_db)).ToList();

                using var workbook = new XLWorkbook();

                var worksheet = workbook.Worksheets.Add("Products");

                // worksheet.Cell(1, 1).Value = "ProductId";
                worksheet.Cell(1, 1).Value = "ProductCode";
                worksheet.Cell(1, 2).Value = "ProductName";
                worksheet.Cell(1, 3).Value = "MRP";
                worksheet.Cell(1, 4).Value = "SalesPrice";

                int row = 2;

                foreach (var item in data)
                {
                    //  worksheet.Cell(row, 1).Value = item.ProductId;
                    worksheet.Cell(row, 1).Value = item.ProductCode;
                    worksheet.Cell(row, 2).Value = item.ProductName;
                    worksheet.Cell(row, 3).Value = item.MRP;
                    worksheet.Cell(row, 4).Value = item.SalesPrice;

                    row++;
                }
                // Make header bold
                worksheet.Row(1).Style.Font.Bold = true;

                // Auto fit columns
                worksheet.Columns().AdjustToContents();

                // Lock all cells
                worksheet.Cells().Style.Protection.Locked = true;

                // Unlock only MRP column
                worksheet.Range(2, 3, row - 1, 3).Style.Protection.Locked = false;

                // Unlock only SalesPrice column
                worksheet.Range(2, 4, row - 1, 4).Style.Protection.Locked = false;

                // Protect worksheet
                worksheet.Protect();
                using var stream = new MemoryStream();

                workbook.SaveAs(stream);

                return stream.ToArray();
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(new { }, ex.ToString());
                throw;
            }
        }

        public async Task<ResponseDTO> Bulk_Update_Product_Mrp(IFormFile file, long user_id)
        {
            string query;
            try
            {
                if (file == null || file.Length == 0)
                    return new ResponseDTO(false, "Please select an Excel file.");

                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);

                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);

                if (worksheet == null)
                    return new ResponseDTO(false, "Worksheet not found.");

                string[] expectedHeaders =
                                        {
                                            "ProductCode",
                                            "ProductName",
                                            "MRP",
                                            "SalesPrice"
                                        };

                // Validate Header Count
                if (worksheet.Row(1).CellsUsed().Count() != expectedHeaders.Length)
                    return new ResponseDTO(false, "Invalid Excel template.");

                // Validate Header Names
                for (int i = 0; i < expectedHeaders.Length; i++)
                {
                    string actualHeader = worksheet.Cell(1, i + 1).GetString().Trim();

                    if (!actualHeader.Equals(expectedHeaders[i], StringComparison.OrdinalIgnoreCase))
                    {
                        return new ResponseDTO(false,
                            $"Column {i + 1} should be '{expectedHeaders[i]}'. Found '{actualHeader}'.");
                    }
                }

                var rows = worksheet.RowsUsed().Skip(1);

                List<ProductMRPUpdateDTO> updateList = new();

                foreach (var row in rows)
                {
                    if (row.IsEmpty())
                        continue;

                    int rowNo = row.RowNumber();

                    string productCodeText = row.Cell(1).GetString().Trim();
                    string productName = row.Cell(2).GetString().Trim();
                    string mrpText = row.Cell(3).GetString().Trim();
                    string salesPriceText = row.Cell(4).GetString().Trim();

                    // Required Validation

                    ;

                    if (string.IsNullOrWhiteSpace(productCodeText))
                        return new ResponseDTO(false, $"ProductCode is required at row {rowNo}.");

                    if (string.IsNullOrWhiteSpace(productName))
                        return new ResponseDTO(false, $"ProductName is required at row {rowNo}.");

                    if (string.IsNullOrWhiteSpace(mrpText))
                        return new ResponseDTO(false, $"MRP is required at row {rowNo}.");

                    if (string.IsNullOrWhiteSpace(salesPriceText))
                        return new ResponseDTO(false, $"SalesPrice is requires at row {rowNo}.");

                    // Validate ProductCode

                    if (!long.TryParse(productCodeText, out long productCode))
                        return new ResponseDTO(false, $"Invalid ProductCode at row {rowNo}.");

                    // Validate MRP

                    if (!decimal.TryParse(mrpText, out decimal mrp))
                        return new ResponseDTO(false, $"Invalid MRP at row {rowNo}.");

                    if (mrp <= 0)
                        return new ResponseDTO(false, $"MRP should be greater than 0 at row {rowNo}.");

                    // Validate SalesPrice

                    if (!decimal.TryParse(salesPriceText, out decimal salesPrice))
                        return new ResponseDTO(false, $"Invalid SalesPrice at row {rowNo}.");

                    if (salesPrice <= 0)
                        return new ResponseDTO(false, $"SalesPrice should be greater than 0 at row {rowNo}.");

                    // Check Product Exists

                    bool isExists = await Check_Product(productCode);

                    if (!isExists)
                    {
                        return new ResponseDTO(false,
                            $"ProductCode '{productCode}' not found at row {rowNo}.");
                    }

                    // Store for Update

                    updateList.Add(new ProductMRPUpdateDTO
                    {
                        ProductCode = productCode,
                        MRP = mrp,
                        SalesPrice = salesPrice
                    });
                }

                if (updateList.Count == 0)
                    return new ResponseDTO(false, "No records found.");

                query = ProductMRPUpdateDTO.Update_Mrp_Query();

                foreach (var item in updateList)
                {
                    await _dp.Execute(query, item, Ecom_db);
                }

                query = $@"INSERT INTO tbl_product_mrp_log (updated_product,created_by) VALUES (@updated_product,@created_by)";
                await _dp.Execute(query, new { updated_product = updateList.Count, created_by = user_id }, Ecom_db);

                return new ResponseDTO(true, "MRP Updated Successfully.");
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(new { }, ex.ToString());
                return new ResponseDTO(false, ResponseMessage.Please_Try_Again);
            }
        }
        public async Task<bool> Check_Product(long productCode)
        {
            string query = $@" SELECT ProductId FROM {Tbl.product} WHERE ProductCode=@ProductCode";

            var data = (await _dp.SelectQuery<Get_Product_List_Master_ResDTO>(query, new { ProductCode = productCode }, Ecom_db)).ToList();
            if (data.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        //Recently Added Products STORE / UPDATE
        public async Task<ResponseDTO> Get_Recent_View_Product(RecentlyViewedReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var user = _httpContextAccessor.HttpContext?.User;

                if (user == null)
                    return new ResponseDTO(false, ResponseMessage.UnAuthorized);

                var patientIdClaim = user.FindFirst("id")?.Value;

                if (string.IsNullOrEmpty(patientIdClaim))
                    return new ResponseDTO(false, ResponseMessage.UnAuthorized);

                long patient_id = Convert.ToInt64(patientIdClaim);

                string patientCheckQuery = $@"SELECT COUNT(1)
                                                FROM {Tbl.patients}
                                                WHERE patient_id = @patient_id";

                int count = await _dp.Execute(patientCheckQuery, new { patient_id }, Ecom_db);

                if (count == 0)
                {
                    return new ResponseDTO(false, "Invalid patient");
                }
                ;

                string upsertQuery = $@"
                                        IF EXISTS (
                                            SELECT 1 FROM {Tbl.recently_view_product}
                                            WHERE patient_id = @patient_id AND ProductCode = @ProductCode
                                        )
                                        BEGIN
                                            UPDATE {Tbl.recently_view_product}
                                            SET viewed_datetime = GETDATE()
                                            WHERE patient_id = @patient_id AND ProductCode = @ProductCode
                                        END
                                        ELSE
                                        BEGIN
                                            INSERT INTO {Tbl.recently_view_product} (patient_id, ProductCode)
                                            VALUES (@patient_id, @ProductCode)
                                        END";

                await _dp.Execute(upsertQuery, new { patient_id = patient_id, ProductCode = obj.ProductCode }, Ecom_db);

                query = RecentlyViewedProductResDTO.RecentlyViewedProducts();

                var items = (await _dp.SelectQuery<RecentlyViewedProductResDTO>(query, new { patient_id, ProductCode = obj.ProductCode }, Ecom_db)).ToList();

                var response = new
                {
                    totalCount = items.Count,
                    items = items
                };

                return new ResponseDTO(response);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        // BUY-IT-AGAIN Product list
        public async Task<ResponseDTO> GetBuyItAgainProducts()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var user = _httpContextAccessor.HttpContext?.User;

                if (user?.Identity?.IsAuthenticated != true)
                    return new ResponseDTO(false, ResponseMessage.UnAuthorized);

                var patientIdClaim = user.FindFirst("id")?.Value;

                if (!long.TryParse(patientIdClaim, out long patient_id))
                    return new ResponseDTO(false, ResponseMessage.UnAuthorized);

                query = BuyItAgainProductResDTO.buy_it_again_select();

                var items = (await _dp.SelectQuery<BuyItAgainProductResDTO>(query, new { patient_id = patient_id }, Ecom_db)).ToList();

                var response = new
                {
                    totalCount = items.Count,
                    items = items
                };
                return new ResponseDTO(response);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        //Sidebar Filter
        public async Task<ResponseDTO> GetSidebarFilter(SidebarFilterReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null || obj.sub_category_title_id <= 0)
                    return new ResponseDTO(false, "Invalid sub_category_title_id");


                obj.main_sub_category_id =
                    (obj.main_sub_category_id_list != null && obj.main_sub_category_id_list.Any(x => x > 0))
                        ? string.Join(",", obj.main_sub_category_id_list.Where(x => x > 0).Distinct())
                        : null;

                obj.sub_category_id =
                    (obj.sub_category_id_list != null && obj.sub_category_id_list.Any(x => x > 0))
                        ? string.Join(",", obj.sub_category_id_list.Where(x => x > 0).Distinct())
                        : null;

                obj.dosage_id =
                    (obj.dosage_id_list != null && obj.dosage_id_list.Any(x => x > 0))
                        ? string.Join(",", obj.dosage_id_list.Where(x => x > 0).Distinct())
                        : null;

                obj.manufacturerName =
                    (obj.manufacturerName_list != null && obj.manufacturerName_list.Any(x => !string.IsNullOrWhiteSpace(x)))
                        ? string.Join("|", obj.manufacturerName_list
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .Select(x => x.Trim().ToUpper())
                            .Distinct())
                        : null;

                var finalRes = new SidebarFilterResDTO();
                var cat = new SidebarCategoryTitleDTO { sub_category_title_id = obj.sub_category_title_id };


                query = SidebarCategoryTitleDTO.TitleTotalProducts();
                cat.product_count = (await _dp.SelectQuery<long>(query, obj, Ecom_db)).FirstOrDefault();


                query = SidebarCategoryTitleDTO.MainCategoriesWithCount();
                var mains = (await _dp.SelectQuery<MainCategoryFilterDTO>(query, obj, Ecom_db)).ToList();


                var selectedMainIds = obj.main_sub_category_id_list?.Where(x => x > 0).ToHashSet() ?? new HashSet<long>();
                foreach (var main in mains)
                {
                    main.is_selected = selectedMainIds.Contains(main.sub_category_id);
                }


                List<SubCategoryFilterDTO> allSubs = new();
                if (selectedMainIds.Any())
                {

                    var objForAllSubs = new SidebarFilterReqDTO
                    {
                        sub_category_title_id = obj.sub_category_title_id,
                        main_sub_category_id = obj.main_sub_category_id,
                        sub_category_id = null,
                        dosage_id = obj.dosage_id,
                        manufacturerName = obj.manufacturerName
                    };

                    query = SidebarCategoryTitleDTO.SubCategoriesWithCount();
                    allSubs = (await _dp.SelectQuery<SubCategoryFilterDTO>(query, objForAllSubs, Ecom_db)).ToList();


                    var selectedSubIds = obj.sub_category_id_list?.Where(x => x > 0).ToHashSet() ?? new HashSet<long>();
                    foreach (var sub in allSubs)
                    {
                        sub.is_selected = selectedSubIds.Contains(sub.sub_category_id);
                    }
                }


                var subsByMain = allSubs
                    .Where(x => x.main_sub_category_id.HasValue)
                    .GroupBy(x => x.main_sub_category_id!.Value)
                    .ToDictionary(g => g.Key, g => g.ToList());


                foreach (var m in mains)
                {
                    m.sub_categories = subsByMain.TryGetValue(m.sub_category_id, out var list)
                        ? list
                        : new List<SubCategoryFilterDTO>();
                }

                cat.main_categories = mains;
                finalRes.category = cat;


                query = SidebarDosageDTO.DosageWithCount();
                finalRes.dosages = (await _dp.SelectQuery<SidebarDosageDTO>(query, obj, Ecom_db)).ToList();


                query = SidebarBrandDTO.BrandsWithCount();
                finalRes.brands = (await _dp.SelectQuery<SidebarBrandDTO>(query, obj, Ecom_db)).ToList();

                return new ResponseDTO(finalRes);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        //Filter Product List

        public async Task<ResponseDTO> FilterProductList(ProductFilterReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {


                obj.sortColumn = (obj.sortColumn ?? "").Trim();
                obj.orderBy = (obj.orderBy ?? "").Trim().ToUpper();

                if (obj.sortColumn != "Price" && obj.sortColumn != "ProductName")
                    obj.sortColumn = "ProductName";

                if (obj.orderBy != "ASC" && obj.orderBy != "DESC")
                    obj.orderBy = "ASC";

                if (obj == null || obj.sub_category_title_id <= 0)
                    return new ResponseDTO(false, "Invalid sub_category_title_id");

                obj.main_sub_category_id = (obj.main_sub_category_id_list?.Any(x => x > 0) == true)
                     ? string.Join(",", obj.main_sub_category_id_list.Where(x => x > 0).Distinct())
                     : null;

                obj.sub_category_id = (obj.sub_category_id_list?.Any(x => x > 0) == true)
                    ? string.Join(",", obj.sub_category_id_list.Where(x => x > 0).Distinct())
                    : null;

                obj.dosage_id = (obj.dosage_id_list?.Any(x => x > 0) == true)
                    ? string.Join(",", obj.dosage_id_list.Where(x => x > 0).Distinct())
                    : null;


                obj.manufacturer_names = (obj.manufacturer_names_list?.Any(x => !string.IsNullOrWhiteSpace(x)) == true)
                    ? string.Join("|", obj.manufacturer_names_list
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x.Trim().ToUpper())
                        .Distinct())
                    : null;


                query = ProductFilterReqDTO.ProductListWithCount(obj);

                var (totalCount, data) = await _dp.SelectQueryWithCount<long, ProductListItemDTO>(
                    query, obj, Ecom_db
                );
                if (data != null && data.Any())
                {
                    foreach (var item in data)
                    {
                        ProductImgReqDTO productimgObj = new ProductImgReqDTO();
                        productimgObj.ProductCode = item.ProductCode;
                        item.productImgReqDTOs = await GetProductImgList(productimgObj);
                    }
                }


                var res = new PagedResultDTO<ProductListItemDTO>
                {
                    totalCount = totalCount,
                    items = data?.ToList() ?? new List<ProductListItemDTO>()
                };

                return new ResponseDTO(res);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> SearchProductList(SearchProductListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = SearchProductListReqDTO.product_select(obj);

                var (totalCount, data) = await _dp.SelectQueryWithCount<long, SearchProductListResDTO>(query, obj, Ecom_db);
                if (data != null && data.Any())
                {
                    foreach (var item in data)
                    {
                        ProductImgReqDTO productimgObj = new ProductImgReqDTO();
                        productimgObj.ProductCode = item.ProductCode;
                        item.productImgReqDTOs = await GetProductImgList(productimgObj);
                    }
                }
                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };


                return new ResponseDTO(response);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }



        public async Task<ProductList2ResDTO> GetProductListObj(GetProductListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetProductListReqDTO.product_select();

                var data = (await _dp.SelectQuery<ProductList2ResDTO>(query, obj, Ecom_db)).FirstOrDefault();

                if (data != null)
                {
                    ProductImgReqDTO productimgObj = new ProductImgReqDTO();
                    productimgObj.ProductCode = data.ProductCode;
                    data.productImgReqDTOs = await GetProductImgList(productimgObj);
                }

                return data;
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ProductList2ResDTO();
        }



        public async Task<ResponseDTO> AddUpdateProductImg(List<ProductImgReqDTO> obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                int changed = 0;
                foreach (var item in obj)
                {
                    if (Validation.FileValidation(item.img_file) != null)
                    {
                        return new ResponseDTO(false, Validation.FileValidation(item.img_file));
                    }
                    if (item.product_img_id == 0)
                    {
                        query = ProductImgReqDTO.product_img_insert();
                        item.product_img_id = await _dp.ExecuteAndGetId(query, item, Ecom_db);
                    }

                    var extension = Path.GetExtension(item.img_file.FileName).ToLowerInvariant();
                    var newFileName = item.ProductCode + "_" + item.product_img_id + extension;
                    var folderPath = CommonFunctions.FolderPath("Img\\Product_img");
                    string path = await CommonFunctions.InsertImage(item.img_file, folderPath, newFileName);
                    if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                    item.img_name = path.Replace(Directory.GetCurrentDirectory() + "\\", "");

                    query = ProductImgReqDTO.IMG_product_img_update();
                    changed = await _dp.Execute(query, item, Ecom_db);
                }

                return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.File_Uploaded : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<List<ProductImgReqDTO>> GetProductImgList(ProductImgReqDTO obj)
        {
            string query = ProductImgReqDTO.product_img_select();
            var data = (await _dp.SelectQuery<ProductImgReqDTO>(query, obj, Ecom_db)).ToList();
            return data;
        }

        public async Task<Dictionary<long, List<ProductImgReqDTO>>> GetProductImgListBulk(List<long> productCodes)
        {
            string query = ProductImgReqDTO.product_img_select_bulk();
            var data = (await _dp.SelectQuery<ProductImgReqDTO>(query, new { ProductCodes = productCodes }, Ecom_db)).ToList();
            return data.GroupBy(x => x.ProductCode).ToDictionary(g => g.Key, g => g.ToList());
        }
        public async Task<ResponseDTO> AddandUpdateSettings(AddandUpdateSettingsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.setting_legal_id == 0) query = AddandUpdateSettingsReqDTO.settings_legal_insert();
                else query = AddandUpdateSettingsReqDTO.settings_legal_update(obj);

                var parameters = new
                {
                    SettingLegalId = obj.setting_legal_id,
                    LegalLabel = obj.legal_label,
                    Description = obj.description,
                    Priority = obj.priority
                };


                int a = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetSettings()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddandUpdateSettingsReqDTO.settings_legal_select();
                var data = (await _dp.SelectQuery<AddandUpdateSettingsReqDTO>(query, connectionString: _config[App.Conn])).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> RemoveSettings(AddandUpdateSettingsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddandUpdateSettingsReqDTO.settings_legal_delete(obj);
                int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Remove_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Update_Live_Product_Detailes(List<long> ProductCode)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (ProductCode == null || ProductCode.Count == 0) return new ResponseDTO(false, "No product codes provided.");

                query = Add_and_Update_Product_Approve_MasterReqDTO.update_product_approve_status();
                int result = await _dp.Execute(query, new { ProductCode = ProductCode.Distinct().ToList() }, Ecom_db);

                if (result > 0) return new ResponseDTO(result > 0, result > 0 ? ResponseMessage.Updated_Successfully : ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(ProductCode, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);

        }


        public async Task<ResponseDTO> Add_and_Update_Product_Master(Add_and_Update_Product_MasterReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.ProductCode == 0)
                {
                    query = Add_and_Update_Product_MasterReqDTO.product_insert();
                    long newProductId = Convert.ToInt64(await _dp.ExecuteAndGetId(query, obj, Ecom_db));

                    if (newProductId > 0)
                    {
                        query = $@"UPDATE {Tbl.product}
                            SET ProductCode = @ProductCode
                            WHERE ProductId = @ProductId;";

                        await _dp.Execute(query, new
                        {
                            ProductCode = newProductId,
                            ProductId = newProductId
                        }, Ecom_db);

                        obj.ProductCode = newProductId;
                    }
                    else
                    {
                        return new ResponseDTO(false, "Failed to insert product");
                    }

                    if (obj.sub_category != null && obj.sub_category.Count > 0 &&
                        obj.main_sub_category != null && obj.main_sub_category.Count > 0)
                    {
                        var subCatIds = string.Join(",", obj.sub_category);
                        var mainCatIds = string.Join(",", obj.main_sub_category);

                        query = $@"SELECT DISTINCT sub_category_id 
                           FROM {Tbl.sub_category}
                           WHERE sub_category_id IN (SELECT value FROM STRING_SPLIT(@sub_cat_ids, ','))
                           AND main_sub_category_id IN (SELECT value FROM STRING_SPLIT(@main_cat_ids, ','))
                           AND is_active = 1";

                        var validSubCats = (await _dp.SelectQuery<long>(query,
                            new
                            {
                                sub_cat_ids = subCatIds,
                                main_cat_ids = mainCatIds
                            },
                            Ecom_db)).ToList();

                        if (validSubCats.Count != obj.sub_category.Count)
                        {
                            var invalidIds = obj.sub_category.Except(validSubCats).ToList();
                            return new ResponseDTO(false, $"Sub-categories {string.Join(", ", invalidIds)} do not belong to the selected main categories");
                        }
                    }

                    if (obj.sub_category != null && obj.sub_category.Count > 0)
                    {
                        List<product_sub_category_ReqDTO> psc_list = new List<product_sub_category_ReqDTO>();
                        foreach (var category in obj.sub_category)
                        {
                            product_sub_category_ReqDTO psc_obj = new product_sub_category_ReqDTO
                            {
                                ProductCode = obj.ProductCode,
                                sub_category_id = category,
                                created_by = obj.created_by
                            };
                            psc_list.Add(psc_obj);
                        }
                        query = Add_and_Update_Product_MasterReqDTO.product_sub_category_insert();
                        await _dp.Execute(query, psc_list, Ecom_db);
                    }

                    if (obj.featuresResDTOs != null && obj.featuresResDTOs.Count > 0)
                    {
                        foreach (var feature in obj.featuresResDTOs)
                        {
                            feature.ProductCode = obj.ProductCode;
                        }

                        query = Add_and_Update_Product_MasterReqDTO.product_features_insert();
                        await _dp.Execute(query, obj.featuresResDTOs, Ecom_db);
                    }

                    if (obj.productCombinationResDTOs != null && obj.productCombinationResDTOs.Count > 0)
                    {
                        foreach (var combination in obj.productCombinationResDTOs)
                        {
                            combination.ProductCode = obj.ProductCode;
                        }

                        query = Add_and_Update_Product_MasterReqDTO.product_combinations_insert();
                        await _dp.Execute(query, obj.productCombinationResDTOs, Ecom_db);
                    }

                    if (obj.productimgReqDTOs != null && obj.productimgReqDTOs.Count > 0)
                    {
                        await insertImages(obj.productimgReqDTOs, obj.ProductCode);
                    }

                    return new ResponseDTO(true, "Product Saved");
                }
                else
                {

                    query = Add_and_Update_Product_MasterReqDTO.product_update();
                    await _dp.Execute(query, obj, Ecom_db);

                    if (obj.sub_category != null && obj.sub_category.Count > 0)
                    {
                        if (obj.main_sub_category != null && obj.main_sub_category.Count > 0)
                        {
                            var subCatIds = string.Join(",", obj.sub_category);
                            var mainCatIds = string.Join(",", obj.main_sub_category);

                            query = $@"
                                    SELECT DISTINCT sub_category_id 
                                    FROM {Tbl.sub_category}
                                    WHERE is_active = 1
                                    AND (
                                        -- Child of selected main
                                        (
                                            sub_category_id IN (
                                                SELECT TRY_CAST(value AS BIGINT)
                                                FROM STRING_SPLIT(@sub_cat_ids, ',')
                                                WHERE TRY_CAST(value AS BIGINT) IS NOT NULL
                                            )
                                            AND main_sub_category_id IN (
                                                SELECT TRY_CAST(value AS BIGINT)
                                                FROM STRING_SPLIT(@main_cat_ids, ',')
                                                WHERE TRY_CAST(value AS BIGINT) IS NOT NULL
                                            )
                                        )
                                        OR
                                        -- OR it's a main category itself
                                        (
                                            sub_category_id IN (
                                                SELECT TRY_CAST(value AS BIGINT)
                                                FROM STRING_SPLIT(@sub_cat_ids, ',')
                                                WHERE TRY_CAST(value AS BIGINT) IS NOT NULL
                                            )
                                            AND sub_category_id IN (
                                                SELECT TRY_CAST(value AS BIGINT)
                                                FROM STRING_SPLIT(@main_cat_ids, ',')
                                                WHERE TRY_CAST(value AS BIGINT) IS NOT NULL
                                            )
                                            AND main_sub_category_id IS NULL
                                        )
                                    )";

                            var validSubCats = (await _dp.SelectQuery<long>(query,
                                new { sub_cat_ids = subCatIds, main_cat_ids = mainCatIds },
                                Ecom_db)).ToList();

                            if (validSubCats.Count != obj.sub_category.Count)
                            {
                                var invalidIds = obj.sub_category.Except(validSubCats).ToList();
                                return new ResponseDTO(false, $"Sub-categories {string.Join(", ", invalidIds)} do not belong to the selected main categories");
                            }
                        }
                    }

                    if (obj.sub_category != null && obj.sub_category.Count > 0)
                    {
                        var subCategoryIds = string.Join(",", obj.sub_category);
                        query = Add_and_Update_Product_MasterReqDTO.product_sub_category_delete();
                        await _dp.Execute(query, new { ProductCode = obj.ProductCode, sub_category = subCategoryIds }, Ecom_db);

                        foreach (var sub_category_id in obj.sub_category)
                        {
                            query = $@"SELECT * FROM {Tbl.product_sub_category}
                                WHERE ProductCode = @ProductCode
                                AND sub_category_id = @sub_category_id";

                            var exists = (await _dp.SelectQuery<dynamic>(query,
                                new { ProductCode = obj.ProductCode, sub_category_id = sub_category_id },
                                Ecom_db)).Any();

                            if (!exists)
                            {
                                product_sub_category_ReqDTO psc_obj = new product_sub_category_ReqDTO
                                {
                                    ProductCode = obj.ProductCode,
                                    sub_category_id = sub_category_id,
                                    created_by = obj.created_by
                                };

                                query = Add_and_Update_Product_MasterReqDTO.product_sub_category_insert();
                                await _dp.Execute(query, psc_obj, Ecom_db);
                            }
                        }
                    }

                    if (obj.featuresResDTOs != null && obj.featuresResDTOs.Count > 0)
                    {
                        List<long> feature_id = new List<long>();

                        foreach (var feature in obj.featuresResDTOs)
                        {
                            feature.ProductCode = obj.ProductCode;

                            if (feature.features_id != 0)
                            {
                                query = Add_and_Update_Product_MasterReqDTO.product_features_update();
                                await _dp.Execute(query, feature, Ecom_db);
                                feature_id.Add(feature.features_id);
                            }
                            else
                            {
                                query = Add_and_Update_Product_MasterReqDTO.product_features_insert();
                                var feature_id_exe = await _dp.ExecuteAndGetId(query, feature, Ecom_db);
                                feature_id.Add(feature_id_exe);
                            }
                        }

                        var feature_ids = string.Join(",", feature_id);
                        query = Add_and_Update_Product_MasterReqDTO.product_features_delete();
                        await _dp.Execute(query, new { ProductCode = obj.ProductCode, features_id = feature_ids }, Ecom_db);
                    }

                    if (obj.productCombinationResDTOs != null && obj.productCombinationResDTOs.Count > 0)
                    {
                        List<long> keepCombinationIds = new();

                        foreach (var combination in obj.productCombinationResDTOs)
                        {
                            combination.ProductCode = obj.ProductCode;

                            if (combination.combination_id.HasValue && combination.combination_id.Value > 0)
                            {
                                query = Add_and_Update_Product_MasterReqDTO.product_combination_update();
                                int rowsAffected = await _dp.Execute(query, combination, Ecom_db);

                                if (rowsAffected == 0)
                                {
                                    query = Add_and_Update_Product_MasterReqDTO.product_combinations_insert();
                                    await _dp.Execute(query, combination, Ecom_db);
                                }

                                keepCombinationIds.Add(combination.combination_id.Value);
                            }
                        }

                        var combination_ids = string.Join(",", keepCombinationIds);

                        query = Add_and_Update_Product_MasterReqDTO.product_combinations_delete();
                        await _dp.Execute(query, new { ProductCode = obj.ProductCode, combination_id = combination_ids }, Ecom_db);
                    }


                    if (obj.productimgReqDTOs != null && obj.productimgReqDTOs.Count > 0)
                    {
                        List<long> product_img_ids = new List<long>();
                        int valueIndex = 0;

                        foreach (var img in obj.productimgReqDTOs)
                        {
                            if (img.product_img_id != 0)
                            {
                                int value = ++valueIndex;
                                query = $@"UPDATE {Tbl.product_img}
                                    SET priority = @priority
                                    WHERE product_img_id = @product_img_id";

                                await _dp.Execute(query, new { priority = value, product_img_id = img.product_img_id }, Ecom_db);
                                product_img_ids.Add(img.product_img_id);
                            }
                        }


                        var product_params = new
                        {
                            ProductCode = obj.ProductCode,
                            product_img_ids = product_img_ids.Any() ? product_img_ids : new List<long> { 0 }
                        };

                        var data = (await _dp.SelectQuery<dynamic>(Add_and_Update_Product_MasterReqDTO.product_img_select(), product_params, Ecom_db)).ToList();

                        if (data.Count > 0)
                        {
                            foreach (var item in data)
                            {
                                var imagePath = Path.Combine(
                                    Directory.GetCurrentDirectory(),
                                    item.img_name
                                );

                                try
                                {
                                    Console.WriteLine($"Deleting image: {imagePath}");
                                    CommonFunctions.DeleteImage(imagePath);
                                    Console.WriteLine($"Image deleted successfully: {imagePath}");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Image deletion failed: {imagePath}");
                                    Console.WriteLine(ex.ToString());
                                    throw;
                                }
                            }

                            await _dp.Execute(Add_and_Update_Product_MasterReqDTO.product_img_delete(), product_params, Ecom_db);
                        }


                        //if (data.Count > 0)
                        //{
                        //    foreach (var item in data)
                        //    {
                        //        var imagePath = Path.Combine(Directory.GetCurrentDirectory(), item.img_name);

                        //        CommonFunctions.DeleteImage(imagePath);
                        //    }

                        //    await _dp.Execute(Add_and_Update_Product_MasterReqDTO.product_img_delete(), product_params, Ecom_db);
                        //}

                        var newImages = obj.productimgReqDTOs.Where(x => x.product_img_id == 0).ToList();
                        if (newImages.Count > 0)
                        {
                            await insertImages(newImages, obj.ProductCode);
                        }
                    }

                    return new ResponseDTO(true, "Product Updated");
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.Message.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<bool> insertImages2(List<productimgReqDTO> productimgReqDTOs, long ProductCode)
        {
            List<ProductImgReqDTO> pir_list = new List<ProductImgReqDTO>();
            for (int i = 0; i < productimgReqDTOs.Count; i++)
            {
                var productImg = productimgReqDTOs[i];

                if (string.IsNullOrWhiteSpace(productImg.img_name))
                {
                    Console.WriteLine($"⚠️ Skipping image for ProductCode {ProductCode}: Empty or Null Base64 String");
                    continue;
                }

                string base64String = productImg.img_name;

                string mimeType = "image/jpeg";
                string fileExtension = ".jpg";

                var match = Regex.Match(base64String, @"^data:(image\/[a-zA-Z0-9.+-]+);base64,");
                if (match.Success)
                {
                    mimeType = match.Groups[1].Value;
                    base64String = base64String.Substring(match.Value.Length); // Remove prefix
                }

                // Map MIME type to file extension
                var mimeToExtensionMap = new Dictionary<string, string>
                                {
                                    { "image/png", ".png" },
                                    { "image/jpeg", ".jpg" },
                                    { "image/jpg", ".jpg" },
                                    { "image/gif", ".gif" },
                                    { "image/webp", ".webp" },
                                    { "image/svg+xml", ".svg" }
                                };

                if (mimeToExtensionMap.TryGetValue(mimeType, out string ext))
                {
                    fileExtension = ext;
                }

                byte[] imageBytes;

                try
                {
                    imageBytes = Convert.FromBase64String(base64String);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"❌ Invalid Base64 format for ProductCode {ProductCode}: {ex.Message}");
                    continue; // Skip this entry
                }

                // Convert Byte Array to Stream (without using 'using' to keep the stream open)
                var stream = new MemoryStream(imageBytes);

                // Create IFormFile from MemoryStream
                IFormFile imageFile = new FormFile(stream, 0, imageBytes.Length, "file", $"ProductImage_{ProductCode}_{i + 1}{fileExtension}")
                {
                    Headers = new HeaderDictionary(),
                    ContentType = mimeType
                };

                ProductImgReqDTO productImgReqDTO = new ProductImgReqDTO
                {
                    product_img_id = 0,
                    ProductCode = ProductCode,
                    img_file = imageFile, // Assign the dynamic IFormFile object
                    priority = productimgReqDTOs[i].priority
                };

                pir_list.Add(productImgReqDTO);
            }

            await AddUpdateProductImg(pir_list);

            return true;
        }

        public async Task<bool> insertImages(
    List<productimgReqDTO> productimgReqDTOs,
    long ProductCode)
        {
            List<ProductImgReqDTO> pir_list = new();
            List<MemoryStream> streams = new();

            try
            {
                for (int i = 0; i < productimgReqDTOs.Count; i++)
                {
                    var productImg = productimgReqDTOs[i];

                    if (string.IsNullOrWhiteSpace(productImg.img_name))
                        continue;

                    string base64String = productImg.img_name;
                    string mimeType = "image/jpeg";
                    string fileExtension = ".jpg";

                    var match = Regex.Match(
                        base64String,
                        @"^data:(image\/[a-zA-Z0-9.+-]+);base64,"
                    );

                    if (match.Success)
                    {
                        mimeType = match.Groups[1].Value;
                        base64String = base64String.Substring(match.Length);
                    }

                    var mimeToExtensionMap = new Dictionary<string, string>
            {
                { "image/png", ".png" },
                { "image/jpeg", ".jpg" },
                { "image/jpg", ".jpg" },
                { "image/gif", ".gif" },
                { "image/webp", ".webp" },
                { "image/svg+xml", ".svg" }
            };

                    if (mimeToExtensionMap.TryGetValue(mimeType, out var ext))
                        fileExtension = ext;

                    byte[] imageBytes;

                    try
                    {
                        imageBytes = Convert.FromBase64String(base64String);
                    }
                    catch (FormatException)
                    {
                        continue;
                    }

                    var stream = new MemoryStream(imageBytes);
                    streams.Add(stream);

                    IFormFile imageFile = new FormFile(
                        stream,
                        0,
                        imageBytes.Length,
                        "file",
                        $"ProductImage_{ProductCode}_{i + 1}{fileExtension}"
                    )
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = mimeType
                    };

                    pir_list.Add(new ProductImgReqDTO
                    {
                        product_img_id = 0,
                        ProductCode = ProductCode,
                        img_file = imageFile,
                        priority = productImg.priority
                    });
                }

                if (pir_list.Count > 0)
                    await AddUpdateProductImg(pir_list);

                return true;
            }
            finally
            {
                foreach (var stream in streams)
                    stream.Dispose();
            }
        }



        public async Task<ResponseDTO> Add_and_Update_Product_Approve_Master(Add_and_Update_Product_Approve_MasterReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.product_approve_status == "Product live")
                {
                    obj.is_active = true;
                    ErrorMessage = "Product Approved";
                }
                else
                {
                    obj.is_active = false;
                    ErrorMessage = "Product Rejected";
                }

                query = Add_and_Update_Product_Approve_MasterReqDTO.update();
                await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(true, ErrorMessage);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Add_and_Update_suppliers_mast(Add_and_Update_suppliers_mastReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var data = await Get_Suppliers_mast_by_id();
                if (data.Where(x => x.supplier_name == obj.supplier_name && (obj.supplier_id == null || obj.supplier_id != x.supplier_id)).Any())
                {
                    return new ResponseDTO(false, "Supplier Name Already Exists");
                }
                if (obj.supplier_id == null)
                {
                    query = Add_and_Update_suppliers_mastReqDTO.suppliers_mast_insert();
                    await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(true, "Supplier Added Successfully");
                }
                else
                {
                    query = Add_and_Update_suppliers_mastReqDTO.suppliers_mast_update();
                    await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(true, (obj.is_active == false ? "Supplier Deleted Successfully" : "Supplier Updated Successfully"));
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Get_Suppliers_mast()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await Get_Suppliers_mast_by_id());
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<Add_and_Update_suppliers_mastReqDTO>> Get_Suppliers_mast_by_id()
        {
            string query = Add_and_Update_suppliers_mastReqDTO.suppliers_mast_select();
            var data = (await _dp.SelectQuery<Add_and_Update_suppliers_mastReqDTO>(query, connectionString: Ecom_db)).ToList();
            return data;
        }

        public async Task<ResponseDTO> Add_and_Update_customer_communication(Add_and_Update_customer_communicationReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var data = await Get_customer_communication_by_id();
                if (data.Where(x => x.description == obj.description && (obj.customer_communication_id == null || obj.customer_communication_id != x.customer_communication_id)).Any())
                {
                    return new ResponseDTO(false, "Already Exists");
                }

                if (obj.customer_communication_id == null)
                {

                    query = Add_and_Update_customer_communicationReqDTO.customer_communication_insert();
                    await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(true, "Added Successfully");
                }
                else
                {

                    query = Add_and_Update_customer_communicationReqDTO.customer_communication_update();
                    await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(true, (obj.is_active == false ? "Deleted Successfully" : "Updated Successfully"));
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Get_customer_communication()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await Get_customer_communication_by_id());
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<Add_and_Update_customer_communicationReqDTO>> Get_customer_communication_by_id()
        {
            string query = Add_and_Update_customer_communicationReqDTO.customer_communication_select();
            var data = (await _dp.SelectQuery<Add_and_Update_customer_communicationReqDTO>(query, connectionString: Ecom_db)).ToList();
            return data;
        }


        #region EMR
        public async Task<ResponseDTO> EMRAppointmentDetails(EMR_AppointmentDetailsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = EMR_AppointmentDetailsReqDTO.EMR_book_appointment_select(obj);
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, EMR_AppointmentDetailsResDTO>(query, obj, EMR_db);

                if (data != null && data.Any())
                {
                    foreach (var item in data)
                    {
                        // Get appointment dates for each item
                        query = AppointmentDateReqDTO.EMR_appointment_date_select();
                        var param = new { appointment_id = item.appointment_id };

                        var appointmentDates = await _dp.SelectQuery<AppointmentDateReqDTO>(query, param, EMR_db);
                        item.appointment_Dates = appointmentDates?.ToList() ?? new List<AppointmentDateReqDTO>();
                    }
                }

                // Create the response with total count and items
                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };


                return new ResponseDTO(response, false);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        #endregion

        public async Task<ResponseDTO> AddUpdateCombination(AddUpdateCombinationReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                obj.combination_name = obj.combination_name.ToUpper().Trim();
                if ((await _dp.SelectQuery<dynamic>(AddUpdateCombinationReqDTO.Validate_combination_select(), obj, Ecom_db)).Any())
                {
                    return new ResponseDTO(false, "Combination Name Already Exists");
                }


                if (obj.combination_id == null || obj.combination_id == 0)
                {
                    obj.combination_id = null;
                    query = AddUpdateCombinationReqDTO.combination_insert();
                }
                else
                {
                    query = AddUpdateCombinationReqDTO.combination_update();
                    if (obj.is_active == false)
                    {
                        obj.deleted_by = obj.created_by;
                        obj.deleted_datetime = DateTime.Now;
                    }
                    else
                    {
                        obj.deleted_by = null;
                        obj.deleted_datetime = null;
                    }
                }
                int a = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? (obj.combination_id == null ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetCombinationList(AddUpdateCombinationReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdateCombinationReqDTO.combination_select();
                var data = (await _dp.SelectQuery<AddUpdateCombinationReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddUpdateDosage(AddUpdateDosageReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                obj.dosage_name = obj.dosage_name.ToUpper().Trim();
                if ((await _dp.SelectQuery<dynamic>(AddUpdateDosageReqDTO.Validate_dosage_select(), obj, Ecom_db)).Any())
                {
                    return new ResponseDTO(false, "Dosage Name Already Exists");
                }

                if (obj.dosage_id == null || obj.dosage_id == 0)
                {
                    obj.dosage_id = null;
                    query = AddUpdateDosageReqDTO.dosage_insert();
                }
                else
                {
                    query = AddUpdateDosageReqDTO.dosage_update();
                    if (obj.is_active == false)
                    {
                        obj.deleted_by = obj.created_by;
                        obj.deleted_datetime = DateTime.Now;
                    }
                    else
                    {
                        obj.deleted_by = null;
                        obj.deleted_datetime = null;
                    }
                }
                int a = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? (obj.dosage_id == null ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetDosageList(AddUpdateDosageReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdateDosageReqDTO.dosage_select();
                var data = (await _dp.SelectQuery<AddUpdateDosageReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddUpdateDose(AddUpdateDoseReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                obj.dose_name = obj.dose_name.ToUpper().Trim();
                if ((await _dp.SelectQuery<dynamic>(AddUpdateDoseReqDTO.Validate_dose_select(), obj, Ecom_db)).Any())
                {
                    return new ResponseDTO(false, "Dose Name Already Exists");
                }

                if (obj.dose_id == null || obj.dose_id == 0)
                {
                    obj.dose_id = null;
                    query = AddUpdateDoseReqDTO.dose_insert();
                }
                else
                {
                    query = AddUpdateDoseReqDTO.dose_update();
                    if (obj.is_active == false)
                    {
                        obj.deleted_by = obj.created_by;
                        obj.deleted_datetime = DateTime.Now;
                    }
                    else
                    {
                        obj.deleted_by = null;
                        obj.deleted_datetime = null;
                    }
                }
                int a = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? (obj.dose_id == null ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetDoseList(AddUpdateDoseReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdateDoseReqDTO.dose_select();
                var data = (await _dp.SelectQuery<AddUpdateDoseReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddUpdateUOM(AddUpdateUOMReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                obj.uom_name = obj.uom_name.ToUpper().Trim();
                if ((await _dp.SelectQuery<dynamic>(AddUpdateUOMReqDTO.Validate_uom_select(), obj, Ecom_db)).Any())
                {
                    return new ResponseDTO(false, "UOM Name Already Exists");
                }
                if (obj.uom_id == null || obj.uom_id == 0)
                {
                    obj.uom_id = null;
                    query = AddUpdateUOMReqDTO.uom_insert();
                }
                else
                {
                    query = AddUpdateUOMReqDTO.uom_update();
                    if (obj.is_active == false)
                    {
                        obj.deleted_by = obj.created_by;
                        obj.deleted_datetime = DateTime.Now;
                    }
                    else
                    {
                        obj.deleted_by = null;
                        obj.deleted_datetime = null;
                    }
                }
                int a = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? (obj.uom_id == null ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> GetUOMList(AddUpdateUOMReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdateUOMReqDTO.uom_select();
                var data = (await _dp.SelectQuery<AddUpdateUOMReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddUpdateSaleUnit(AddUpdateSaleUnitReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {


                if ((await _dp.SelectQuery<dynamic>(AddUpdateSaleUnitReqDTO.Validate_sale_unit_select(), obj, Ecom_db)).Any())
                {
                    return new ResponseDTO(false, "Sale Unit Name Already Exists");
                }
                else if (string.IsNullOrWhiteSpace(obj.sale_unit_name))
                {

                    return new ResponseDTO(false, "Sale Unit Name is required");
                }
                else if (string.IsNullOrWhiteSpace(obj.unit_short_name))
                {
                    return new ResponseDTO(false, "Unit Short Name is required");
                }

                if (obj.sale_unit_id == null || obj.sale_unit_id == 0)
                {

                    obj.sale_unit_name = obj.sale_unit_name.ToUpper().Trim();

                    //obj.sale_unit_id = null;
                    query = AddUpdateSaleUnitReqDTO.sale_unit_insert();
                }
                else
                {

                    query = AddUpdateSaleUnitReqDTO.sale_unit_update();
                    if (obj.is_active == false)
                    {
                        obj.deleted_by = obj.created_by;
                        obj.deleted_datetime = DateTime.Now;
                    }
                    else
                    {
                        obj.deleted_by = null;
                        obj.deleted_datetime = null;
                    }
                }
                int a = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? (obj.sale_unit_id == null ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetSaleUnitList(AddUpdateSaleUnitReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdateSaleUnitReqDTO.sale_unit_select();
                var data = (await _dp.SelectQuery<AddUpdateSaleUnitReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> AddUpdateManufacturer(AddUpdateManufacturerResDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                if ((await _dp.SelectQuery<dynamic>(AddUpdateManufacturerResDTO.Validate_manufacturer_select(), obj, Ecom_db)).Any())
                {
                    return new ResponseDTO(false, "Manufacturer Name Already Exists");
                }

                if (obj.manufacturer_id == null || obj.manufacturer_id == 0)
                {
                    if (string.IsNullOrWhiteSpace(obj.manufacturer_name))
                    {
                        return new ResponseDTO(false, "Manufacturer Name is required");
                    }

                    obj.manufacturer_name = obj.manufacturer_name.ToUpper().Trim();
                    query = AddUpdateManufacturerResDTO.manufacturer_insert();
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(obj.manufacturer_name))
                    {
                        return new ResponseDTO(false, "Manufacturer Name is required");
                    }
                    query = AddUpdateManufacturerResDTO.manufacturer_update();
                    if (obj.is_active == false)
                    {
                        obj.deleted_by = obj.created_by;
                        obj.deleted_datetime = DateTime.Now;
                    }
                    else
                    {
                        obj.deleted_by = null;
                        obj.deleted_datetime = null;

                    }
                }
                int a = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? (obj.manufacturer_id == null ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetManufacturerList(AddUpdateManufacturerResDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdateManufacturerResDTO.manufacturer_select();
                var data = (await _dp.SelectQuery<AddUpdateManufacturerResDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Add_Partner_With_Chc(AddPartnerDetailsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null) return new ResponseDTO(false, "Invalid Request");

                query = AddPartnerDetailsReqDTO.Check_Partner_Already_Exists();
                var existing = await _dp.SelectQuery<AddPartnerDetailsReqDTO>(
                                    query,
                                    new { created_by = obj.created_by },
                                    Ecom_db);

                if (existing.Any())
                    return new ResponseDTO(false, "You have already submitted partner details.");


                query = AddPartnerDetailsReqDTO.Partner_with_chc_insert();

                obj.partner_with_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                string pTypes = "Not Specified";

                if (obj.types_of_partnership != null && obj.types_of_partnership.Any())
                {
                    var ids = obj.types_of_partnership.Select(x => x.types_of_partnership_id).ToList();

                    var fetchNamesTask = _dp.SelectQuery<types_of_partnership_ReqDTO>(
                        $@"SELECT patnership_name FROM {Tbl.types_of_partnership}
                              WHERE types_of_partnership_id IN @ids",
                        new { ids }, Ecom_db);

                    var transQuery = AddPartnerDetailsReqDTO.types_of_partnership_trans_insert();

                    var bulkParams = obj.types_of_partnership
                        .Select(type => new
                        {
                            partner_with_id = obj.partner_with_id,
                            types_of_partnership_id = type.types_of_partnership_id
                        }).ToList();

                    var insertTask = Task.WhenAll(
                        bulkParams.Select(p => _dp.Execute(transQuery, p, Ecom_db))
                    );


                    await Task.WhenAll(fetchNamesTask, insertTask);

                    var typeNames = await fetchNamesTask;
                    pTypes = typeNames != null && typeNames.Any()
                        ? string.Join(", ", typeNames.Select(x => x.patnership_name))
                        : "Not Specified";
                }

                //string managerEmail = "rvivekanathan@chcgroup.in";//Test
                string managerEmail = "kandeepan@chcgroup.in";//Live
                string ccEmail = "panand@chcgroup.in";
                string managerSubject = $"New Partner Alert: {obj.s1_full_name} from {obj.s1_city}";
                string managerBody = BuildManagerMailBody(obj, pTypes);

                string userSubject = "Thank You for Registering as a CHC Partner!";
                string userBody = BuildUserMailBody(obj, pTypes);

                await Task.WhenAll(
                               _deviceTokenService.SendEmail(managerEmail, managerSubject, managerBody, true, ccEmail),
                               _deviceTokenService.SendEmail(obj.s1_email_address, userSubject, userBody, true)
                              );

                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        private string BuildManagerMailBody(AddPartnerDetailsReqDTO obj, string pTypes)
        {
            return $@"

            <div style='font-family:Arial,sans-serif;
                        border:1px solid #e0e0e0;
                        padding:20px;
                        border-radius:12px;
                        background-color:#f9f9f9;
                        max-width:650px;
                        margin:0 auto;'>

                <!-- Header -->
                <div style='display:flex;
                            align-items:center;
                            gap:15px;
                            border-bottom:2px solid #D33339;
                            padding-bottom:15px;
                            margin-bottom:20px;'>

                    <img src='https://chcpharmacy.com/assets/images/logos/Pharmacy_logo.svg'
                         alt='CHC Pharmacy Logo'
                         style='height:55px;width:auto;'>

                    <h2 style='color:#D33339;margin:0;'>
                        New Partner Registration
                    </h2>
                </div>

                <p style='font-size:14px;color:#333;'>
                    Dear Sir,
                </p>

                <p style='font-size:14px;color:#333;'>
                    A new partnership request has been received.
                </p>

                <table style='width:100%;
                              border-collapse:collapse;
                              font-size:14px;
                              background:#fff;
                              border-radius:10px;
                              overflow:hidden;'>

                    <tr>
                        <td style='padding:12px;
                                   background:#f3f3f3;
                                   width:35%;
                                   font-weight:bold;
                                   border-bottom:1px solid #eee;'>
                            Partner Name
                        </td>

                        <td style='padding:12px;
                                   border-bottom:1px solid #eee;'>
                            {obj.s1_full_name}
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:12px;
                                   background:#fafafa;
                                   font-weight:bold;
                                   border-bottom:1px solid #eee;'>
                            Mobile Number
                        </td>

                        <td style='padding:12px;
                                   border-bottom:1px solid #eee;'>
                            {obj.s1_mobile_no}
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:12px;
                                   background:#f3f3f3;
                                   font-weight:bold;
                                   border-bottom:1px solid #eee;'>
                            Email Address
                        </td>

                        <td style='padding:12px;
                                   border-bottom:1px solid #eee;
                                   color:#0066cc;
                                   word-break:break-word;'>
                            {obj.s1_email_address}
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:12px;
                                   background:#fafafa;
                                   font-weight:bold;
                                   border-bottom:1px solid #eee;'>
                            Location
                        </td>

                        <td style='padding:12px;
                                   border-bottom:1px solid #eee;
                                   word-break:break-word;'>
                            {obj.s1_city}, {obj.s1_state} - {obj.s1_pincode}
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:12px;
                                   background:#f3f3f3;
                                   font-weight:bold;
                                   border-bottom:1px solid #eee;'>
                            Types Of Partnership
                        </td>

                        <td style='padding:12px;
                                   border-bottom:1px solid #eee;'>
                            {pTypes}
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:12px;
                                   background:#fafafa;
                                   font-weight:bold;
                                   border-bottom:1px solid #eee;'>
                            Professional Background
                        </td>

                        <td style='padding:12px;
                                   border-bottom:1px solid #eee;'>
                            {obj.s3_professional_background}
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:12px;
                                   background:#f3f3f3;
                                   font-weight:bold;
                                   border-bottom:1px solid #eee;'>
                            Currently Operating Any Clinic
                        </td>

                        <td style='padding:12px;
                                   border-bottom:1px solid #eee;'>
                            {(obj.s4_currently_operate_any
                                 ? "<span style='color:green;font-weight:bold;'>Yes</span>"
                                 : "<span style='color:red;font-weight:bold;'>No</span>")}
                        </td>
                    </tr>

                    {(string.IsNullOrWhiteSpace(obj.s4_name_of_clinic) ? "" : $@"

                    <tr>
                        <td style='padding:12px;
                                   background:#fafafa;
                                   font-weight:bold;
                                   border-bottom:1px solid #eee;'>
                            Clinic Name
                        </td>

                        <td style='padding:12px;
                                   border-bottom:1px solid #eee;'>
                            {obj.s4_name_of_clinic}
                        </td>
                    </tr>

                    <tr>
                        <td style='padding:12px;
                                   background:#f3f3f3;
                                   font-weight:bold;
                                   border-bottom:1px solid #eee;'>
                            Specialty
                        </td>

                        <td style='padding:12px;
                                   border-bottom:1px solid #eee;'>
                            {obj.s4_specialty}
                        </td>
                    </tr>
                    ")}

                    <tr>
                        <td style='padding:12px;
                                   background:#fafafa;
                                   font-weight:bold;'>
                            Location Details
                        </td>

                        <td style='padding:12px;
                                   word-break:break-word;'>
                            {obj.s5_location_details}
                        </td>
                    </tr>

                </table>

                <div style='background:#fff;
                            padding:15px;
                            margin-top:18px;
                            border-radius:10px;
                            word-break:break-word;'>

                    <b style='color:#D33339;'>Additional Information</b>

                    <p style='margin-top:10px;
                              color:#555;
                              line-height:1.6;'>
                        {obj.s6_additional_information}
                    </p>
                </div>

                <hr style='border:0;
                           height:1px;
                           background:#ddd;
                           margin:25px 0;'>

            </div>";
        }

        private string BuildUserMailBody(AddPartnerDetailsReqDTO obj, string pTypes)
        {
            return $@"
<div style='font-family: Arial, sans-serif; border: 1px solid #e0e0e0; padding: 20px; border-radius: 12px; background-color: #f9f9f9; max-width: 600px; margin: 0 auto;'>
    
    <!-- Header with Logo -->
    <div style='display: flex; align-items: center; gap: 15px; border-bottom: 2px solid #D33339; padding-bottom: 15px; margin-bottom: 20px;'>
        <img src='https://chcpharmacy.com/assets/images/logos/Pharmacy_logo.svg' 
             alt='CHC Pharmacy Logo' 
             style='height: 50px; width: auto;'
             onerror='this.style.display=""none""'>
        <h2 style='color: #D33339; margin: 0; margin-left:10px'>Thank You for Your Interest!</h2>
    </div>

    <p style='font-size: 14px; color: #333;'>Dear <b>{obj.s1_full_name}</b>,</p>
    
    <p style='font-size: 14px; color: #333;'>Thank you for submitting your partnership request with <b>CHC Pharmacy</b>. We truly appreciate your interest in collaborating with us.</p>
    
    <div style='background-color: #e8f5e9; padding: 15px; border-radius: 8px; margin: 15px 0; border-left: 4px solid #4CAF50;'>
        <p style='margin: 0; font-size: 14px; color: #2e7d32;'>
            <b>✅ Your registration has been received successfully!</b>
        </p>
    </div>

    <h3 style='color: #D33339; font-size: 16px; margin-top: 20px;'>What Happens Next?</h3>
    
    <table style='width: 100%; border-collapse: collapse; font-size: 14px; margin: 10px 0;'>
        <tr>
            <td style='padding: 8px 0;'><b>1️⃣ Review Process</b></td>
            <td style='padding: 8px 0;'>Our team will review your application within 2-3 business days</td>
        </tr>
        <tr>
            <td style='padding: 8px 0;'><b>2️⃣ Verification Call</b></td>
            <td style='padding: 8px 0;'>We'll contact you at <b>{obj.s1_mobile_no}</b> for verification</td>
        </tr>
        <tr>
            <td style='padding: 8px 0;'><b>3️⃣ Partnership Confirmation</b></td>
            <td style='padding: 8px 0;'>You'll receive an official partnership agreement via email</td>
        </tr>
    </table>

    <div style='background-color: #fff3e0; padding: 12px; border-radius: 8px; margin: 15px 0; border-left: 4px solid #FF9800;'>
        <b>📌 Your Registration Details Summary:</b><br>
        <span style='font-size: 13px; color: #555;'>
        • Partnership Type: {pTypes}<br>
        • Professional Background: {obj.s3_professional_background}<br>
        • Location: {obj.s1_city}, {obj.s1_state}
        </span>
    </div>
        <p style='font-size:14px; color:#333; line-height:1.6;'>
            If you have any questions, please feel free to reach out to our partnership team at 
    
            <a href='mailto:chcsupport@chcpharmacy.com'
               style='color:#D33339; text-decoration:none; font-weight:bold;'>
                chcsupport@chcpharmacy.com
            </a>

            or call us at 

            <a href='tel:+917430033003'
               style='color:#D33339; text-decoration:none; font-weight:bold;'>
                +91 74-3003-3003
            </a>.
        </p>
    <hr style='border: 0; height: 1px; background: #ddd; margin: 20px 0;'>
    
    <p style='font-size: 12px; color: gray; text-align: center;'>
        Thank you for choosing CHC Pharmacy!<br>
        <i>Together, let's make healthcare better.</i>
    </p>
</div>";
        }

        public async Task<ResponseDTO> Get_Types_Of_Partnership(long id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddPartnerDetailsReqDTO.Check_Partner_Already_Exists();
                var existing = await _dp.SelectQuery<AddPartnerDetailsReqDTO>(query, new { created_by = id }, Ecom_db);

                if (existing != null && existing.Any())
                    return new ResponseDTO(false, "You have already submitted partner details.");

                query = types_of_partnership_ReqDTO.Get_Types_Of_Partnership_List();
                var result = (await _dp.SelectQuery<types_of_partnership_ReqDTO>(query, connectionString: Ecom_db)).ToList();

                return new ResponseDTO(new
                {
                    is_already_submitted = existing.Any(),
                    types_of_partnership = result
                });
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Send_Careers_Application(careers_job_application_ReqDTO obj)
        {
            try
            {
                if (obj == null) return new ResponseDTO(false, "Invalid Requset");

                var smtpHost = _config["CareersEmailSettings:Host"];
                var smtpPort = int.Parse(_config["CareersEmailSettings:Port"]);
                var smtpUser = _config["CareersEmailSettings:Username"];
                var smtpPass = _config["CareersEmailSettings:Password"];
                var smtpMail = _config["CareersEmailSettings:HREmail"];
                var smtpCCMail = _config["CareersEmailSettings:CCEmail"];


                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(smtpUser, smtpPass),
                    EnableSsl = true
                };

                var hr_mail = new MailMessage
                {
                    From = new MailAddress(smtpUser, "CHC Pharmacy - Careers"),
                    Subject = $"New Job Application - {obj.name}",
                    IsBodyHtml = true,
                    Body = BuildHREmailBody(obj)
                };

                hr_mail.To.Add(smtpMail);

                if (!string.IsNullOrWhiteSpace(smtpCCMail))
                {
                    hr_mail.CC.Add(smtpCCMail);
                }

                if (obj.resume != null && obj.resume.Length > 0)
                {
                    var stream = obj.resume.OpenReadStream();
                    var attachment = new Attachment(stream, obj.resume.FileName, obj.resume.ContentType);
                    hr_mail.Attachments.Add(attachment);
                }
                await client.SendMailAsync(hr_mail);


                var user_mail = new MailMessage
                {
                    From = new MailAddress(smtpUser, "CHC Pharmacy - Careers"),
                    Subject = $"Thank You Fro Applying!",
                    IsBodyHtml = true,
                    Body = BuildUserConfirmationBody(obj)
                };

                user_mail.To.Add(obj.email);
                await client.SendMailAsync(user_mail);

                return new ResponseDTO(true, "Application submitted successfully.");

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        private string BuildHREmailBody(careers_job_application_ReqDTO obj)
        {
            return $@"<!DOCTYPE html>
                        <html lang=""en"">
                        <head>
                            <meta charset=""UTF-8"">
                            <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                            <title>New Job Application Received</title>
                        </head>
                        <body style=""margin: 0; padding: 0; font-family: Arial, Helvetica, sans-serif; background-color: #f4f4f4;"">
                            <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color: #f4f4f4; padding: 20px 0;"">
                                <tr>
                                    <td align=""center"">
                                        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background-color: #ffffff; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1);"">
                    
                                            <!-- Header with Logo -->
                                            <tr>
                                                <td style=""padding: 30px 30px 20px 30px; text-align: center; border-bottom: 3px solid #2c7da0;"">
                                                    <img src=""https://chcpharmacy.com/assets/images/logos/Pharmacy_logo.svg"" alt=""CHC Pharmacy Logo"" width=""180"" style=""display: block; margin: 0 auto;"">
                                                    <h2 style=""color: #2c7da0; margin: 15px 0 5px 0;"">New Job Application Received</h2>
                                                    <p style=""color: #666666; font-size: 14px;"">Please review the candidate details below</p>
                                                </td>
                                            </tr>

                                            <!-- Candidate Details -->
                                            <tr>
                                                <td style=""padding: 30px;"">
                                                    <table width=""100%"" cellpadding=""8"" cellspacing=""0"">
                                                        <tr>
                                                            <td colspan=""2"" style=""padding-bottom: 15px;"">
                                                                <h3 style=""color: #2c7da0; margin: 0;"">Candidate Information</h3>
                                                            </td>
                                                        </tr>
                                
                                                        <tr>
                                                            <td width=""35%"" style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Full Name:</strong>
                                                            </td>
                                                            <td width=""65%"" style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px; color: #555555;"">
                                                                {obj.name}
                                                            </td>
                                                        </tr>
                                
                                                        <tr>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Email Address:</strong>
                                                            </td>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px; color: #555555;"">
                                                                <a href=""mailto:{obj.email}"" style=""color: #2c7da0; text-decoration: none;"">{obj.email}</a>
                                                            </td>
                                                        </tr>
                                
                                                        <tr>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Contact Number:</strong>
                                                            </td>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px; color: #555555;"">
                                                                {obj.contactNo}
                                                            </td>
                                                        </tr>
                                
                                                        <tr>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Gender:</strong>
                                                            </td>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px; color: #555555;"">
                                                                {obj.gender}
                                                            </td>
                                                        </tr>
                                
                                                        <tr>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Qualification:</strong>
                                                            </td>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px; color: #555555;"">
                                                                {obj.qualification}
                                                            </td>
                                                        </tr>
                                
                                                        <tr>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Experience:</strong>
                                                            </td>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px; color: #555555;"">
                                                                {obj.experience}
                                                            </td>
                                                        </tr>
                                                        {(string.IsNullOrEmpty(obj.currentCTC) ? "" : $@"
                                                        <tr>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Current CTC:</strong>
                                                            </td>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px; color: #555555;"">
                                                                {obj.currentCTC}
                                                            </td>
                                                        </tr>
                                                        ")}
                                
                                                        <tr>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Current Location:</strong>
                                                            </td>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px; color: #555555;"">
                                                                {obj.currentLocation}
                                                            </td>
                                                        </tr>
                                
                                                        <tr>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Job Category:</strong>
                                                            </td>
                                                            <td style=""border-bottom: 1px solid #eeeeee; padding: 12px 8px; color: #555555;"">
                                                                {obj.jobCategory}
                                                            </td>
                                                        </tr>
                                                        {(string.IsNullOrEmpty(obj.description) ? "" : $@"
                                                        <tr>
                                                            <td style=""vertical-align: top; padding: 12px 8px;"">
                                                                <strong style=""color: #333333;"">Description/Cover Letter:</strong>
                                                            </td>
                                                            <td style=""padding: 12px 8px; color: #555555;"">
                                                                {obj.description}
                                                            </td>
                                                        </tr>
                                                        ")}
                                                    </table>
                            
                                                    <!-- Resume Attachment Note -->
                                                    <div style=""background-color: #f8f9fa; padding: 15px; margin-top: 20px; border-radius: 5px; border-left: 4px solid #2c7da0;"">
                                                        <strong style=""color: #2c7da0;"">📎 Resume Attached:</strong>
                                                        <p style=""margin: 8px 0 0 0; color: #555555; font-size: 13px;"">
                                                            The candidate's resume has been uploaded with this application. Please find the attached file.
                                                        </p>
                                                    </div>
                                                </td>
                                            </tr>                                 
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </body>
                        </html>";
        }

        private string BuildUserConfirmationBody(careers_job_application_ReqDTO obj)
        {
            return $@" <!DOCTYPE html>
                            <html lang=""en"">
                            <head>
                                <meta charset=""UTF-8"">
                                <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                                <title>Application Confirmation - CHC Pharmacy</title>
                            </head>
                            <body style=""margin: 0; padding: 0; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f7f9fc;"">
                                <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color: #f7f9fc; padding: 30px 0;"">
                                    <tr>
                                        <td align=""center"">
                                            <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background-color: #ffffff; border-radius: 16px; box-shadow: 0 4px 6px rgba(0,0,0,0.05); overflow: hidden;"">
                    
                                                <!-- Simple Header -->
                                                <tr>
                                                    <td style=""padding: 35px 30px; text-align: center; border-bottom: 3px solid #2c7da0;"">
                                                        <img src=""https://chcpharmacy.com/assets/images/logos/Pharmacy_logo.svg"" alt=""CHC Pharmacy"" width=""150"" style=""display: block; margin: 0 auto;"">
                           
                                                    </td>
                                                </tr>
                    
                                                <tr>
                                                    <td style=""padding: 30px;"">
                                                        <h2 style=""color: #1f2937; margin: 0 0 10px 0;"">Thank You, {obj.name}!</h2>
                                                        <p style=""color: #6b7280; line-height: 1.5; margin: 0 0 20px 0;"">Your application for the position of <strong>{obj.jobCategory}</strong> has been successfully submitted.</p>

                                                        <hr style=""border: none; border-top: 1px solid #e5e7eb; margin: 25px 0;"">
                            
                                                        <h3 style=""color: #1f2937; font-size: 16px; margin: 0 0 15px 0;"">🔍 What happens next?</h3>
                                                        <ul style=""margin: 0 0 20px 0; padding-left: 20px; color: #6b7280;"">
                                                            <li style=""margin-bottom: 10px;"">Our team will review your application</li>
                                                            <li style=""margin-bottom: 10px;"">Shortlisted candidates will be contacted within 5-7 days</li>
                                                            <li>Keep an eye on your email for updates</li>
                                                        </ul>
                                                       
                                                        <div style=""text-align: center; margin-top: 30px;"">
                                                            <a href=""https://chcpharmacy.com/careers"" style=""display: inline-block; background-color: #2c7da0; color: white; text-decoration: none; padding: 12px 28px; border-radius: 6px; font-weight: 500;"">View Career Opportunities</a>
                                                        </div>
                                                    </td>
                                                </tr>
                    
                                                <tr>
                                                    <td style=""padding: 20px 30px; background-color: #f9fafb; text-align: center; border-top: 1px solid #e5e7eb;"">
                                                        <p style=""margin: 0; color: #9ca3af; font-size: 12px;"">
                                                            CHC Pharmacy | Building healthier communities together
                                                        </p>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </body>
                            </html>";
        }


        public async Task<ResponseDTO> AddUpdateNews(AddUpdateNewsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null)
                    return new ResponseDTO(false, "Invalid request");

                if (obj.news_id == 0 && !string.IsNullOrWhiteSpace(obj.img_name)
                             && obj.img_name.StartsWith("data:image"))
                {
                    obj.gu_id = Guid.NewGuid();
                    obj.img_name = await CommonFunctions.SaveBase64Image(
                        obj.img_name, Path.Combine("Img", "News"), obj.gu_id.Value);
                }
                if (obj.news_id == 0)
                {
                    query = AddUpdateNewsReqDTO.news_insert();
                    var newsId = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    if (newsId > 0 && obj.album_img != null && obj.album_img.Count > 0)
                    {
                        await insertImages(obj.album_img, newsId);
                    }
                    return new ResponseDTO(newsId > 0,
                        newsId > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(obj.img_name) && obj.img_name.StartsWith("data:image"))
                    {

                        var existingNews = (await _dp.SelectQuery<AddUpdateNewsReqDTO>(
                            $"SELECT img_name,gu_id FROM {Tbl.news_mast} WHERE news_id = @news_id",
                            new { obj.news_id }, Ecom_db)).FirstOrDefault();

                        if (existingNews != null && !string.IsNullOrWhiteSpace(existingNews.img_name))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), existingNews.img_name);
                            CommonFunctions.DeleteImage(oldFilePath);
                        }
                        if (obj.gu_id == null || obj.gu_id == Guid.Empty)
                        {
                            obj.gu_id = existingNews?.gu_id ?? Guid.NewGuid();
                        }

                        obj.img_name = await CommonFunctions.SaveBase64Image(
                            obj.img_name, Path.Combine("Img", "News"), obj.gu_id);
                    }

                    obj.modified_by = obj.created_by;
                    obj.modified_datetime = DateTime.Now;

                    query = AddUpdateNewsReqDTO.news_update();
                    var changed = await _dp.Execute(query, obj, Ecom_db);

                    if (obj.album_img != null)
                    {
                        List<long> album_img_ids = new List<long>();

                        foreach (var img in obj.album_img)
                        {
                            if (img.album_img_id != 0)
                            {
                                if (!string.IsNullOrWhiteSpace(img.img_name)
                                    && img.img_name.StartsWith("data:image"))
                                {
                                    await _dp.Execute(
                                        AlbumImgResDTO.album_img_update(),
                                        new { album_img_id = img.album_img_id, img_name = img.img_name },
                                        Ecom_db);
                                }
                                album_img_ids.Add(img.album_img_id);
                            }
                        }

                        var album_params = new
                        {
                            news_id = obj.news_id,
                            album_img_ids = album_img_ids.Any() ? album_img_ids : new List<long> { 0 }
                        };

                        var removedImages = (await _dp.SelectQuery<dynamic>(
                            AlbumImgResDTO.album_img_select(), album_params, Ecom_db)).ToList();

                        if (removedImages.Count > 0)
                        {
                            foreach (var item in removedImages)
                            {
                                var imagePath = Path.Combine(Directory.GetCurrentDirectory(), item.img_name);
                                CommonFunctions.DeleteImage(imagePath);
                            }

                            await _dp.Execute(
                                AlbumImgResDTO.album_img_delete(), album_params, Ecom_db);
                        }

                        var newImages = obj.album_img.Where(x => x.album_img_id == 0).ToList();
                        if (newImages.Count > 0)
                        {
                            await insertImages(newImages, obj.news_id);
                        }
                    }

                    return new ResponseDTO(changed >= 0,
                        changed >= 0 ? ResponseMessage.Updated_Successfully : ResponseMessage.Failed);
                }

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<bool> insertImages(List<AlbumImgResDTO> albumImgResDTOs, long news_id)
        {
            List<AlbumImgResDTO> pir_list = new List<AlbumImgResDTO>();
            for (int i = 0; i < albumImgResDTOs.Count; i++)
            {
                var albumImg = albumImgResDTOs[i];

                if (string.IsNullOrWhiteSpace(albumImg.img_name))
                {
                    Console.WriteLine($"⚠️ Skipping image for News_id {news_id}: Empty or Null Base64 String");
                    continue;
                }

                string base64String = albumImg.img_name;

                string mimeType = "image/jpeg";
                string fileExtension = ".jpg";

                var match = Regex.Match(base64String, @"^data:(image\/[a-zA-Z0-9.+-]+);base64,");
                if (match.Success)
                {
                    mimeType = match.Groups[1].Value;
                    base64String = base64String.Substring(match.Value.Length); // Remove prefix
                }

                // Map MIME type to file extension
                var mimeToExtensionMap = new Dictionary<string, string>
                                {
                                    { "image/png", ".png" },
                                    { "image/jpeg", ".jpg" },
                                    { "image/jpg", ".jpg" },
                                    { "image/gif", ".gif" },
                                    { "image/webp", ".webp" },
                                    { "image/svg+xml", ".svg" }
                                };

                if (mimeToExtensionMap.TryGetValue(mimeType, out string ext))
                {
                    fileExtension = ext;
                }

                byte[] imageBytes;

                try
                {
                    imageBytes = Convert.FromBase64String(base64String);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"❌ Invalid Base64 format for ProductCode {news_id}: {ex.Message}");
                    continue; // Skip this entry
                }

                // Convert Byte Array to Stream (without using 'using' to keep the stream open)
                var stream = new MemoryStream(imageBytes);

                // Create IFormFile from MemoryStream
                IFormFile imageFile = new FormFile(stream, 0, imageBytes.Length, "file", $"NewsAlbumImg_{news_id}_{i + 1}{fileExtension}")
                {
                    Headers = new HeaderDictionary(),
                    ContentType = mimeType
                };

                AlbumImgResDTO albumImgResDTO = new AlbumImgResDTO
                {
                    album_img_id = 0,
                    news_id = news_id,
                    gu_id = Guid.NewGuid(),
                    img_file = imageFile // Assign the dynamic IFormFile object
                };

                pir_list.Add(albumImgResDTO);
            }

            await AddUpdateAlbumImg(pir_list);

            return true;
        }


        public async Task<ResponseDTO> AddUpdateAlbumImg(List<AlbumImgResDTO> obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                int changed = 0;
                foreach (var item in obj)
                {
                    if (Validation.FileValidation(item.img_file) != null)
                    {
                        return new ResponseDTO(false, Validation.FileValidation(item.img_file));
                    }
                    if (item.album_img_id == 0)
                    {
                        item.gu_id = Guid.NewGuid();
                        query = AlbumImgResDTO.album_img_insert();
                        item.album_img_id = await _dp.ExecuteAndGetId(query, item, Ecom_db);
                    }
                    var extension = Path.GetExtension(item.img_file.FileName).ToLowerInvariant();
                    var newFileName = $"{item.gu_id}{extension}";
                    var folderPath = CommonFunctions.FolderPath("Img\\News\\Album");
                    string path = await CommonFunctions.InsertImage(item.img_file, folderPath, newFileName);
                    if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);
                    item.img_name = path.Replace(Directory.GetCurrentDirectory() + "\\", "");
                    query = AlbumImgResDTO.album_img_update();
                    changed = await _dp.Execute(query, item, Ecom_db);
                }
                return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(ErrorMessage);
        }
        public async Task<ResponseDTO> GetNewsList(GetNewsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null)
                    return new ResponseDTO(false, "Invalid request");

                query = AddUpdateNewsReqDTO.news_select(obj);
                var (totalCount, data, albumImgs) = await _dp.SelectQuery<long, NewsResDTO, AlbumImgResDTO>(query, obj, Ecom_db);

                var newListData = data.ToList();
                var albumData = albumImgs.ToList();

                foreach (var news in newListData)
                {
                    news.album_image_list = albumData.Where(a => a.news_id == news.news_id).ToList();
                }
                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };
                return new ResponseDTO(response);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> GetNewsBatchList()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;

            try
            {
                query = GetNewsBatchResDTO.GetNewsList();
                var data = (await _dp.SelectQuery<GetNewsBatchResDTO>(query, connectionString: Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

    }
}
