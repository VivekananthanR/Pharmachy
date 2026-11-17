using chc_pharma_API.Common;
using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.ILab_test;
using chc_pharma_API.IService.IToken;
using System.Globalization;
using System.Text.RegularExpressions;

namespace chc_pharma_API.Service.LabTest
{
    public class LabTestService : ILabTestService
    {

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public string ErrorMessage = string.Empty;
        private readonly IPaymentService _paymentService;
        private readonly IQikberrychatService _iqberrychatService;
        private readonly ICallsService _callsService;
        private readonly IFirebaseNotificationService _firebaseService;

        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");


        public LabTestService(IDapperSqlService dapper, IConfiguration config, ITokenService tokenService,
              IPaymentService paymentService, IQikberrychatService qikberrychatService, ICallsService callsService,
              IFirebaseNotificationService firebaseNotificationService)
        {
            _dp = dapper;
            _config = config;
            _tokenService = tokenService;
            _paymentService = paymentService;
            _iqberrychatService = qikberrychatService;
            _callsService = callsService;
            _firebaseService = firebaseNotificationService;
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
                if (string.IsNullOrWhiteSpace(obj.lab_test_name))
                {
                    ErrorMessage = "Lab test name is required.";
                    return new ResponseDTO(false, ErrorMessage);
                }

                obj.lab_test_name = obj.lab_test_name.Trim();

                if (obj.mrp <= 0)
                {
                    ErrorMessage = "MRP must be greater than zero.";
                    return new ResponseDTO(false, ErrorMessage);
                }

                if (obj.lab_test_mast_id == null || obj.lab_test_mast_id == 0)
                {
                    query = Lab_Test_Mast_ReqDTO.lab_test_mast_DuplicateCheck();
                    bool isDuplicate = await _dp.QuerySingle<bool>(query, obj, Ecom_db);
                    if (isDuplicate)
                    {
                        ErrorMessage = "Lab test name already exists.";
                        return new ResponseDTO(false, ErrorMessage);
                    }

                    query = Lab_Test_Mast_ReqDTO.lab_test_mast_Insert();
                    obj.lab_test_mast_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    if (obj.lab_test_mast_id <= 0)
                        return new ResponseDTO(false, ResponseMessage.Failed);
                }
                else
                {
                    query = Lab_Test_Mast_ReqDTO.lab_test_mast_DuplicateCheckForUpdate();
                    bool isDuplicate = await _dp.QuerySingle<bool>(query, obj, Ecom_db);
                    if (isDuplicate)
                    {
                        ErrorMessage = "Lab test name already exists.";
                        return new ResponseDTO(false, ErrorMessage);
                    }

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

        public async Task<ResponseDTO> GetLabTestList(Lab_Test_Mast_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;

            try
            {

                if (obj == null)
                    return new ResponseDTO(false, "Invalid request.");

                query = Lab_Test_Mast_ReqDTO.lab_test_select_list(obj);

                var (totalCount, data) = await _dp.SelectQueryWithCount<long, Lab_Test_Mast_ResDTO>(query, obj, Ecom_db);

                var response = new
                {
                    totalCount = totalCount,
                    items = data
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
                }
                else if (obj.start_date != null && obj.end_date > obj.start_date)
                {
                    obj.duration_type = "fixed";
                }
                else
                {
                    return new ResponseDTO(false, "Invalid date range.");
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
                Guid guId = await _dp.QuerySingle<Guid>(query,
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
                if (obj == null)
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
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Update_Priority_LabPackage_Mast(Update_Priority_LabPackage_Mast_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null || obj.priority_items == null || !obj.priority_items.Any())
                    return new ResponseDTO(false, ResponseMessage.Required_Field);

                var duplicate_priority = new List<long>();
                foreach (var item in obj.priority_items)
                {
                    if (duplicate_priority.Contains(item.priority))
                        return new ResponseDTO(false, $"Duplicate priority Not Allowed");
                    duplicate_priority.Add(item.priority);
                }

                var duplicate_lab_package_mast_id = new List<long>();
                foreach (var item in obj.priority_items)
                {
                    if (duplicate_lab_package_mast_id.Contains(item.lab_package_mast_id))
                        return new ResponseDTO(false, $"Duplicate lab_package_mast_id Not Allowed");
                    duplicate_lab_package_mast_id.Add(item.lab_package_mast_id);
                }

                query = Update_Priority_LabPackage_Mast_ReqDTO.lab_package_priority_reset();

                await _dp.Execute(query, null, Ecom_db);

                query = Update_Priority_LabPackage_Mast_ReqDTO.lab_package_priority_update();

                foreach (var item in obj.priority_items)
                {
                    await _dp.Execute(query, new
                    {
                        lab_package_mast_id = item.lab_package_mast_id,
                        priority = item.priority,
                        created_by = obj.created_by
                    }, Ecom_db);
                }
                return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
            }
            catch (Exception ex)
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

                var result = await _dp.SelectQuery<Lab_Package_Mast_ResDTO, Lab_Package_Img_ReqDTO, Lab_Package_Test_TransDTO>(
                    query, new { lab_package_mast_id }, Ecom_db);


                var data = result.Item1.FirstOrDefault();
                if (data != null)
                {
                    data.images = result.Item2.ToList();
                    data.lab_test_mast_ids = result.Item3.Select(x => x.lab_test_mast_id).ToList();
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


        public async Task<ResponseDTO> GetLabPackageSelectList(string lab_package_name)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = Lab_Package_Mast_ReqDTO.lab_package_select_list();
                var date = await _dp.SelectQuery<Lab_Package_Select_ResDTO>(query, new { lab_package_name }, Ecom_db);
                return new ResponseDTO(date);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> BookingLabTest(Lab_Test_Booking_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;

            try
            {
                if (obj == null)
                    return new ResponseDTO(false, "Invalid request.");

                if (string.IsNullOrWhiteSpace(obj.order_from))
                {
                    obj.order_from = "web";
                }

                int changed = 0;

                if (obj.booking_datetime == null || obj.booking_datetime == default(DateTime))
                {
                    obj.booking_datetime = DateTime.Now;
                }
                else
                {
                    // If time is missing (00:00:00), attach current time
                    if (obj.booking_datetime.Value.TimeOfDay == TimeSpan.Zero)
                    {
                        var now = DateTime.Now;
                        obj.booking_datetime = obj.booking_datetime.Value
                                                .AddHours(now.Hour)
                                                .AddMinutes(now.Minute)
                                                .AddSeconds(now.Second)
                                                .AddMilliseconds(now.Millisecond);
                    }
                }

                if (obj.consult_type_id <= 0)
                    return new ResponseDTO(false, "consult_type_id is required.");

                if (obj.consultation_timings_id <= 0)
                    return new ResponseDTO(false, "consultation_timings_id is required.");

                if ((obj.consult_type_id == 3) &&
                    (!obj.clinic_id.HasValue || obj.clinic_id <= 0))
                    return new ResponseDTO(false, "clinic_id is required for Home");

                if ((obj.consult_type_id == 2) &&
                    (!obj.clinic_id.HasValue || obj.clinic_id <= 0))
                    return new ResponseDTO(false, "clinic_id is required for Clinic / Physio_Clinic.");

                //if (obj.consult_type_id == 1 || obj.consult_type_id == 3)
                //    obj.clinic_id = null;

                //if (obj.lab_Test_Booking_Packages == null || !obj.lab_Test_Booking_Packages.Any())
                //    return new ResponseDTO(false, "Please select at least one package.");


                bool hasPackages = obj.lab_Test_Booking_Packages != null && obj.lab_Test_Booking_Packages.Any();
                bool hasTests = obj.lab_test_booking_individual_tests != null && obj.lab_test_booking_individual_tests.Any();

                //if (!hasPackages && !hasTests)
                //    return new ResponseDTO(false, "Please select at least one package or test.");

                double calculatedTotal = 0;

                if (hasPackages)
                {
                    foreach (var pkg in obj.lab_Test_Booking_Packages)
                    {
                        query = Lab_Package_Mast_ReqDTO.lab_package_Select_ById_ForBooking();
                        var pkgData = (await _dp.SelectQuery<Lab_Package_Mast_ReqDTO>(
                                    query,
                                    new { lab_package_mast_id = pkg.lab_package_mast_id },
                                    Ecom_db)).FirstOrDefault();

                        if (pkgData == null)
                            return new ResponseDTO(false, $"Invalid package selected.");

                        if (pkgData.discount_mrp != pkg.lab_package_amount) return new ResponseDTO(false, "Package price mismatch. Please refresh.");

                        pkg.lab_package_amount = pkgData.discount_mrp;
                        calculatedTotal += (double)pkgData.discount_mrp;
                    }
                }
                if (hasTests)
                {
                    foreach (var test in obj.lab_test_booking_individual_tests)
                    {
                        query = Lab_Test_Mast_ReqDTO.lab_package_Select_Test_ById_ForBooking();

                        var testData = (await _dp.SelectQuery<Lab_Package_Mast_ReqDTO>(query, new { lab_test_mast_id = test.lab_test_mast_id }, Ecom_db)).FirstOrDefault();

                        if (testData == null) return new ResponseDTO(false, $"Invalid Test selected.");

                        if (testData.mrp != test.lab_test_amount) return new ResponseDTO(false, "Test price mismatch. Please refresh.");

                        test.lab_test_amount = (decimal)testData.mrp;
                        calculatedTotal += (double)testData.mrp;
                    }
                }
                //Final Total validation
                if (Math.Abs(obj.total_amount - calculatedTotal) > 0.01)
                    return new ResponseDTO(false, "Total amount mismatch. Order cannot be placed.");

                obj.total_amount = calculatedTotal;

                //query = Lab_Test_Booking_ReqDTO.lab_test_slot_exists_check();
                //var slotTaken = (await _dp.SelectQuery<int>(query, obj, Ecom_db)).FirstOrDefault();

                //if (slotTaken > 0)
                //    return new ResponseDTO(false, "Selected time slot is already booked.");

                if (obj.lab_test_booking_id == null || obj.lab_test_booking_id == 0)
                {
                    query = Lab_Test_Booking_ReqDTO.lab_test_bookings_insert();
                    obj.lab_test_booking_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    changed = obj.lab_test_booking_id > 0 ? 1 : 0;
                }
                else
                {
                    query = Lab_Test_Booking_ReqDTO.lab_test_bookings_update();
                    changed = await _dp.Execute(query, obj, Ecom_db);
                }

                if (changed <= 0)
                    return new ResponseDTO(false, ResponseMessage.Failed);

                query = Lab_Test_Booking_ReqDTO.lab_test_booking_packages_soft_delete();
                await _dp.Execute(query, new { lab_test_booking_id = obj.lab_test_booking_id }, Ecom_db);

                if (hasPackages)
                {
                    foreach (var data in obj.lab_Test_Booking_Packages)
                    {
                        data.lab_test_booking_id = obj.lab_test_booking_id;
                        query = Lab_Test_Booking_ReqDTO.lab_test_booking_package_insert();
                        await _dp.Execute(query, data, Ecom_db);
                    }
                }


                query = Lab_Test_Mast_ReqDTO.lab_test_booking_packages_test_soft_delete();
                await _dp.Execute(query, new { lab_test_booking_individual_test_id = obj.lab_test_booking_individual_test_id }, Ecom_db);

                if (hasTests)
                {
                    foreach (var test in obj.lab_test_booking_individual_tests)
                    {
                        test.lab_test_booking_id = obj.lab_test_booking_id;
                        query = Lab_Test_Booking_ReqDTO.lab_test_booking_package_test_insert();
                        await _dp.Execute(query, test, Ecom_db);
                    }
                }


                if (!string.IsNullOrEmpty(obj.transaction_id))
                {
                    var paymentData = await _paymentService.GetPaymentDetailsFromRazorpay(obj.transaction_id);
                    obj.payment_method = paymentData.Method;

                    PaymentReqDTO paymentReqDTO = new PaymentReqDTO
                    {
                        lab_test_booking_id = obj.lab_test_booking_id,
                        patient_id = obj.patient_id,
                        payment_method = obj.payment_method,
                        payment_datetime = obj.payment_datetime,
                        payment_status = obj.booking_payment_status,
                        transaction_id = obj.transaction_id,
                        amount = obj.total_amount,
                    };

                    await _paymentService.UpdatePayment(paymentReqDTO);
                }

                // Background task — unchanged
                var snapshot = new
                {
                    obj.consult_type_id,
                    obj.lab_test_booking_id,
                    obj.transaction_id,
                    obj.payment_method,
                    obj.total_amount,
                };

                _ = Task.Run(async () =>
                {
                    try
                    {
                        string bgQuery = Lab_Test_Booking_ResDTO.lab_test_booking_trigger_message();

                        var res = (await _dp.SelectQuery<Lab_Test_Booking_ResDTO>(
                            bgQuery,
                            new { lab_test_booking_id = snapshot.lab_test_booking_id },
                            Ecom_db)).FirstOrDefault();

                        if (res == null) return;

                        await Task.Delay(1000);

                        if (snapshot.consult_type_id == 2)//clinic
                        {
                            #region Clinic 
                            if (!string.IsNullOrEmpty(res.wp_number))
                            {
                                Chc_Clinic_Lab_AppoinmentReqDTO cla = new Chc_Clinic_Lab_AppoinmentReqDTO
                                {
                                    wb_number = res.wp_number,
                                    clinic_name = res.area_name,
                                    patient_name = res.patient_name,
                                    patient_number = res.phone_no,
                                    lab_test_name = res.package_names,
                                    lab_test_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                    lab_test_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),

                                };
                                await _iqberrychatService.Chc_Lab_Test_Appoinment_To_Clinic(cla);
                            }
                            #endregion

                            #region Patient notification

                            if (!string.IsNullOrEmpty(res.phone_no))
                            {
                                Chc_Clinic_Lab_AppoinmentReqDTO pla = new Chc_Clinic_Lab_AppoinmentReqDTO
                                {
                                    patient_number = res.phone_no,
                                    patient_name = res.patient_name,
                                    lab_test_name = res.package_names,
                                    lab_test_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                    lab_test_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                };
                                await _iqberrychatService.Chc_Lab_Test_Appoinment_To_Patient(pla);
                            }
                            #endregion

                            //Individual notification
                            if (CommonFunctions.DataOnLive() == true)
                            {
                                Chc_Clinic_Lab_AppoinmentReqDTO cla1 = new Chc_Clinic_Lab_AppoinmentReqDTO
                                {
                                    wb_number = "8810295169",
                                    clinic_name = res.area_name,
                                    patient_name = res.patient_name,
                                    patient_number = res.phone_no,
                                    lab_test_name = res.package_names,
                                    lab_test_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                    lab_test_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),

                                };
                                await _iqberrychatService.Chc_Lab_Test_Appoinment_To_Clinic(cla1);
                            }
                            else
                            {

                                Chc_Clinic_Lab_AppoinmentReqDTO cla2 = new Chc_Clinic_Lab_AppoinmentReqDTO
                                {
                                    wb_number = "6385234932",
                                    clinic_name = res.area_name,
                                    patient_name = res.patient_name,
                                    patient_number = res.phone_no,
                                    lab_test_name = res.package_names,
                                    lab_test_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                    lab_test_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),

                                };
                                await _iqberrychatService.Chc_Lab_Test_Appoinment_To_Clinic(cla2);

                            }

                        }
                        else if (snapshot.consult_type_id == 3)//home
                        {
                            Chc_Clinic_Lab_AppoinmentReqDTO hla = new Chc_Clinic_Lab_AppoinmentReqDTO
                            {
                                wb_number = res.wp_number,
                                clinic_name = res.area_name,
                                patient_name = res.patient_name,
                                patient_number = res.phone_no,
                                lab_test_name = res.package_names,
                                lab_test_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                lab_test_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                house_no_and_name = res.house_no_and_name,
                                street_name = res.street_name,
                                area_name = res.area_name,
                                city = res.city,
                                postal_code = res.postal_code
                            };
                            await _iqberrychatService.Chc_Lab_Test_Appoinment_To_Home(hla);

                            #region Patient notification

                            if (!string.IsNullOrEmpty(res.phone_no))
                            {
                                Chc_Clinic_Lab_AppoinmentReqDTO pla = new Chc_Clinic_Lab_AppoinmentReqDTO
                                {
                                    patient_number = res.phone_no,
                                    patient_name = res.patient_name,
                                    lab_test_name = res.package_names,
                                    lab_test_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                    lab_test_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                };
                                await _iqberrychatService.Chc_Lab_Test_Appoinment_To_Patient(pla);
                            }
                            #endregion

                            if (CommonFunctions.DataOnLive() == true)
                            {
                                Chc_Clinic_Lab_AppoinmentReqDTO hla1 = new Chc_Clinic_Lab_AppoinmentReqDTO
                                {
                                    wb_number = "8810295169",
                                    clinic_name = res.area_name,
                                    patient_name = res.patient_name,
                                    patient_number = res.phone_no,
                                    lab_test_name = res.package_names,
                                    lab_test_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                    lab_test_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                    house_no_and_name = res.house_no_and_name,
                                    street_name = res.street_name,
                                    area_name = res.area_name,
                                    city = res.city,
                                    postal_code = res.postal_code
                                };
                                await _iqberrychatService.Chc_Lab_Test_Appoinment_To_Home(hla1);
                            }
                            else
                            {
                                Chc_Clinic_Lab_AppoinmentReqDTO hla2 = new Chc_Clinic_Lab_AppoinmentReqDTO
                                {
                                    wb_number = "6385234932",
                                    clinic_name = res.area_name,
                                    patient_name = res.patient_name,
                                    patient_number = res.phone_no,
                                    lab_test_name = res.package_names,
                                    lab_test_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                    lab_test_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                    house_no_and_name = res.house_no_and_name,
                                    street_name = res.street_name,
                                    area_name = res.area_name,
                                    city = res.city,
                                    postal_code = res.postal_code
                                };
                                await _iqberrychatService.Chc_Lab_Test_Appoinment_To_Home(hla2);
                            }
                        }

                        if (!string.IsNullOrEmpty(snapshot.transaction_id) &&
                            !string.IsNullOrEmpty(res.phone_no))
                        {
                            await _iqberrychatService.Chc_Payment_Confirm(new Chc_Payment_ConfirmReqDTO
                            {
                                phone_no = res.phone_no,
                                patient_name = res.patient_name,
                                amount = snapshot.total_amount.ToString(),
                                payment_type = snapshot.payment_method,
                            });
                        }
                    }
                    catch (Exception bgEx)
                    {
                        CommonFunctions.ILoging(null, $"[BookLabTest BG] {bgEx}");
                    }
                });

                return new ResponseDTO(true, ResponseMessage.Booked);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> GetLabTestBookingList(Lab_Test_Booking_ReqDTO obj)
        {
            ErrorMessage = string.Empty;
            try
            {
                return new ResponseDTO(await GetLabTestBookingArray(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<Lab_Test_Booking_ReqDTO>> GetLabTestBookingArray(Lab_Test_Booking_ReqDTO obj)
        {
            string query = Lab_Test_Booking_ReqDTO.lab_test_bookings_select();

            object parameters = new
            {
                lab_test_booking_id = obj.lab_test_booking_id ?? 0,
                patient_id = obj.patient_id,
                booking_status = string.IsNullOrWhiteSpace(obj.booking_status) ? null : obj.booking_status
            };

            var data = (await _dp.SelectQuery<Lab_Test_Booking_ReqDTO>(query, parameters, Ecom_db)).ToList();

            if (data != null && data.Any())
            {
                string packageQuery = Lab_Test_Booking_ReqDTO.lab_test_booking_packages_select();

                foreach (var item in data)
                {
                    item.lab_Test_Booking_Packages =
                        (await _dp.SelectQuery<Lab_Test_Booking_Package_ReqDTO>(
                            packageQuery,
                            new { lab_test_booking_id = item.lab_test_booking_id },
                            Ecom_db)).ToList();
                }
            }

            return data;
        }
        public async Task<ResponseDTO> CancelLabTest(CancelLabTestReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.cancelled_user_type != "pharmacy" && string.IsNullOrEmpty(obj.cancelled_reason))
                    return new ResponseDTO(false, "Please Enter Reason");

                query = CancelLabTestReqDTO.lab_test_booking_cancel_update();
                var updated = await _dp.Execute(query, obj, Ecom_db);

                if (updated > 0)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            query = CancelLabTestReqDTO.lab_test_booking_cancel_select();
                            var data = (await _dp.SelectQuery<CancelLabTestResDTO>(query, obj, Ecom_db))
                                        .FirstOrDefault();

                            if (data == null) return;

                            string bookingDate = data.booking_datetime?.ToString("dd-MM-yyyy");
                            string bookingTime = DateTime.Today.Add(data.consultation_time)
                                                                 .ToString("hh:mm tt", CultureInfo.InvariantCulture);
                            string modeOrSession = data.constult_type;
                            long bookingId = obj.BookingId;

                            if (obj.cancelled_user_type == "patient")
                            {
                                #region WhatsApp → Patient
                                var cACTP = new ChcAppointmentCanceledToPatientReqDTO
                                {
                                    phone_no = data.patient_phone_no,
                                    patient_name = data.patient_name,
                                    speciality_type = data.package_names,
                                    booking_date = bookingDate,
                                    booking_time = bookingTime,
                                };
                                await _iqberrychatService.Chc_Appointment_Canceled_To_Patient(cACTP);
                                #endregion

                                #region Push → Patient
                                if (data.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "🧪❌ Lab Test Cancelled",
                                        Body = $"📅❌ Vanakkam! Your Lab Test ({data.package_names}) booking #{bookingId} for {bookingDate} at {bookingTime} has been cancelled. Need help? Call us at 74-3003-3003 📞",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = data.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                    {
                                        { "Booking Date", bookingDate },
                                        { "Booking Time", bookingTime },
                                        { "Packages",     data.package_names },
                                        { "Mode",         modeOrSession },
                                    },
                                    });
                                }
                                #endregion
                            }

                            else if (obj.cancelled_user_type == "pharmacy")
                            {
                                #region Push → Patient
                                if (data.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "🧪❌ Lab Test Cancelled",
                                        Body = $"📅❌ Vanakkam! Your Lab Test ({data.package_names}) booking #{bookingId} for {bookingDate} at {bookingTime} has been cancelled by Pharmacy. Need to reschedule? Call us at 74-3003-3003 📞",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = data.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                    {
                                        { "Booking Date", bookingDate },
                                        { "Booking Time", bookingTime },
                                        { "Packages",     data.package_names },
                                        { "Mode",         modeOrSession },
                                    },
                                    });
                                }
                                #endregion
                            }
                        }
                        catch (Exception innerEx)
                        {
                            CommonFunctions.ILoging(obj.BookingId, innerEx.ToString());
                        }
                    });
                }

                return new ResponseDTO(updated > 0,
                    updated > 0 ? "Lab Test Booking Canceled" : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj.BookingId, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> RescheduleLabTestByPatient(RescheduleLabTestReqDTO obj)
        {
            ErrorMessage = string.Empty;
            try
            {
                if (obj.lab_test_booking_id == null || obj.lab_test_booking_id <= 0)
                    return new ResponseDTO(false, "lab_test_booking_id is required.");

                if (obj.consultation_timings_id <= 0)
                    return new ResponseDTO(false, "consultation_timings_id is required.");

                if (obj.booking_datetime == null || obj.booking_datetime == default(DateTime))
                    return new ResponseDTO(false, "booking_datetime is required.");

                var updated = await _dp.Execute(
                                RescheduleLabTestReqDTO.lab_test_booking_reschedule_update(),
                                obj, Ecom_db);

                return new ResponseDTO(updated > 0, updated > 0 ? "Your Lab Test is Rescheduled" : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                return new ResponseDTO(false, ResponseMessage.Please_Try_Again);
            }
        }
        public async Task<ResponseDTO> GetLabTestAvailableTimingList(GetLabTestAvailableTimingListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;

            try
            {
                if (obj == null)
                    return new ResponseDTO(false, "Invalid request.");

                obj.booking_datetime ??= DateTime.Now.Date;

                if (obj.consult_type_id <= 0)
                    return new ResponseDTO(false, "consult_type_id is required.");


                if ((obj.consult_type_id == 2 || obj.consult_type_id == 4) &&
                    (!obj.clinic_id.HasValue || obj.clinic_id <= 0))
                    return new ResponseDTO(false, "clinic_id is required for Clinic / Physio_Clinic.");

                if (obj.consult_type_id == 1 || obj.consult_type_id == 3)
                    obj.clinic_id = null;

                query = GetLabTestAvailableTimingListReqDTO.lab_test_timings_select();

                var data = (await _dp.SelectQuery<GetLabTestAvailableTimingListResDTO>(query, obj, Ecom_db)).ToList();

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> LabBookingDetails(LabBookingDetailsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = LabBookingDetailsReqDTO.lab_test_booking_select(obj);
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, LabBookingDetailsResDTO>(query, obj, Ecom_db);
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

        public async Task<ResponseDTO> GetLabBookingDetails(long lab_test_booking_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;

            try
            {
                query = LabBookingDetailsReqDTO.lab_booking_select();
                var data = (await _dp.SelectQuery<LabBookingDetailsResDTO2>(
                    query,
                    new { lab_test_booking_id = lab_test_booking_id },
                    Ecom_db)).FirstOrDefault();

                if (data != null)
                {
                    query = LabBookingDetailsReqDTO.lab_booking_packages_select();
                    data.packageDetails = (await _dp.SelectQuery<LabBookingPackageDetailsDTO>(
                        query,
                        new { lab_test_booking_id = lab_test_booking_id },
                        Ecom_db)).ToList();
                }

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(lab_test_booking_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> UpdateLabBookingDetails(UpdateLabBookingDetailsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;

            try
            {
                if (obj == null || obj.lab_test_booking_id <= 0)
                    return new ResponseDTO(false, "Invalid lab_test_booking_id");

                var emp = (await _dp.SelectQuery<EmployeeTypeCheckDTO>(
                               $@"SELECT emp_id, emp_type_id
                                  FROM {Tbl.employee_master}
                                  WHERE emp_id = @emp_id
                                  AND is_active = 1",
                               new { emp_id = obj.emp_id },
                               Ecom_db)).FirstOrDefault();

                if (emp == null)
                    return new ResponseDTO(false, "Employee not found");

                if (emp.emp_type_id != 7)
                    return new ResponseDTO(false, "Only Clinical employee can update lab booking details");


                obj.booking_status = obj.booking_status?.Trim().ToLower();
                obj.booking_payment_status = obj.booking_payment_status?.Trim().ToLower();
                obj.remarks = string.IsNullOrWhiteSpace(obj.remarks) ? null : obj.remarks.Trim();
                obj.cancelled_reason = string.IsNullOrWhiteSpace(obj.cancelled_reason) ? null : obj.cancelled_reason.Trim();

                var data = (await _dp.SelectQuery<LabBookingDetailsMessageDTO>(LabBookingDetailsMessageDTO.lab_booking_message_select(),
                    new { lab_test_booking_id = obj.lab_test_booking_id },
                    Ecom_db)).FirstOrDefault();

                if (data == null)
                    return new ResponseDTO(false, "Lab booking not found");

                DeviceNotificationRequest notify = new DeviceNotificationRequest();
                string fileName = null;

                if (obj.booking_status == "booking")
                {
                    query = UpdateLabBookingDetailsReqDTO.lab_test_booking_update_booking();
                    await _dp.Execute(query, obj, Ecom_db);

                    // WhatsApp / SMS
                    if (!string.IsNullOrEmpty(data.phone_no))
                    {
                        await _iqberrychatService.Chc_Clinic_Appointments_Patient(new ChcOnlineAppointmentsPatientReqDTO
                        {
                            phone_no = data.phone_no,
                            patient_name = data.patient_name,
                            package_name = data.package_names,
                            booking_date = data.booking_datetime?.ToString("dd-MM-yyyy"),
                            booking_time = DateTime.Today
                                .Add(data.consultation_time ?? TimeSpan.Zero)
                                .ToString("hh:mm tt", CultureInfo.InvariantCulture)
                        });
                    }

                    // Push
                    if (data.patient_gu_id != null)
                    {
                        notify.Title = "🧪 Lab Test Booking Updated";
                        notify.Body = $"Vanakkam! Your lab booking #{data.lab_test_booking_id} is booked successfully.";
                        notify.appName = AppName.pharmacyApp;
                        notify.DeviceToken = data.patient_gu_id.ToString();
                        notify.Data = new Dictionary<string, string>
                        {
                            { "Lab Booking Id", data.lab_test_booking_id.ToString() },
                            { "Booking Status", "booking" },
                            { "Packages", data.package_names ?? "" }
                        };

                        await _firebaseService.SendToDevice(notify);
                    }
                }
                else if (obj.booking_status == "completed")
                {
                    if (!string.IsNullOrWhiteSpace(obj.img_base64))
                        fileName = await SaveBase64Image(obj.img_base64, obj.lab_test_booking_id);

                    query = UpdateLabBookingDetailsReqDTO.lab_test_booking_update_completed();
                    await _dp.Execute(query, new
                    {
                        obj.lab_test_booking_id,
                        obj.booking_payment_status,
                        obj.remarks,
                        img_base64 = fileName
                    }, Ecom_db);

                    // Push
                    if (data.patient_gu_id != null)
                    {
                        notify.Title = "✅ Lab Test Completed";
                        notify.Body = $"Vanakkam! Your lab test booking #{data.lab_test_booking_id} has been completed.";
                        notify.appName = AppName.pharmacyApp;
                        notify.DeviceToken = data.patient_gu_id.ToString();
                        notify.Data = new Dictionary<string, string>
                        {
                            { "Lab Booking Id", data.lab_test_booking_id.ToString() },
                            { "Booking Status", "completed" },
                            { "Packages", data.package_names ?? "" },
                            { "File Name", fileName ?? "" }
                        };

                        await _firebaseService.SendToDevice(notify);
                    }
                }
                else if (obj.booking_status == "cancelled")
                {
                    obj.cancelled_by = obj.emp_id;
                    obj.cancelled_user_type = "pharmacy";

                    query = UpdateLabBookingDetailsReqDTO.lab_test_booking_update_canceled();
                    await _dp.Execute(query, obj, Ecom_db);

                    // Push
                    if (data.patient_gu_id != null)
                    {
                        notify.Title = "❌ Lab Test Booking Canceled";
                        notify.Body = $"Vanakkam! Your lab booking #{data.lab_test_booking_id} has been canceled.";
                        notify.appName = AppName.pharmacyApp;
                        notify.DeviceToken = data.patient_gu_id.ToString();
                        notify.Data = new Dictionary<string, string>
                        {
                            { "Lab Booking Id", data.lab_test_booking_id.ToString() },
                            { "Booking Status", "canceled" },
                            { "Canceled Reason", obj.cancelled_reason ?? "" }
                        };

                        await _firebaseService.SendToDevice(notify);
                    }
                }
                else
                {
                    query = UpdateLabBookingDetailsReqDTO.lab_test_booking_update_remarks();
                    await _dp.Execute(query, obj, Ecom_db);
                }

                return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }
        private async Task<string> SaveBase64Image(string base64String, long lab_test_booking_id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(base64String))
                    return null;

                string mimeType = "image/jpeg";
                string fileExtension = ".jpg";

                var match = Regex.Match(base64String, @"^data:([\w\/\+]+);base64,");
                if (match.Success)
                {
                    mimeType = match.Groups[1].Value;
                    base64String = base64String.Substring(match.Value.Length);
                }

                var mimeToExtensionMap = new Dictionary<string, string>
                    {
                        { "image/png",       ".png"  },
                        { "image/jpeg",      ".jpg"  },
                        { "image/jpg",       ".jpg"  },
                        { "image/gif",       ".gif"  },
                        { "image/webp",      ".webp" },
                        { "image/svg+xml",   ".svg"  },
                        { "application/pdf", ".pdf"  }
                    };

                if (mimeToExtensionMap.TryGetValue(mimeType, out string ext))
                    fileExtension = ext;

                byte[] fileBytes;
                try
                {
                    fileBytes = Convert.FromBase64String(base64String);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"❌ Invalid Base64 for Booking {lab_test_booking_id}: {ex.Message}");
                    return null;
                }

                string folderPath = CommonFunctions.FolderPath("file\\Lab_Test");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = $"lab_test_{lab_test_booking_id}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                string filePath = Path.Combine(folderPath, fileName);

                CommonFunctions.DeleteImage(filePath);

                await System.IO.File.WriteAllBytesAsync(filePath, fileBytes);

                return $"Resources/file/Lab_Test/{fileName}";
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(null, ex.ToString());
                return null;
            }
        }
    }
}





