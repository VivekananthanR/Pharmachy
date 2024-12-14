using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IToken;
using static System.Net.Mime.MediaTypeNames;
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

        public HomeService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService; 
            EMR_db = CommonFunctions.GetConnectionString("emr");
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
                if (obj.sub_category_id == 0) query = SubCategoryReqDTO.sub_category_insert(obj);
                else query = SubCategoryReqDTO.sub_category_update(obj);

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
                    File_path = path.Replace(Directory.GetCurrentDirectory(), "")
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

        public async Task<List<SubCategoryReqDTO>> subCategory(long sub_category_title_id)
        {
            string query = SubCategoryReqDTO.sub_category_select(sub_category_title_id);
            var data = (await _dp.SelectQuery<SubCategoryReqDTO>(query, connectionString: _config[App.Conn])).ToList();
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
                        item.appointment_Date = appointmentDates?.ToList() ?? new List<AppointmentDateReqDTO>();                       
                    }
                }

                // Create the response with total count and items
                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };


                return new ResponseDTO(response,false);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        #endregion
    }
}
