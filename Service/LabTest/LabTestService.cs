using chc_pharma_API.Common;
using chc_pharma_API.Controllers.Common_manager;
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
        private readonly ITokenService _tokenService;
        public string ErrorMessage = string.Empty;
        private readonly IPaymentService _paymentService;
        private readonly IQikberrychatService _iqberrychatService;
        private readonly ICallsService _callsService;
        private readonly IFirebaseNotificationService _firebaseService;

        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        private readonly string _appId = "1d05a3640a8b434c95bf912e20e8d6cc";
        private readonly string _appCertificate = "8415628d4da64344a57ee30199fd9b8f";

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

                int changed = 0;

                obj.booking_datetime ??= DateTime.UtcNow;

                if (obj.consult_type_id <= 0)
                    return new ResponseDTO(false, "consult_type_id is required.");

                if (obj.consultation_timings_id <= 0)
                    return new ResponseDTO(false, "consultation_timings_id is required.");

                if ((obj.consult_type_id == 2 || obj.consult_type_id == 4) &&
                    (!obj.clinic_id.HasValue || obj.clinic_id <= 0))
                    return new ResponseDTO(false, "clinic_id is required for Clinic / Physio_Clinic.");

                if (obj.consult_type_id == 1 || obj.consult_type_id == 3)
                    obj.clinic_id = null;

                query = Lab_Test_Booking_ReqDTO.lab_test_slot_exists_check();
                var slotTaken = (await _dp.SelectQuery<int>(query, obj, Ecom_db)).FirstOrDefault();

                if (slotTaken > 0)
                    return new ResponseDTO(false, "Selected time slot is already booked.");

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

                if (obj.lab_Test_Booking_Packages != null && obj.lab_Test_Booking_Packages.Any())
                {
                    query = Lab_Test_Booking_ReqDTO.lab_test_booking_packages_soft_delete();
                    await _dp.Execute(query, new { lab_test_booking_id = obj.lab_test_booking_id }, Ecom_db);

                    foreach (var data in obj.lab_Test_Booking_Packages)
                    {
                        data.lab_test_booking_id = obj.lab_test_booking_id;
                        query = Lab_Test_Booking_ReqDTO.lab_test_booking_package_insert();
                        await _dp.Execute(query, data, Ecom_db);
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

                        if (snapshot.consult_type_id == 2)
                        {
                            if (!string.IsNullOrEmpty(res.phone_no))
                            {
                                var lcp = new ChcOnlineAppointmentsPatientReqDTO
                                {
                                    phone_no = res.phone_no,
                                    patient_name = res.patient_name,
                                    package_name = res.package_names,
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today
                                        .Add(res.consultation_time ?? TimeSpan.Zero)
                                        .ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    google_location = res.direction_link,
                                };

                                await _iqberrychatService.Chc_Clinic_Appointments_Patient(lcp);

                                if (res.patient_gu_id != null)
                                {
                                    await Task.Delay(3000);
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "🧪 Lab Test Appointment Booked!",
                                        Body = $"📅 Vanakkam! Your CHC Lab Test Clinic appointment ({res.package_names}) is confirmed for {lcp.booking_date} at {lcp.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = res.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                        {
                                            { "Booking Date",    lcp.booking_date },
                                            { "Booking Time",    lcp.booking_time },
                                            { "Packages",        res.package_names },
                                            { "Mode",            "Clinic" },
                                            { "Clinic Location", res.direction_link },
                                        },
                                    });
                                }
                            }
                        }
                        else if (snapshot.consult_type_id == 3)
                        {
                            if (!string.IsNullOrEmpty(res.phone_no))
                            {
                                var lhp = new ChcHomeVisitAppointmentsPatientReqDTO
                                {
                                    phone_no = res.phone_no,
                                    patient_name = res.patient_name,
                                    package_name = res.package_names,
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today
                                        .Add(res.consultation_time ?? TimeSpan.Zero)
                                        .ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    house_no_and_name = res.house_no_and_name,
                                    street_name = res.street_name,
                                    city = res.city,
                                    postal_code = res.postal_code,
                                };

                                await _iqberrychatService.Chc_HomeVisit_Appointments_Patient(lhp);

                                if (res.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "🏠 Lab Test Home Collection Booked!",
                                        Body = $"🏠 Vanakkam! Your CHC Lab Test Home Collection ({res.package_names}) is confirmed for {lhp.booking_date} at {lhp.booking_time}. All details are available in your CHC Pharmacy App! 📱✨",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = res.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                        {
                                            { "Booking Date", lhp.booking_date },
                                            { "Booking Time", lhp.booking_time },
                                            { "Packages",     res.package_names },
                                            { "Mode",         "Home Collection" },
                                            { "Address",      $"{res.house_no_and_name}, {res.city} - {res.postal_code}" },
                                        },
                                    });
                                }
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
    }
}





