using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.ILab_test;
using chc_pharma_API.IService.IToken;
using System.Globalization;

namespace chc_pharma_API.Service.LabTest
{
    public class LabTestService : ILabTestService
    {

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        public string ErrorMessage = string.Empty;
        private readonly IQikberrychatService _qikberrychatService;
        private readonly ITokenService _tokenService;
        private readonly IHelperService _helperService;
        private readonly IFirebaseNotificationService _firebaseService;
        private readonly IDeviceTokenService _deviceTokenService;

        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public LabTestService(IDapperSqlService dapper, IConfiguration config, IQikberrychatService qikberrychatService, ITokenService tokenService, IHelperService helperService, IFirebaseNotificationService firebaseService, IDeviceTokenService deviceTokenService)
        {
            _dp = dapper;
            _config = config;
            _qikberrychatService = qikberrychatService;
            _tokenService = tokenService;
            _helperService = helperService;
            _firebaseService = firebaseService;
            _deviceTokenService = deviceTokenService;
        }
        public async Task<ResponseDTO> AddandUpdateLabTestMast(Lab_Test_Mast_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null)
                {
                    ErrorMessage = ResponseMessage.Required_Field;
                    return new ResponseDTO(false, ErrorMessage);
                }
                if (obj.mrp <= 0)
                {
                    ErrorMessage = "MRP must be greater than zero.";
                    return new ResponseDTO(false, ErrorMessage);
                }

                if (obj.lab_test_mast_id == null || obj.lab_test_mast_id == 0)
                {
                    query = Lab_Test_Mast_ReqDTO.lab_test_mast_Insert();
                    obj.lab_test_mast_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    if (obj.lab_test_mast_id <= 0)
                        return new ResponseDTO(false, ResponseMessage.Failed);
                }
                else
                {
                    query = Lab_Test_Mast_ReqDTO.lab_test_mast_get_current_mrp();
                    double oldMrp = await _dp.QuerySingle<double>(query, obj, Ecom_db);

                    if (oldMrp != obj.mrp)
                    {
                        var historyObj = new Lab_Test_Mrp_History_ReqDTO
                        {
                            lab_test_mast_id = obj.lab_test_mast_id.Value,
                            old_mrp = oldMrp,
                            new_mrp = obj.mrp,
                            changed_by = obj.created_by
                        };
                        query = Lab_Test_Mrp_History_ReqDTO.mrp_history_Insert();
                        await _dp.Execute(query, historyObj, Ecom_db);
                    }
                    query = Lab_Test_Mast_ReqDTO.lab_test_mast_Update();
                    long a = await _dp.Execute(query, obj, Ecom_db);
                    if (a <= 0)
                        return new ResponseDTO(false, ResponseMessage.Failed);
                }

                if (obj.lab_test_mast_Imgs != null && obj.lab_test_mast_Imgs.Any())
                {
                    var imgResult = await UploadLabTestImg(obj);
                    if (!imgResult.Status) return imgResult;
                }

                return new ResponseDTO(true, ResponseMessage.Saved_Successfully);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> UploadLabTestImg(Lab_Test_Mast_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.lab_test_mast_Imgs == null || !obj.lab_test_mast_Imgs.Any())
                    return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                query = Lab_Test_Mast_ReqDTO.lab_test_mast_get_guid();
                Guid guId = await _dp.QuerySingle<Guid>(query,
                    new { lab_test_mast_id = obj.lab_test_mast_id.Value }, Ecom_db);

                query = Lab_Test_Mast_Img_ReqDTO.lab_test_img_Select_ByMastId();
                var oldImages = (await _dp.SelectQuery<Lab_Test_Mast_Img_ReqDTO>(
                    query, new { lab_test_mast_id = obj.lab_test_mast_id.Value }, Ecom_db)).ToList();

                foreach (var oldImg in oldImages)
                {
                    string fullPath = Path.Combine(Directory.GetCurrentDirectory(), oldImg.img_file);
                    CommonFunctions.DeleteImage(fullPath);
                }

                string deleteQuery = $@"DELETE FROM {Tbl.lab_test_mast_img} 
                                WHERE lab_test_mast_id = @lab_test_mast_id";
                await _dp.Execute(deleteQuery,
                    new { lab_test_mast_id = obj.lab_test_mast_id.Value }, Ecom_db);

                int imgPriority = 1;
                foreach (var file in obj.lab_test_mast_Imgs)
                {
                    if (Validation.FileValidation(file) != null)
                        return new ResponseDTO(false, Validation.FileValidation(file));

                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    var newFileName = guId.ToString() + "_" + imgPriority + extension;
                    var folderPath = CommonFunctions.FolderPath("Img\\LabTest");
                    string filePath = await CommonFunctions.InsertImage(file, folderPath, newFileName);

                    if (filePath == "Image not Uploaded")
                        return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                    var imgObj = new Lab_Test_Mast_Img_ReqDTO
                    {
                        lab_test_mast_id = obj.lab_test_mast_id.Value,
                        img_file = Path.GetRelativePath(Directory.GetCurrentDirectory(), filePath),
                        priority = imgPriority
                    };

                    query = Lab_Test_Mast_Img_ReqDTO.lab_test_img_Insert();
                    int a = await _dp.Execute(query, imgObj, Ecom_db);
                    if (a <= 0) return new ResponseDTO(false, ResponseMessage.Failed);
                    imgPriority++;
                }

                return new ResponseDTO(true, ResponseMessage.File_Uploaded);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> GetLabTestMastList(Lab_Test_Mast_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null)
                    return new ResponseDTO(false, "Invalid request");

                query = Lab_Test_Mast_ReqDTO.lab_test_mast_Select();

                var (totalCount, data) = await _dp.SelectQueryWithCount<long, dynamic>(query, obj, Ecom_db);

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
        public async Task<ResponseDTO> EditGetLabTestDetails(long lab_test_mast_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = Lab_Test_Mast_ReqDTO.lab_test_mast_Select_ById();

                var result = await _dp.SelectQuery<Lab_Test_Mast_ResDTO, Lab_Test_Mast_Img_ReqDTO>(
                    query, new { lab_test_mast_id }, Ecom_db);

                var data = result.Item1.FirstOrDefault();
                if (data != null)
                {
                    data.images = result.Item2.ToList();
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

        public async Task<ResponseDTO> AddUpdateLabPackage(Lab_Package_Mast_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null)
                {
                    ErrorMessage = ResponseMessage.Required_Field;
                    return new ResponseDTO(false, ErrorMessage);
                }
                if (obj.end_date == null)
                {
                    obj.duration_type = "endless";
                    obj.start_date = null;
                }
                else
                {
                    obj.duration_type = "fixed";
                    if (obj.end_date <= obj.start_date)
                        return new ResponseDTO(false, "End date must be greater than start date.");
                }

                if (obj.lab_test_mast_ids != null && obj.lab_test_mast_ids.Any())
                {
                    query = Lab_Package_Mast_ReqDTO.lab_package_calculate_mrp();
                    obj.mrp = await _dp.QuerySingle<decimal>(query,
                        new { ids = obj.lab_test_mast_ids }, Ecom_db);
                }
                else
                {
                    return new ResponseDTO(false, "Please select at least one lab test.");
                }

                if (obj.discount_mrp <= 0)
                    return new ResponseDTO(false, "Package price must be greater than zero.");

                if (obj.discount_mrp >= obj.mrp)
                    return new ResponseDTO(false, $"Package price must be less than total MRP ({obj.mrp}).");

                if (obj.lab_package_mast_id == null || obj.lab_package_mast_id == 0)
                {
                    query = Lab_Package_Mast_ReqDTO.lab_package_Insert();
                    obj.lab_package_mast_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    if (obj.lab_package_mast_id <= 0)
                        return new ResponseDTO(false, ResponseMessage.Failed);
                }
                else
                {

                    query = Lab_Package_Mrp_History_ReqDTO.discount_mrp_get_current();
                    decimal oldDiscountMrp = await _dp.QuerySingle<decimal>(query,
                        new { lab_package_mast_id = obj.lab_package_mast_id.Value }, Ecom_db);

                    if (oldDiscountMrp != obj.discount_mrp)
                    {
                        var historyObj = new Lab_Package_Mrp_History_ReqDTO
                        {
                            lab_package_mast_id = obj.lab_package_mast_id.Value,
                            old_mrp = oldDiscountMrp,
                            new_mrp = obj.discount_mrp,
                            changed_by = obj.created_by
                        };
                        query = Lab_Package_Mrp_History_ReqDTO.mrp_history_Insert();
                        await _dp.Execute(query, historyObj, Ecom_db);
                    }

                    query = Lab_Package_Mast_ReqDTO.lab_package_Update();
                    long a = await _dp.Execute(query, obj, Ecom_db);
                    if (a <= 0)
                        return new ResponseDTO(false, ResponseMessage.Failed);
                }

                query = Lab_Package_Mast_ReqDTO.lab_package_test_trans_Delete();
                await _dp.Execute(query,
                    new { lab_package_mast_id = obj.lab_package_mast_id.Value }, Ecom_db);

                foreach (var testId in obj.lab_test_mast_ids)
                {
                    query = Lab_Package_Mast_ReqDTO.lab_package_test_trans_Insert();
                    await _dp.Execute(query,
                        new
                        {
                            lab_package_mast_id = obj.lab_package_mast_id.Value,
                            lab_test_mast_id = testId
                        }, Ecom_db);
                }

                if (obj.lab_package_img != null && obj.lab_package_img.Any())
                {
                    var imgResult = await UploadLabPackageImg(obj);
                    if (!imgResult.Status) return imgResult;
                }

                return new ResponseDTO(true, ResponseMessage.Saved_Successfully);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> UploadLabPackageImg(Lab_Package_Mast_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.lab_package_img == null || !obj.lab_package_img.Any())
                    return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                query = Lab_Package_Mast_ReqDTO.lab_package_get_guid();
                string guId = await _dp.QuerySingle<string>(query,
                    new { lab_package_mast_id = obj.lab_package_mast_id.Value }, Ecom_db);

                query = Lab_Package_Img_ReqDTO.lab_package_img_Select_ByPackageId();
                var oldImages = (await _dp.SelectQuery<Lab_Package_Img_ReqDTO>(
                    query, new { lab_package_mast_id = obj.lab_package_mast_id.Value }, Ecom_db)).ToList();

                foreach (var oldImg in oldImages)
                {
                    string fullPath = Path.Combine(Directory.GetCurrentDirectory(), oldImg.img_file);
                    CommonFunctions.DeleteImage(fullPath);
                }

                string deleteQuery = $@"DELETE FROM {Tbl.lab_package_img}
                                WHERE lab_package_mast_id = @lab_package_mast_id";
                await _dp.Execute(deleteQuery,
                    new { lab_package_mast_id = obj.lab_package_mast_id.Value }, Ecom_db);

                int imgPriority = 1;
                foreach (var file in obj.lab_package_img)
                {
                    if (Validation.FileValidation(file) != null)
                        return new ResponseDTO(false, Validation.FileValidation(file));

                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    var newFileName = guId + "_" + imgPriority + extension;
                    var folderPath = CommonFunctions.FolderPath("Img\\LabPackage");
                    string filePath = await CommonFunctions.InsertImage(file, folderPath, newFileName);

                    if (filePath == "Image not Uploaded")
                        return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                    var imgObj = new Lab_Package_Img_ReqDTO
                    {
                        lab_package_mast_id = obj.lab_package_mast_id.Value,
                        img_file = Path.GetRelativePath(Directory.GetCurrentDirectory(), filePath),
                        priority = imgPriority
                    };

                    query = Lab_Package_Img_ReqDTO.lab_package_img_Insert();
                    int a = await _dp.Execute(query, imgObj, Ecom_db);
                    if (a <= 0) return new ResponseDTO(false, ResponseMessage.Failed);
                    imgPriority++;
                }

                return new ResponseDTO(true, ResponseMessage.File_Uploaded);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> GetLabPackageList(Lab_Package_Mast_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if(obj == null)
                {
                    ErrorMessage = ResponseMessage.Required_Field;
                    return new ResponseDTO(false, ErrorMessage);
                }
                query = Lab_Package_Mast_ReqDTO.lab_package_Select();
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, dynamic>(query, obj, Ecom_db);

                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };
                return new ResponseDTO(response);
            }
            catch(Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());    
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EditGetLabPackageDetails(long lab_package_mast_id)
        {
            ErrorMessage = string.Empty;
            try
            {
                string query = Lab_Package_Mast_ReqDTO.lab_package_Select_ById();

                var result = await _dp.SelectQuery<Lab_Package_Mast_ResDTO, Lab_Package_Img_ReqDTO>(
                    query, new { lab_package_mast_id }, Ecom_db);


                var data = result.Item1.FirstOrDefault();
                if (data != null)
                {
                    data.images = result.Item2.ToList();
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
    }
}
