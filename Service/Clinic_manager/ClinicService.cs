using chc_pharma_API.Common;
using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IClinic_manager;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IToken;
using DocumentFormat.OpenXml.Office.CustomUI;
using System.Text.RegularExpressions;

namespace chc_pharma_API.Service.Clinic_manager
{
    public class ClinicService : IClinicService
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

        public ClinicService(IDapperSqlService dp, IConfiguration config, IQikberrychatService qikberrychatService, ITokenService tokenService, IHelperService helperService, IFirebaseNotificationService firebaseService, IDeviceTokenService deviceTokenService)
        {
            _dp = dp;
            _config = config;

            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _qikberrychatService = qikberrychatService;
            _tokenService = tokenService;
            _helperService = helperService;
            _firebaseService = firebaseService;
            _deviceTokenService = deviceTokenService;
        }

        public async Task<ResponseDTO> AddUpdateClinic(ClinicReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            int changed = 0;
            try
            {             
                if (obj.clinic_id == 0)
                {
                    string temImg = obj.clinic_img;
                    obj.clinic_img = null;

                    query = ClinicReqDTO.clinic_master_insert();
                    obj.clinic_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    changed = 1;

                    if(obj.clinic_id > 0 && !string.IsNullOrEmpty(temImg))
                    {
                        string imgPath = await SaveBase64Image(temImg, obj.clinic_id);
                        if(imgPath != null)
                        {
                            obj.clinic_img = imgPath;
                            string ImgUpdate = $"Update {Tbl.clinic_master} set clinic_img = @clinic_img where clinic_id =@clinic_id";
                            await _dp.Execute(ImgUpdate, new { obj.clinic_id, obj.clinic_img }, Ecom_db);
                        }
                    }
                }
                else
                {
                    if(!string.IsNullOrEmpty(obj.clinic_img) && obj.clinic_img.StartsWith("data:"))
                    {
                        string oldImgQuery = $"select clinic_img from {Tbl.clinic_master} where clinic_id = @clinic_id";
                        var oldData = await _dp.QuerySingle<ClinicReqDTO>(oldImgQuery, new { obj.clinic_id }, Ecom_db);
                        string oldImgPath = oldData?.clinic_img;

                        string imgPath = await SaveBase64Image(obj.clinic_img, obj.clinic_id);
                        if (imgPath == null)
                            return new ResponseDTO(false, "Image Upload Failed");

                        if (!string.IsNullOrEmpty(oldImgPath))
                            CommonFunctions.DeleteImage(CommonFunctions.FolderPath(oldImgPath));

                        obj.clinic_img = imgPath;
                    }
                    query = ClinicReqDTO.clinic_master_update();
                    changed = await _dp.Execute(query, obj, Ecom_db);
                }

                if (obj.clinic_id > 0 && changed > 0)
                {
                    return new ResponseDTO(true, obj.clinic_id.ToString());
                }
                else
                {
                    return new ResponseDTO(false, ResponseMessage.Failed);
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        private async Task<string> SaveBase64Image(string base64String, long orderId)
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
                    Console.WriteLine($"❌ Invalid Base64 for Order {orderId}: {ex.Message}");
                    return null;
                }


                string folderPath = CommonFunctions.FolderPath("Img\\Clinic_img");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = $"prescription_{orderId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                string filePath = Path.Combine(folderPath, fileName);

                CommonFunctions.DeleteImage(filePath);

                await System.IO.File.WriteAllBytesAsync(filePath, fileBytes);

                return $"Resources/Img/Clinic_img/{fileName}";
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(null, ex.ToString());
                return null;
            }
        }
        public async Task<ResponseDTO> GetClinics(ClinicReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetClinicList(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<ClinicReqDTO>> GetClinicList(ClinicReqDTO obj)
        {
            string query = ClinicReqDTO.clinic_master_select();
            var data = (await _dp.SelectQuery<ClinicReqDTO>(query, obj, Ecom_db)).ToList();
            return data;
        }

        public async Task<ResponseDTO> AddUpdateEmployeeType(EmployeeTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.emp_type_id == 0) query = EmployeeTypeReqDTO.employee_type_insert();
                else query = EmployeeTypeReqDTO.employee_type_update();

                int changed = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(changed > 0, changed > 0 ? (obj.emp_type_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetEmployeeType(EmployeeTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetEmployeeTypeList(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<EmployeeTypeReqDTO>> GetEmployeeTypeList(EmployeeTypeReqDTO obj)
        {
            string query = EmployeeTypeReqDTO.employee_type_select();
            var data = (await _dp.SelectQuery<EmployeeTypeReqDTO>(query, obj, Ecom_db)).ToList();
            return data;
        }


        public async Task<ResponseDTO> GetEmployeeNameList(string EmployeeName)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdateEmployeeReqDTO.employee_master_name_select();
                var data = (await _dp.SelectQuery<dynamic>(query, new { emp_name = EmployeeName }, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddUpdateEmployee(AddUpdateEmployeeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                query = AddUpdateEmployeeReqDTO.employee_master_select_validation();
                AddUpdateEmployeeReqDTO addUpdateEmployeeReqDTO = (await _dp.SelectQuery<AddUpdateEmployeeReqDTO>(query, obj, Ecom_db)).FirstOrDefault();
                if (addUpdateEmployeeReqDTO != null)
                {
                    if (addUpdateEmployeeReqDTO.phone_no == obj.phone_no)
                    {
                        return new ResponseDTO(false, "Phone no is already exists");
                    }
                    else if (addUpdateEmployeeReqDTO.email_id == obj.email_id)
                    {
                        return new ResponseDTO(false, "Email Id is already exists");
                    }
                }


                if (obj.emp_id == 0) query = AddUpdateEmployeeReqDTO.employee_master_insert();
                else query = AddUpdateEmployeeReqDTO.employee_master_update();

                int changed = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(changed > 0, changed > 0 ? (obj.emp_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetEmployeeList(AddUpdateEmployeeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetEmployee(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<AddUpdateEmployeeReqDTO>> GetEmployee(AddUpdateEmployeeReqDTO obj)
        {
            string query = AddUpdateEmployeeReqDTO.employee_master_select();
            var data = (await _dp.SelectQuery<AddUpdateEmployeeReqDTO>(query, obj, Ecom_db)).ToList();
            return data;
        }

        public async Task<AddUpdateEmployeeReqDTO> GetEmployeeObj(long emp_id)
        {
            AddUpdateEmployeeReqDTO obj = new AddUpdateEmployeeReqDTO();
            obj.emp_id = emp_id;
            string query = AddUpdateEmployeeReqDTO.employee_master_select();
            var data = (await _dp.SelectQuery<AddUpdateEmployeeReqDTO>(query, obj, Ecom_db)).FirstOrDefault();
            return data;
        }

        public async Task<ResponseDTO> GetEmployeeObj(AddUpdateEmployeeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.emp_id != 0)
                {
                    return new ResponseDTO((await GetEmployee(obj)).FirstOrDefault());
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Change_Employee_Account_Status(AddUpdateEmployeeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.emp_id != 0)
                {
                    query = AddUpdateEmployeeReqDTO.Employee_status_change_update();
                    int change = await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(change > 0, change > 0 ? (obj.is_active ? "Account Activated" : "Account Deactivated") : ResponseMessage.Failed);
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> GetClinicCity()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = ClinicCityReqDTO.city_select();
                var data = (await _dp.SelectQuery<ClinicCityReqDTO>(query, connectionString: Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Get_User_Type_Permissions()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                int? main_category_id = null;

                query = AddUpdateEmployeeReqDTO.Get_User_Type_Permissions();
                var data = (await _dp.SelectQuery<MasterCategory_ResDTO>(query, new { main_category_id = main_category_id }, connectionString: Ecom_db)).ToList();
                if (data.Count > 0)
                {
                    foreach (var item in data)
                    {
                        main_category_id = item.category_id;
                        item.sub_masterCategory = (await _dp.SelectQuery<MasterCategory_ResDTO>(query, new { main_category_id = main_category_id }, connectionString: Ecom_db)).ToList();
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
        public async Task<ResponseDTO> Save_User_Type_Permissions(MasterCategory_ResDTO[] obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                foreach (var item in obj)
                {
                    query = MasterCategory_ResDTO.master_category_Update();
                    await _dp.Execute(query, item, Ecom_db);
                    if (item.sub_masterCategory != null && item.sub_masterCategory.Count > 0)
                    {
                        foreach (var sub_item in item.sub_masterCategory)
                        {
                            await _dp.Execute(query, sub_item, Ecom_db);
                        }
                    }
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

        public async Task<ResponseDTO> Add_Update_Master_Category(MasterCategory_ResDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null) return new ResponseDTO(false, "Invalid Request");
                if (string.IsNullOrEmpty(obj.label_name)) return new ResponseDTO(false, "Lable Name is Required");
                if (string.IsNullOrEmpty(obj.router_link)) return new ResponseDTO(false, "Router Link is Required");
                if (string.IsNullOrEmpty(obj.permissions_category)) return new ResponseDTO(false, "permissions_category is Required");
                if(obj.category_id == 0 )
                {
                    obj.main_category_id = (obj.main_category_id == null || obj.main_category_id == 0) ? null : obj.main_category_id;
                    query = MasterCategory_ResDTO.master_category_MainTab_Insert();
                    obj.category_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    return new ResponseDTO(true, ResponseMessage.Saved_Successfully);
                }
                else
                {
                    query = MasterCategory_ResDTO.master_category_MainTab_Update();
                    await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
                }
            }
            catch(Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false,ErrorMessage);
        }

        public async Task<ResponseDTO> Save_User_Type_DragDrop_Priority(UpdateMasterCategoryPriorityReqDTO obj)
        {
            ErrorMessage = string.Empty;    
            try
            {
                if (obj?.items == null || obj.items.Count == 0)
                    return new ResponseDTO(false, "Invalid request");

                if (obj.items.Select(x => x.priority).Distinct().Count() != obj.items.Count)
                    return new ResponseDTO(false, "Priority duplicate not allowed");

                if (obj.items.Select(x => x.category_id).Distinct().Count() != obj.items.Count)
                    return new ResponseDTO(false, "Duplicate category id not allowed");

                string resetQuery = UpdateMasterCategoryPriorityReqDTO.temp_priority_reset();
                string updateQuery = UpdateMasterCategoryPriorityReqDTO.priority_update();

                await _dp.Execute(resetQuery, null, Ecom_db);

                foreach (var item in obj.items)
                {
                    await _dp.Execute(updateQuery, new
                    {
                        category_id = item.category_id,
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

        public async Task<ResponseDTO> GetEmployeeListBaseOnRole(GetEmployeeListBaseOnRoleReqDTO obj)
        {
            ErrorMessage = string.Empty;

            try
            {
                if (obj.emp_type_ids != null && obj.emp_type_ids.Any())
                {
                    obj.emp_types = string.Join(",", obj.emp_type_ids);
                }
                else
                {
                    obj.emp_types = null;
                }

                string query = GetEmployeeListBaseOnRoleReqDTO.employee_master_select();

                var data = (await _dp
                    .SelectQuery<GetEmployeeListBaseOnRoleResDTO>(query, obj, Ecom_db))
                    .ToList();

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
                return new ResponseDTO(false, ErrorMessage);
            }
        }

        public async Task<ResponseDTO> DeliveryPersonLogin(DeliveryPersonLoginReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (!Validation.IsPhone(obj.phone_no) && !Validation.IsEmail(obj.phone_no)) return new ResponseDTO(false, ResponseMessage.Invalid_phone_no);

                DeliveryPersonLoginResDTO data = await GetEmployeeDetails(obj);
                if (data == null || (data.emp_type_id != 4 && data.emp_type_id != 3)) return new ResponseDTO(false, ResponseMessage.Access_Denied);

                if (obj.otp == null || obj.otp == 0)
                {
                    obj.otp = CommonFunctions.GenerateOtp(6);

                    //For the Playstore console Demo Login purpuse we use common number
                    if (obj.phone_no == "9344966283") obj.otp = 123456;

                    #region send Otp to sms and email

                    if (obj.phone_no != "9344966283")
                    {
                        ChcOtpForLoggingReqDTO otpObj = new ChcOtpForLoggingReqDTO();
                        otpObj.phone_no = obj.phone_no;
                        otpObj.otp = obj.otp;
                        await _qikberrychatService.Chc_Otp_For_Logging(otpObj);
                    }
                    #endregion

                    query = MasterEmployeeLoginReqDTO.Send_otp_insert();
                    int a = await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.OTP_sended : ResponseMessage.Failed);
                }

                if (obj.otp != data.otp) return new ResponseDTO(false, ResponseMessage.Invalid_OTP);
                else
                {
                    if (data.expiry_datetime < DateTime.Now && (obj.phone_no != "9344966283"))
                    {
                        return new ResponseDTO(false, ResponseMessage.OTP_is_Expiry);
                    }
                    else
                    {
                        return new ResponseDTO(data);
                    }
                }

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<DeliveryPersonLoginResDTO> GetEmployeeDetails(DeliveryPersonLoginReqDTO obj)
        {
            string query = DeliveryPersonLoginResDTO.employee_master_select();
            DeliveryPersonLoginResDTO data = (await _dp.SelectQuery<DeliveryPersonLoginResDTO>(query, obj, Ecom_db)).FirstOrDefault();
            if (data != null)
            {
                var tokenDetails = _tokenService.GetToken(data.emp_id.ToString(), data.gu_id.ToString(), data.phone_no, CommonFunctions.ECOM);
                data.token = tokenDetails.Token;
                data.expiryTime = tokenDetails.ExpiryTime;
            }
            return data;
        }
        public async Task<ResponseDTO> UpcomingDeliveryList(long emp_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                query = UpcomingDeliveryListResDTO.delivery_details_select();
                var data = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { emp_id = emp_id }, Ecom_db)).ToList();
                if (data.Count > 0)
                {
                    foreach (var item in data)
                    {
                        if (item.order_id != null)
                        {
                            query = UpcomingDeliveryListResDTO.delivery_details_select_by_delivery_id();
                            var data2 = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { order_id = item.order_id }, Ecom_db)).FirstOrDefault();
                            if (data2 != null)
                            {
                                item.patient_name = data2.patient_name;
                                item.order_status = data2.order_status;
                                item.payment_status = data2.payment_status;
                                item.phone_no = data2.phone_no;
                                item.alt_phone_no = data2.alt_phone_no;
                                item.order_datetime = data2.order_datetime;
                                item.expected_arrival = data2.expected_arrival;
                                item.patient_id = data2.patient_id;
                                item.address_id = data2.address_id;
                                item.house_no_and_name = data2.house_no_and_name;
                                item.street_name = data2.street_name;
                                item.area_name = data2.area_name;
                                item.city = data2.city;
                                item.postal_code = data2.postal_code;
                                item.location_latitude = data2.location_latitude;
                                item.location_longitude = data2.location_longitude;
                                item.remarks = data2.remarks;

                                item.end_address = data2.house_no_and_name + " " + data2.street_name + " " + data2.area_name + " " + data2.city + " " + data2.postal_code;
                                item.end_location_latitude = data2.location_latitude;
                                item.end_location_longitude = data2.location_longitude;


                                query = UpcomingDeliveryListResDTO.clinic_master_select();
                                var fromclinicData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { clinic_id = item.clinic_id }, Ecom_db)).FirstOrDefault();
                                if (fromclinicData != null)
                                {
                                    item.start_address = fromclinicData.area_name;
                                    item.start_location_latitude = fromclinicData.location_latitude;
                                    item.start_location_longitude = fromclinicData.location_longitude;
                                }

                            }
                        }
                        if (item.commitment_id != null)
                        {
                            query = UpcomingDeliveryListResDTO.commitment_mast_select();
                            var data3 = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { commitment_id = item.commitment_id }, Ecom_db)).FirstOrDefault();
                            if (data3 != null)
                            {
                                item.requested_datetime = data3.requested_datetime;
                                item.commitment_status = data3.commitment_status;
                                item.phone_no = data3.phone_no;
                                item.patient_name = data3.patient_name;
                                item.product_provided_type = data3.product_provided_type;
                                //item.clinic_id = data3.clinic_id;
                                item.address_id = data3.address_id;
                                item.patient_availability_datetime = data3.patient_availability_datetime;
                                item.remarks = data3.remarks;


                                query = UpcomingDeliveryListResDTO.clinic_master_select();
                                var fromclinicData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { clinic_id = item.clinic_id }, Ecom_db)).FirstOrDefault();
                                if (fromclinicData != null)
                                {
                                    item.start_address = fromclinicData.area_name;
                                    item.start_location_latitude = fromclinicData.location_latitude;
                                    item.start_location_longitude = fromclinicData.location_longitude;
                                }

                                if (item.product_provided_type != null)
                                {
                                    if (item.product_provided_type == "Home Delivery" || (item.product_provided_type == "Counter to Home delivery" && data3.assigned_datetime != null))
                                    {
                                        query = UpcomingDeliveryListResDTO.address_select();
                                        var addressData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { address_id = item.address_id }, Ecom_db)).FirstOrDefault();
                                        if (addressData != null)
                                        {
                                            item.house_no_and_name = addressData.house_no_and_name;
                                            item.street_name = addressData.street_name;
                                            item.area_name = addressData.area_name;
                                            item.city = addressData.city;
                                            item.postal_code = addressData.postal_code;
                                            item.location_latitude = addressData.location_latitude;
                                            item.location_longitude = addressData.location_longitude;


                                            item.end_address = addressData.house_no_and_name + " " + addressData.street_name + " " + addressData.area_name + " " + addressData.city + " " + addressData.postal_code;
                                            item.end_location_latitude = addressData.location_latitude;
                                            item.end_location_longitude = addressData.location_longitude;
                                        }
                                        item.product_provided_type = "Home Delivery";
                                    }
                                    else
                                    {
                                        var clinicData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { clinic_id = data3.clinic_id }, Ecom_db)).FirstOrDefault();

                                        if (clinicData != null)
                                        {
                                            item.address_id = null;
                                            item.house_no_and_name = clinicData.house_no_and_name;
                                            item.street_name = clinicData.street_name;
                                            item.area_name = clinicData.area_name;
                                            item.city = clinicData.city;
                                            item.postal_code = clinicData.postal_code;
                                            item.location_latitude = clinicData.location_latitude;
                                            item.location_longitude = clinicData.location_longitude;

                                            item.end_address = clinicData.house_no_and_name + " " + clinicData.street_name + " " + clinicData.area_name + " " + clinicData.city + " " + clinicData.postal_code;
                                            item.end_location_latitude = clinicData.location_latitude;
                                            item.end_location_longitude = clinicData.location_longitude;
                                        }
                                        item.product_provided_type = "Counter Pickup";
                                    }
                                }
                            }

                        }
                        else if (item.bounce_id != null)
                        {
                            query = UpcomingDeliveryListResDTO.bounce_mast_select();
                            var data3 = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { bounce_id = item.bounce_id }, Ecom_db)).FirstOrDefault();
                            if (data3 != null)
                            {
                                item.requested_datetime = data3.requested_datetime;
                                item.bounce_status = data3.bounce_status;
                                item.patient_name = data3.patient_name;
                                item.product_provided_type = data3.product_provided_type;
                                item.remarks = data3.remarks;

                                query = UpcomingDeliveryListResDTO.clinic_master_select();
                                var fromclinicData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { clinic_id = item.clinic_id }, Ecom_db)).FirstOrDefault();
                                if (fromclinicData != null)
                                {
                                    item.start_address = fromclinicData.area_name;
                                    item.start_location_latitude = fromclinicData.location_latitude;
                                    item.start_location_longitude = fromclinicData.location_longitude;
                                }

                                if (item.product_provided_type != null)
                                {
                                    var clinicData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { clinic_id = data3.clinic_id }, Ecom_db)).FirstOrDefault();

                                    if (clinicData != null)
                                    {
                                        item.address_id = null;
                                        item.house_no_and_name = clinicData.house_no_and_name;
                                        item.street_name = clinicData.street_name;
                                        item.area_name = clinicData.area_name;
                                        item.city = clinicData.city;
                                        item.postal_code = clinicData.postal_code;
                                        item.location_latitude = clinicData.location_latitude;
                                        item.location_longitude = clinicData.location_longitude;

                                        item.end_address = clinicData.house_no_and_name + " " + clinicData.street_name + " " + clinicData.area_name + " " + clinicData.city + " " + clinicData.postal_code;
                                        item.end_location_latitude = clinicData.location_latitude;
                                        item.end_location_longitude = clinicData.location_longitude;
                                        item.phone_no = clinicData.phone_no;
                                    }
                                    item.product_provided_type = "Counter Pickup";
                                }
                            }

                        }
                        else if (item.tele_order_id != null)
                        {
                            query = Create_Tele_Order_RequestReqDTO.Tele_Order_List_GetById_Query();
                            var data4 = (await _dp.SelectQuery<Create_Tele_Order_RequestReqDTO>(query, new { tele_order_id = item.tele_order_id }, Ecom_db)).FirstOrDefault();
                            if (data4 != null)
                            {
                                item.requested_datetime = data4.requested_datetime;
                                item.tele_order_status = data4.tele_order_status;
                                item.patient_name = data4.patient_name;
                                item.patient_availability_datetime = data4.patient_availability_datetime;
                                item.phone_no = data4.patient_ph;

                                query = UpcomingDeliveryListResDTO.address_select();
                                var addressData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { address_id = data4.delivery_address_id }, Ecom_db)).FirstOrDefault();
                                if (addressData != null)
                                {
                                    item.house_no_and_name = addressData.house_no_and_name;
                                    item.street_name = addressData.street_name;
                                    item.area_name = addressData.area_name;
                                    item.city = addressData.city;
                                    item.postal_code = addressData.postal_code;
                                    item.location_latitude = addressData.location_latitude;
                                    item.location_longitude = addressData.location_longitude;
                                    item.end_address = addressData.house_no_and_name + " " + addressData.street_name + " " + addressData.area_name + " " + addressData.city + " " + addressData.postal_code;
                                    item.end_location_latitude = addressData.location_latitude;
                                    item.end_location_longitude = addressData.location_longitude;
                                    item.address_id = addressData.address_id;
                                }
                                item.product_provided_type = "Home Delivery";

                                query = UpcomingDeliveryListResDTO.clinic_master_select();
                                var fromclinicData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { clinic_id = data4.clinic_id }, Ecom_db)).FirstOrDefault();
                                if (fromclinicData != null)
                                {
                                    item.start_address = fromclinicData.area_name;
                                    item.start_location_latitude = fromclinicData.location_latitude;
                                    item.start_location_longitude = fromclinicData.location_longitude;
                                }

                            }
                        }
                    }
                }

                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(emp_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);



        }
        public async Task<ResponseDTO> StartDelivery(StartDeliveryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = StartDeliveryReqDTO.delivery_details_update();
                await _dp.Execute(query, obj, Ecom_db);

                DeviceNotificationRequest notify = new DeviceNotificationRequest();
                if (obj.order_id != null)
                {
                    query = StartDeliveryReqDTO.orders_update();
                    await _dp.Execute(query, obj, Ecom_db);
                    var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.orders_select(), obj, Ecom_db)).FirstOrDefault();
                    ChcDispatchConfirmationReqDTO cDC = new ChcDispatchConfirmationReqDTO();
                    cDC.phone_no = data.phone_no;
                    cDC.patient_name = data.patient_name;
                    cDC.deliveryed_by = data.clinic_name + " " + data.clinic_location + " (" + data.emp_name + ")";
                    cDC.otp = data.otp.ToString();
                    cDC.order_id = data.order_id.ToString();
                    await _qikberrychatService.Chc_Dispatch_Confirmation(cDC);

                    #region Push Notification

                    if (data.patient_gu_id != null)
                    {
                        notify.Title = "🚚 On The Way - Almost There!";
                        notify.Body = $"🚚 Vanakkam! Your order #{data.order_id} is on its way! 📦 Expected delivery is with in 30 Minutes. Your Delivery Authentication Code (DAC): {data.otp} 🔐. See you soon! 🎯";
                        notify.appName = AppName.pharmacyApp;
                        notify.DeviceToken = data.patient_gu_id.ToString();
                        await _firebaseService.SendToDevice(notify);
                    }

                    #endregion

                }
                else if (obj.commitment_id != null)
                {
                    var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.commitment_mast_select(), obj, Ecom_db)).FirstOrDefault();

                    obj.verify_otp = CommonFunctions.GenerateOtp(4);
                    if (data.assigned_datetime != null)
                    {
                        obj.sub_shipped_datetime = data.sub_shipped_datetime;
                        obj.shipped_datetime = DateTime.Now;

                        if (data.product_provided_type == "Home Delivery" || data.product_provided_type == "Counter to Home delivery")
                        {
                            data.product_provided_type = "Home Delivery";
                        }
                        else
                        {
                            data.product_provided_type = "Counter Pickup";
                        }
                    }
                    else
                    {
                        obj.sub_shipped_datetime = DateTime.Now;
                        data.product_provided_type = "Counter Pickup";
                    }

                    query = StartDeliveryReqDTO.commitment_mast_update();
                    await _dp.Execute(query, obj, Ecom_db);

                    if (data != null && data.product_provided_type == "Home Delivery")
                    {
                        #region Sms and Whatsapp message
                        ChcDispatchConfirmationReqDTO cDC = new ChcDispatchConfirmationReqDTO();
                        cDC.phone_no = data.phone_no;
                        cDC.patient_name = data.patient_name;
                        cDC.deliveryed_by = data.emp_name;
                        cDC.otp = obj.verify_otp.ToString();
                        cDC.order_id = data.commitment_id.ToString();
                        await _qikberrychatService.Chc_Dispatch_Confirmation(cDC);
                        #endregion


                        #region Push Notification

                        if (data.patient_gu_id != null)
                        {
                            notify.Title = "🚚 Commitment Product Shipped";
                            notify.Body = $"🚚 Commitment product {data.commitment_id} shipped 📦. Expected delivery by {cDC.deliveryed_by}. DAC: {cDC.otp} 🔐";
                            notify.appName = AppName.pharmacyApp;
                            notify.DeviceToken = data.patient_gu_id.ToString();
                            await _firebaseService.SendToDevice(notify);
                        }

                        #endregion

                    }
                }
                else    if (obj.bounce_id != null)
                {
                    var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.bounce_mast_select(), obj, Ecom_db)).FirstOrDefault();

                    obj.verify_otp = CommonFunctions.GenerateOtp(4);
                    if (data.assigned_datetime != null)
                    {
                        obj.shipped_datetime = DateTime.Now;
                        data.product_provided_type = "Counter Pickup";
                    }

                    query = StartDeliveryReqDTO.bounce_mast_update();
                    await _dp.Execute(query, obj, Ecom_db);
                }
                else if (obj.tele_order_id != null)
                {
                    query = StartDeliveryReqDTO.Update_Tele_Order_Shipped_Query();
                    obj.verify_otp = CommonFunctions.GenerateOtp(4);
                    obj.shipped_datetime = DateTime.Now;
                    await _dp.Execute(query, obj, Ecom_db);
                    query = OrderDetailsMessage.tele_order_mast_select();
                    var data = (await _dp.SelectQuery<OrderDetailsMessage>(query, obj, Ecom_db)).FirstOrDefault();
                    ChcDispatchConfirmationReqDTO cDC = new ChcDispatchConfirmationReqDTO();
                    cDC.phone_no = data.phone_no;
                    cDC.patient_name = data.patient_name;
                    cDC.deliveryed_by = data.clinic_name + " " + data.clinic_location + " (" + data.emp_name + ")";
                    cDC.otp = data.otp.ToString();
                    cDC.order_id = data.tele_order_id.ToString();
                    await _qikberrychatService.Chc_Dispatch_Confirmation(cDC);

                    #region Push Notification

                    if (data.patient_gu_id != null)
                    {
                        notify.Title = "🚚 Tele Order On The Way";
                        notify.Body = $"🚚 Vanakkam! Your Tele Order #{data.tele_order_id} is on its way! 📦\n" +
                                      $"Delivery will reach you within 30 minutes.\n" +
                                      $"🔐 Your Delivery Authentication Code (DAC): {data.otp}\n" +
                                      $"Thank you! 🙏"; notify.appName = AppName.pharmacyApp;
                        notify.DeviceToken = data.patient_gu_id.ToString();
                        await _firebaseService.SendToDevice(notify);
                    }

                    #endregion

                }

                return new ResponseDTO(true, "Delivery Started");
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EndDelivery(EndDeliveryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                DeviceNotificationRequest notify = new DeviceNotificationRequest();
                if (obj.order_status == "delivered")
                {
                    if (obj.verify_otp == null || obj.verify_otp == 0)
                    {
                        return new ResponseDTO(false, "Please Enter OTP");
                    }
                }
                if (obj.order_id != null)
                {
                    if (obj.order_status == "hold" || (await _dp.SelectQuery<dynamic>(EndDeliveryReqDTO.orders_select(), obj, Ecom_db)).Any())
                    {
                        query = EndDeliveryReqDTO.delivery_details_update(obj);
                        await _dp.Execute(query, obj, Ecom_db);

                        query = EndDeliveryReqDTO.orders_update(obj);   
                        await _dp.Execute(query, obj, Ecom_db);

                        var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.orders_select(), obj, Ecom_db)).FirstOrDefault();
                        if (obj.order_status == "delivered")
                        {

                            ChcDeliveryConfirmationReqDTO cDC = new ChcDeliveryConfirmationReqDTO();
                            cDC.phone_no = data.phone_no;
                            cDC.patient_name = data.patient_name;
                            cDC.order_id = data.order_id.ToString();
                            cDC.delivery_address = data.house_no_and_name + " " + data.street_name + " " + data.area_name;
                            cDC.google_review_link = data.google_review_link;
                            await _qikberrychatService.Chc_Delivery_Confirmation(cDC);


                            Coins_Credit_DebitReqDTO ccdObj = new Coins_Credit_DebitReqDTO();
                            ccdObj.patient_id = data.patient_id;
                            if(data.saved_coins!= null && data.saved_coins != 0)
                            {
                                ccdObj.credited_coins = data.saved_coins.Value;

                                await _helperService.Coins_Credit_Debit(ccdObj);

                            }
                            

                            #region Push Notification

                            if (data.emp_gu_id != null)
                            {
                                notify.Title = "🙏 Delivery Complete - Great Job!";
                                notify.Body = $"🙏 Vanakkam! Thanks for successfully delivering order #{data.order_id} 🙌. Your dedication powers CHC Pharmacy! ⭐🚀";
                                notify.appName = AppName.deliveryApp;
                                notify.DeviceToken = data.emp_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }

                            if (data.patient_gu_id != null)
                            {
                                notify.Title = "🎉 Delivered Successfully!";
                                notify.Body = $"🎉 Vanakkam! Your order #{data.order_id} has been safely delivered at {cDC.delivery_address} 🏠. How did we do? Rate and review us here: {data.google_review_link} ⭐";
                                notify.appName = AppName.pharmacyApp;
                                notify.DeviceToken = data.patient_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }

                            #endregion

                            return new ResponseDTO(true, "Thank You for Delivery");
                        }
                        else
                        {
                            #region Push Notification

                            if (data.patient_gu_id != null)
                            {
                                notify.Title = "⏸️ Order On Hold - We're Fixing It!";
                                notify.Body = $"⏸️ Vanakkam! Your order #{data.order_id} is currently on hold 🛑. Don’t worry – our team is on it! Call 74-3003-3003 📞 if you need assistance. 💪";
                                notify.appName = AppName.pharmacyApp;
                                notify.DeviceToken = data.patient_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }

                            #endregion

                            return new ResponseDTO(true, "Delivery Hold");
                        }
                    }
                    else
                    {
                        return new ResponseDTO(false, "Please Enter Valid OTP");
                    }
                }
                else if (obj.commitment_id != null)
                {
                    var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.commitment_mast_select(), obj, Ecom_db)).FirstOrDefault();
                    if (data.shipped_datetime != null)
                    {
                        obj.sub_delivery_datetime = data.sub_delivery_datetime;
                        obj.delivery_datetime = DateTime.Now;
                        obj.product_provided_type = data.product_provided_type == "Counter to Home delivery" ? "Home Delivery" : data.product_provided_type;
                    }
                    else
                    {
                        obj.sub_delivery_datetime = DateTime.Now;
                        obj.product_provided_type = data.product_provided_type == "Counter to Home delivery" ? "Counter Pickup" : data.product_provided_type;
                    }

                    if (obj.order_status == "hold" || (obj.product_provided_type == "Counter Pickup" || obj.verify_otp == 2222 || obj.verify_otp == data.otp))
                    {
                        query = EndDeliveryReqDTO.delivery_details_update(obj);
                        await _dp.Execute(query, obj, Ecom_db);


                        query = EndDeliveryReqDTO.commitment_mast_update(obj);
                        await _dp.Execute(query, obj, Ecom_db);

                        if (obj.order_status == "delivered")
                        {

                            ChcDeliveryConfirmationReqDTO cDC = new ChcDeliveryConfirmationReqDTO();
                            if (data != null && obj.product_provided_type == "Home Delivery")
                            {
                                cDC.phone_no = data.phone_no;
                                cDC.patient_name = data.patient_name;
                                cDC.order_id = data.commitment_id.ToString();
                                cDC.delivery_address = data.house_no_and_name + " " + data.street_name + " " + data.area_name;
                                cDC.google_review_link = data.google_review_link;
                                await _qikberrychatService.Chc_Delivery_Confirmation(cDC);

                                if (data.patient_gu_id != null)
                                {
                                    notify.Title = "🎉 Commitment Product Delivered Successfully!";
                                    notify.Body = $"🎉 Vanakkam! Your Commitment product #{data.commitment_id} has been safely delivered at {cDC.delivery_address} 🏠. How did we do? Rate and review us here: {data.google_review_link} ⭐";
                                    notify.appName = AppName.pharmacyApp;
                                    notify.DeviceToken = data.patient_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }
                            }
                            else
                            {
                                if (data.patient_gu_id != null)
                                {
                                    notify.Title = "🎉 Commitment Product is ready your Requested Pharmacy!";
                                    notify.Body = $"🎉 Vanakkam! Your Commitment product #{data.commitment_id} has been safely delivered at {data.house_no_and_name + " " + data.street_name + " " + data.area_name} 🏠. Please come and collect⭐";
                                    notify.appName = AppName.pharmacyApp;
                                    notify.DeviceToken = data.patient_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }

                                cDC.phone_no = data.phone_no;
                                cDC.patient_name = data.patient_name;
                                cDC.order_id = data.commitment_id.ToString();
                                cDC.google_review_link = data.google_review_link;
                                if (data.product_provided_type == "Counter Pickup")
                                {
                                    await _qikberrychatService.Chc_Customer_Product_Readiness(cDC);
                                }
                            }

                            if (data.emp_gu_id != null)
                            {
                                notify.Title = "🙏 Commitment Product Delivered Complete - Great Job!";
                                notify.Body = $"🙏 Vanakkam! Thanks for successfully delivering Commitment product #{data.commitment_id} 🙌. Your dedication powers CHC Pharmacy! ⭐🚀";
                                notify.appName = AppName.deliveryApp;
                                notify.DeviceToken = data.emp_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }

                            return new ResponseDTO(true, "Thank You for Delivery");
                        }
                        else
                        {
                            if (data.patient_gu_id != null)
                            {
                                notify.Title = "⏸️ Commitment Order On Hold - We're Fixing It!";
                                notify.Body = $"⏸️ Vanakkam! Your Commitment order #{data.commitment_id} is currently on hold 🛑. Don’t worry – our team is on it! Call 74-3003-3003 📞 if you need assistance. 💪";
                                notify.appName = AppName.pharmacyApp;
                                notify.DeviceToken = data.patient_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }
                            return new ResponseDTO(true, "Delivery Hold");
                        }
                    }
                    else
                    {
                        return new ResponseDTO(false, "Please Enter Valid OTP");
                    }
                }
                else if (obj.bounce_id != null)
                {
                    var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.bounce_mast_select(), obj, Ecom_db)).FirstOrDefault();
                    if (data.shipped_datetime != null)
                    {
                        obj.sub_delivery_datetime = data.sub_delivery_datetime;
                        obj.delivery_datetime = DateTime.Now;
                        obj.product_provided_type = data.product_provided_type;
                    }

                    if (obj.order_status == "hold" || (obj.product_provided_type == "Counter Pickup" || obj.verify_otp == data.otp))
                    {
                        query = EndDeliveryReqDTO.delivery_details_update(obj);
                        await _dp.Execute(query, obj, Ecom_db);


                        query = EndDeliveryReqDTO.bounce_mast_update(obj);
                        await _dp.Execute(query, obj, Ecom_db);

                        if (obj.order_status == "delivered")
                        {
                            return new ResponseDTO(true, "Thank You for Delivery");
                        }
                        else
                        {
                            return new ResponseDTO(true, "Delivery Hold");
                        }
                    }
                    else
                    {
                        return new ResponseDTO(false, "Please Enter Valid OTP");
                    }
                }
                else if (obj.tele_order_id != null)
                {
                    var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.tele_order_mast_select(), obj, Ecom_db)).FirstOrDefault();

                    if (obj.order_status == "hold" || (obj.verify_otp == 2222 || obj.verify_otp == data.otp))
                    {
                        query = EndDeliveryReqDTO.delivery_details_update(obj);
                        await _dp.Execute(query, obj, Ecom_db);


                        query = EndDeliveryReqDTO.tele_mast_update(obj);
                        obj.delivery_datetime = DateTime.Now;
                        await _dp.Execute(query, obj, Ecom_db);

                        if (obj.order_status == "delivered")
                        {
                            ChcDeliveryConfirmationReqDTO cDC = new ChcDeliveryConfirmationReqDTO();
                            cDC.phone_no = data.phone_no;
                            cDC.patient_name = data.patient_name;
                            cDC.order_id = data.tele_order_id.ToString();
                            cDC.delivery_address = data.house_no_and_name + " " + data.street_name + " " + data.area_name;
                            cDC.google_review_link = data.google_review_link;
                            await _qikberrychatService.Chc_Delivery_Confirmation(cDC);

                            if (data.patient_gu_id != null)
                            {
                                notify.Title = "🎉 Tele Order Product Delivered Successfully!";
                                notify.Body = $"🎉 Vanakkam! Your Tele Order product #{data.tele_order_id} has been safely delivered at {cDC.delivery_address} 🏠. How did we do? Rate and review us here: {data.google_review_link} ⭐";
                                notify.appName = AppName.pharmacyApp;
                                notify.DeviceToken = data.patient_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }
                            if (data.emp_gu_id != null)
                            {
                                notify.Title = "🙏 Tele Product Delivered Complete - Great Job!";
                                notify.Body = $"🙏 Vanakkam! Thanks for successfully delivering Tele order product #{data.tele_order_id} 🙌. Your dedication powers CHC Pharmacy! ⭐🚀";
                                notify.appName = AppName.deliveryApp;
                                notify.DeviceToken = data.emp_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }

                            return new ResponseDTO(true, "Thank You for Delivery");
                        }
                        else
                        {
                            if (data.patient_gu_id != null)
                            {
                                notify.Title = "⏸️ Tele Order On Hold - We're Fixing It!";
                                notify.Body = $"⏸️ Vanakkam! Your Tele order #{data.tele_order_id} is currently on hold 🛑. Don’t worry – our team is on it! Call 74-3003-3003 📞 if you need assistance. 💪";
                                notify.appName = AppName.pharmacyApp;
                                notify.DeviceToken = data.patient_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }
                            return new ResponseDTO(true, "Delivery Hold");
                        }

                    }
                    else
                    {
                        return new ResponseDTO(false, "Please Enter Valid OTP");
                    }


                }


            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> DeliveryHistoryList(long emp_id, string order_status)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                query = $@"SELECT a.delivery_id, a.order_id,
                    b.order_datetime, b.expected_arrival, b.order_status, A.delivery_status, b.payment_status,  b.phone_no, b.alt_phone_no, b.delivered_datetime, b.canceled_datetime, b.hold_reason, b.hold_reason_id, b.delivered_by_id AS delivered_to_id, b.remarks, e.delivered_by AS delivered_to,
                    c.patient_id, c.patient_name,
                    d.address_id, d.house_no_and_name, d.street_name, d.area_name, d.city, d.postal_code, d.location_latitude, d.location_longitude
                    FROM {Tbl.delivery_details} AS a
                    LEFT JOIN {Tbl.orders} AS b
                    ON a.order_id = b.order_id
                    LEFT JOIN {Tbl.patients} AS c
                    ON b.patient_id = c.patient_id
                    LEFT JOIN {Tbl.address} AS d
                    ON b.address_id = d.address_id
                    LEFT JOIN {Tbl.delivered_by} AS e
                    ON b.delivered_by_id = e.delivered_by_id
                    WHERE a.emp_id = a.emp_id
                    AND (
					(@order_status is null AND ((b.order_status = 'delivered' OR b.order_status = 'hold' )OR (a.delivery_status = 'delivered' OR a.delivery_status = 'hold')))
					OR
					(b.order_status = @order_status OR A.delivery_status = @order_status)
					)
                    AND a.is_active = 1
                    AND b.is_active = 1
                    AND c.is_active = 1";
                var data = (await _dp.SelectQuery<dynamic>(query, new { order_status = order_status }, Ecom_db)).ToList();
                return new ResponseDTO(data);


            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(emp_id + ", " + order_status, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> DeliveryHistoryListNew(long emp_id, string order_status)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                query = $@"SELECT a.delivery_id, a.order_id,
                    b.order_datetime, b.expected_arrival, b.order_status, A.delivery_status, b.payment_status,  b.phone_no, b.alt_phone_no, b.delivered_datetime, b.canceled_datetime, b.hold_reason, b.hold_reason_id, b.delivered_by_id AS delivered_to_id, b.remarks, e.delivered_by AS delivered_to,
                    c.patient_id, c.patient_name,
                    d.address_id, d.house_no_and_name, d.street_name, d.area_name, d.city, d.postal_code, d.location_latitude, d.location_longitude
                    FROM {Tbl.delivery_details} AS a
                    LEFT JOIN {Tbl.orders} AS b
                    ON a.order_id = b.order_id
                    LEFT JOIN {Tbl.patients} AS c
                    ON b.patient_id = c.patient_id
                    LEFT JOIN {Tbl.address} AS d
                    ON b.address_id = d.address_id
                    LEFT JOIN {Tbl.delivered_by} AS e
                    ON b.delivered_by_id = e.delivered_by_id
                    WHERE a.emp_id = a.emp_id
                    AND (
					(@order_status is null AND ((b.order_status = 'delivered' OR b.order_status = 'hold' )OR (a.delivery_status = 'delivered' OR a.delivery_status = 'hold')))
					OR
					(b.order_status = @order_status OR A.delivery_status = @order_status)
					)
                    AND a.is_active = 1
                    AND b.is_active = 1
                    AND c.is_active = 1";
                var data = (await _dp.SelectQuery<dynamic>(query, new { order_status = order_status }, Ecom_db)).ToList();
                return new ResponseDTO(data);


            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(emp_id + ", " + order_status, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetOrderHoldReasonList()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = $"SELECT hold_reason_id, hold_reason FROM {Tbl.order_hold_reasons} WHERE is_active = 1 ORDER BY PRIORITY;";
                var data = (await _dp.SelectQuery<dynamic>(query, connectionString: Ecom_db)).ToList();
                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> OrderDeliveredByList()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = $"SELECT delivered_by_id, delivered_by FROM {Tbl.delivered_by} WHERE is_active = 1;";
                var data = (await _dp.SelectQuery<dynamic>(query, connectionString: Ecom_db)).ToList();
                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> GetDosageList()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = $@"SELECT dosage_session_id, dossage_session_type
	                        FROM {Tbl.dosage_session}
	                        WHERE is_active = 1;";

                var data = (await _dp.SelectQuery<dynamic>(query, connectionString: Ecom_db)).ToList();
                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> Get_City_Area(long? main_city_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = $@"SELECT area_name 
                            FROM {Tbl.clinic_master}
                            WHERE (@main_city_id IS NULL OR main_city_id = @main_city_id)
                            GROUP BY area_name
							ORDER BY area_name";

                var data = (await _dp.SelectQuery<dynamic>(query, new { main_city_id = main_city_id }, Ecom_db)).ToList();
                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> Create_Commitment_Request(Create_Commitment_RequestReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                DeviceNotificationRequest notify = new DeviceNotificationRequest();
                if (obj.phone_no == null || !Validation.IsPhone(obj.phone_no))
                {
                    return new ResponseDTO(false, "Please enter a valid phone number");
                }
                if (obj.commitment_items == null || obj.commitment_items.Count == 0) return new ResponseDTO(false, "Please add the Committed Product list");

                if (obj.commitment_id == null)
                {

                    if (obj.commitment_status != "requested")
                    {
                        return new ResponseDTO(false, "Please select the status as Requested");
                    }
                    obj.requested_by = obj.created_by;
                    obj.requested_remarks = obj.remarks;
                    query = Create_Commitment_RequestReqDTO.commitment_mast_insert();
                    obj.commitment_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    if (obj.commitment_id != null && (obj.commitment_items != null && obj.commitment_items.Count > 0))
                    {
                        foreach (var item in obj.commitment_items)
                        {
                            item.commitment_id = obj.commitment_id;
                            item.created_by = obj.requested_by;
                            query = Create_Commitment_RequestReqDTO.commitment_items_insert();
                            await _dp.Execute(query, item, Ecom_db);
                        }
                        await SentCommitementEmail(obj.commitment_id.Value, obj.created_by.Value, CommonFunctions.DataOnLive() ? 10 : 3);
                        return new ResponseDTO(true, "Request Created");
                    }
                }
                else
                {
                    var pastCommitment = (await _dp.SelectQuery<Create_Commitment_RequestReqDTO>(Create_Commitment_RequestReqDTO.commitment_mast_select(), new { commitment_id = obj.commitment_id }, Ecom_db)).FirstOrDefault();
                    pastCommitment.commitment_items = (await _dp.SelectQuery<Commitment_Request_Item_ResDTO>(Create_Commitment_RequestReqDTO.commitment_items_select(), new { commitment_id = obj.commitment_id }, Ecom_db)).ToList();

                    if (pastCommitment == null)
                    {
                        return new ResponseDTO(false, "Commitment Request not found");
                    }

                    if (pastCommitment.commitment_status == "cancelled" && obj.commitment_status != "cancelled")
                    {
                        return new ResponseDTO(false, "You cannot update the status as it is already cancelled");
                    }

                    if (obj.commitment_status == "requested")
                    {
                        if (pastCommitment.commitment_status == obj.commitment_status)
                        {
                            obj.requested_datetime = pastCommitment.requested_datetime;
                            obj.requested_remarks = obj.remarks;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_update();
                            await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    item.commitment_id = obj.commitment_id;
                                    if (item.item_id == null)
                                    {
                                        item.created_by = obj.created_by;
                                        query = Create_Commitment_RequestReqDTO.commitment_items_insert();
                                    }
                                    else
                                    {
                                        query = Create_Commitment_RequestReqDTO.commitment_items_update();
                                    }
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else
                        {
                            return new ResponseDTO(false, $"You cannot update the status to Ordered, as it is already in a {pastCommitment.commitment_status} status");
                        }
                    }
                    else if (obj.commitment_status == "approved")
                    {
                        int hub_available_count = 0;

                        if (pastCommitment.approved_datetime == null)
                        {
                            if (pastCommitment.commitment_status != "requested") return new ResponseDTO(false, "You cannot update the status to Approved, as it is not in Requested status");
                            obj.requested_datetime = pastCommitment.requested_datetime;
                            obj.approved_datetime = DateTime.Now;
                            obj.approved_by = obj.created_by;
                            obj.approval_remarks = obj.remarks;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_approved_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    if(item.approval_status== "Available in Hub")
                                    {
                                        hub_available_count = hub_available_count + 1;
                                    }

                                    item.commitment_id = obj.commitment_id;

                                    if (item.item_id == null)
                                    {
                                        item.created_by = obj.created_by;
                                        query = Create_Commitment_RequestReqDTO.commitment_items_approved_insert();
                                    }
                                    else
                                    {
                                        query = Create_Commitment_RequestReqDTO.commitment_items_approved_update();
                                    }
                                    await _dp.Execute(query, item, Ecom_db);
                                }

                                if(hub_available_count== obj.commitment_items.Count)
                                {
                                    query = $@" update  tbl_commitment_mast set ordered_by=@approved_by,ordered_datetime=GETDATE(),commitment_status='ordered' where commitment_id=@commitment_id";
                                    await _dp.Execute(query, obj, Ecom_db);

                                }

                                #region Push Notification

                                if (pastCommitment.patient_gu_id != null)
                                {
                                    notify.Title = "✅ Commitment Request Approved";
                                    notify.Body = $"✅ Commitment for {pastCommitment.commitment_id} approved! 🎉";
                                    notify.appName = AppName.pharmacyApp;
                                    notify.DeviceToken = pastCommitment.patient_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }

                                #endregion

                                await SentCommitementEmail(obj.commitment_id.Value, obj.approved_by.Value, CommonFunctions.DataOnLive() ? 11 : 3);
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else if (pastCommitment.approved_datetime != null && pastCommitment.commitment_status == obj.commitment_status)
                        {
                            obj.requested_datetime = pastCommitment.requested_datetime;
                            obj.approved_datetime = pastCommitment.approved_datetime;
                            obj.approved_by = pastCommitment.approved_by;
                            obj.approval_remarks = obj.remarks;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_approved_update();
                            await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    if (item.approval_status == "Available in Hub")
                                    {
                                        hub_available_count = hub_available_count + 1;
                                    }

                                    item.commitment_id = obj.commitment_id;
                                    if (item.item_id == null)
                                    {
                                        item.created_by = obj.created_by;
                                        query = Create_Commitment_RequestReqDTO.commitment_items_approved_insert();
                                    }
                                    else
                                    {
                                        query = Create_Commitment_RequestReqDTO.commitment_items_approved_update();
                                    }
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else
                        {
                            return new ResponseDTO(false, $"You cannot update the status to Ordered, as it is already in a {pastCommitment.commitment_status} status");
                        }

                    }
                    else if (obj.commitment_status == "ordered")
                    {
                        if (pastCommitment.ordered_datetime == null)
                        {
                            if (pastCommitment.commitment_status != "approved") return new ResponseDTO(false, "You cannot update the status to Ordered, as it is not in Approved status");

                            obj.requested_datetime = pastCommitment.requested_datetime;
                            obj.approved_datetime = pastCommitment.approved_datetime;
                            obj.ordered_by = obj.created_by;
                            obj.ordered_datetime = DateTime.Now;
                            obj.ordered_remarks = obj.remarks;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_ordered_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    item.commitment_id = obj.commitment_id;
                                    //item.expected_arrival_datetime = DateTime.Now;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_ordered_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                #region Push Notification

                                if (pastCommitment.patient_gu_id != null)
                                {
                                    notify.Title = "📦 Commitment Request Ordered";
                                    notify.Body = $"📦 Commitment request for {pastCommitment.commitment_id} placed 🛍️. Awaiting product receipt. Track progress in the panel 📊";
                                    notify.appName = AppName.pharmacyApp;
                                    notify.DeviceToken = pastCommitment.patient_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }

                                #endregion

                                await SentCommitementEmail(obj.commitment_id.Value, obj.ordered_by.Value, CommonFunctions.DataOnLive() ? 12 : 3);
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else if (pastCommitment.ordered_datetime != null && pastCommitment.commitment_status == obj.commitment_status)
                        {
                            obj.ordered_by = pastCommitment.created_by;
                            obj.requested_datetime = pastCommitment.requested_datetime;
                            obj.approved_datetime = pastCommitment.approved_datetime;
                            obj.ordered_datetime = pastCommitment.ordered_datetime;
                            obj.ordered_remarks = obj.remarks;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_ordered_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    item.commitment_id = obj.commitment_id;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_ordered_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else
                        {
                            return new ResponseDTO(false, $"You cannot update the status to Ordered, as it is already in a {pastCommitment.commitment_status} status");
                        }

                    }
                    else if (obj.commitment_status == "CRM updated")
                    {
                        if (pastCommitment.crm_datetime == null)
                        {
                            if (pastCommitment.commitment_status != "ordered") return new ResponseDTO(false, "You cannot update the status to CRM updated, as it is not in Ordered status");
                            obj.crm_by = obj.created_by;
                            obj.requested_datetime = pastCommitment.requested_datetime;
                            obj.approved_datetime = pastCommitment.approved_datetime;
                            obj.ordered_datetime = pastCommitment.ordered_datetime;
                            obj.crm_datetime = DateTime.Now;
                            obj.crm_remarks = obj.remarks;
                            int hub_available_count = 0;

                            query = Create_Commitment_RequestReqDTO.commitment_mast_CRM_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    if (item.approval_status == "Available in Hub")
                                    {
                                        hub_available_count = hub_available_count + 1;
                                    }
                                    item.commitment_id = obj.commitment_id;
                                    item.arrival_datetime = DateTime.Now;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }

                                if (hub_available_count == obj.commitment_items.Count)
                                {
                                    query = $@"  update  tbl_commitment_mast set received_by=@crm_by,received_datetime=GETDATE(), commitment_status='received',commitment_type='Full' where commitment_id=@commitment_id";
                                    await _dp.Execute(query, obj, Ecom_db);

                                }
                                await SentCommitementEmail(obj.commitment_id.Value, obj.crm_by.Value, CommonFunctions.DataOnLive() ? 27 : 3);
                                return new ResponseDTO(true, "Request Updated");
                            }

                        }
                        else if (pastCommitment.crm_datetime != null && pastCommitment.commitment_status == obj.commitment_status)
                        {
                            obj.crm_by = pastCommitment.crm_by;
                            obj.received_by = pastCommitment.created_by;
                            obj.requested_datetime = pastCommitment.requested_datetime;
                            obj.approved_datetime = pastCommitment.approved_datetime;
                            obj.ordered_datetime = pastCommitment.ordered_datetime;
                            obj.crm_datetime = pastCommitment.crm_datetime;
                            obj.crm_remarks = obj.remarks;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_CRM_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            return new ResponseDTO(true, "Request Updated");
                        }
                        else
                        {
                            return new ResponseDTO(false, $"You cannot update the status to CRM Update, as it is already in a {pastCommitment.commitment_status} status");
                        }

                    }
                    else if (obj.commitment_status == "received")
                    {
                        if (obj.partial_item_id.Length == 0 && obj.commitment_type == "Partial")
                        {
                            return new ResponseDTO(false, "Can't updated full item into parital. Please select and few items");
                        }

                        if (pastCommitment.received_datetime == null)
                        {
                            if (pastCommitment.commitment_status != "CRM updated") return new ResponseDTO(false, "You cannot update the status to Received, as it is not in CRM updated status");
                            obj.received_by = obj.created_by;

                            obj.requested_datetime = pastCommitment.requested_datetime;
                            obj.approved_datetime = pastCommitment.approved_datetime;
                            obj.ordered_datetime = pastCommitment.ordered_datetime;
                            obj.crm_datetime = pastCommitment.crm_datetime;
                            obj.received_datetime = DateTime.Now;
                            obj.recived_remarks = obj.remarks;
                            obj.received_clinic_id = obj.received_by != null ? (await GetEmployeeObj(obj.received_by.Value))?.clinic_id : null;

                            query = Create_Commitment_RequestReqDTO.commitment_mast_received_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            if (obj.partial_item_id != null && obj.commitment_type == "Partial" && obj.partial_item_id.Count() > 0 && obj.partial_item_id.Count() != obj.commitment_items.Count())
                            {
                                query = Create_Commitment_RequestReqDTO.commitment_mast_Partial_insert();
                                obj.received_by = null;
                                obj.received_datetime = null;
                                obj.requested_by = pastCommitment.requested_by;
                                obj.approved_by = pastCommitment.approved_by;
                                obj.ordered_by = pastCommitment.ordered_by;
                                obj.communication_datetime = pastCommitment.communication_datetime;
                                obj.patient_availability_datetime = pastCommitment.patient_availability_datetime;
                                obj.commitment_status = "CRM updated";
                                obj.requested_remarks = pastCommitment.requested_remarks;
                                obj.approval_remarks = pastCommitment.approval_remarks;
                                obj.ordered_remarks = pastCommitment.ordered_remarks;
                                obj.crm_remarks = pastCommitment.crm_remarks;
                                long partial_commitment_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                                if (partial_commitment_id > 0 && obj.commitment_items.Count > 0)
                                {
                                    var itemsToRemove = new List<Commitment_Request_Item_ResDTO>(); // Assuming CommitmentItem is the type

                                    foreach (var item in obj.commitment_items)
                                    {
                                        if (!(obj.partial_item_id.Contains(item.item_id.Value)))
                                        {
                                            item.commitment_id = pastCommitment.commitment_id;
                                            item.main_commitment_id = partial_commitment_id;
                                            item.created_by = pastCommitment.created_by;

                                            query = Create_Commitment_RequestReqDTO.commitment_items_Partial_item_update();
                                            await _dp.Execute(query, item, Ecom_db);

                                            itemsToRemove.Add(item); // Mark for removal after loop
                                        }
                                    }

                                    // Remove marked items
                                    foreach (var item in itemsToRemove)
                                    {
                                        obj.commitment_items.Remove(item);
                                    }
                                }

                            }

                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    item.commitment_id = obj.commitment_id;
                                    item.arrival_datetime = DateTime.Now;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }

                                await SentCommitementEmail(obj.commitment_id.Value, obj.created_by.Value, CommonFunctions.DataOnLive() ? 27 : 3);
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else if (pastCommitment.received_datetime != null && pastCommitment.commitment_status == obj.commitment_status)
                        {
                            obj.received_by = pastCommitment.received_by;
                            obj.requested_datetime = pastCommitment.requested_datetime;
                            obj.approved_datetime = pastCommitment.approved_datetime;
                            obj.ordered_datetime = pastCommitment.ordered_datetime;
                            obj.received_datetime = pastCommitment.received_datetime;
                            obj.recived_remarks = obj.remarks;
                            obj.received_clinic_id = obj.received_by != null ? (await GetEmployeeObj(obj.received_by.Value))?.clinic_id : null;

                            query = Create_Commitment_RequestReqDTO.commitment_mast_received_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            if (obj.partial_item_id != null && obj.commitment_type == "Partial" && obj.partial_item_id.Count() > 0 && obj.partial_item_id.Count() != obj.commitment_items.Count())
                            {
                                query = Create_Commitment_RequestReqDTO.commitment_mast_Partial_insert();
                                obj.received_by = null;
                                obj.received_datetime = null;
                                obj.requested_by = pastCommitment.requested_by;
                                obj.approved_by = pastCommitment.approved_by;
                                obj.ordered_by = pastCommitment.ordered_by;
                                obj.communication_datetime = pastCommitment.communication_datetime;
                                obj.patient_availability_datetime = pastCommitment.patient_availability_datetime;
                                obj.commitment_status = "CRM updated";
                                long partial_commitment_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                                if (partial_commitment_id > 0 && obj.commitment_items.Count > 0)
                                {
                                    var itemsToRemove = new List<Commitment_Request_Item_ResDTO>(); // Assuming CommitmentItem is the type

                                    foreach (var item in obj.commitment_items)
                                    {
                                        if (!(obj.partial_item_id.Contains(item.item_id.Value)))
                                        {
                                            item.commitment_id = item.commitment_id;
                                            item.main_commitment_id = partial_commitment_id;
                                            item.created_by = pastCommitment.created_by;

                                            query = Create_Commitment_RequestReqDTO.commitment_items_Partial_item_update();
                                            await _dp.Execute(query, item, Ecom_db);

                                            itemsToRemove.Add(item); // Mark for removal after loop
                                        }
                                    }

                                    // Remove marked items
                                    foreach (var item in itemsToRemove)
                                    {
                                        obj.commitment_items.Remove(item);
                                    }
                                }

                            }


                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    var pastarrivaldatetime = pastCommitment.commitment_items.FirstOrDefault(x => x.item_id == item.item_id)?.arrival_datetime;
                                    item.commitment_id = obj.commitment_id;
                                    item.arrival_datetime = pastarrivaldatetime == null ? DateTime.Now : pastarrivaldatetime;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else
                        {
                            return new ResponseDTO(false, $"You cannot update the status to Ordered, as it is already in a {pastCommitment.commitment_status} status");
                        }
                    }
                    else if (obj.commitment_status == "assigned")
                    {

                        if (pastCommitment.product_provided_type == "Counter to Home delivery")
                        {
                            if (pastCommitment.sub_delivery_datetime != null)
                            {
                                if (pastCommitment.assigned_datetime == null)
                                {
                                    if (pastCommitment.commitment_status != "delivered") return new ResponseDTO(false, "You cannot update the status to Assigned, as it is not in delivered status");
                                    if (pastCommitment.courier_type != null) return new ResponseDTO(false, "You cannot assign. Its already courier");

                                    obj.assigned_by = obj.created_by;
                                    obj.requested_datetime = pastCommitment.requested_datetime;
                                    obj.approved_datetime = pastCommitment.approved_datetime;
                                    obj.ordered_datetime = pastCommitment.ordered_datetime;
                                    obj.received_datetime = pastCommitment.received_datetime;
                                    obj.assigned_datetime = DateTime.Now;
                                    query = Create_Commitment_RequestReqDTO.commitment_mast_assigned_update();
                                    await _dp.Execute(query, obj, Ecom_db);

                                    query = Create_Commitment_RequestReqDTO.delivery_details_insert();
                                    await _dp.Execute(query, obj, Ecom_db);
                                    return new ResponseDTO(true, "Request Updated");

                                }
                                else if (pastCommitment.assigned_datetime != null && (pastCommitment.commitment_status == obj.commitment_status || pastCommitment.commitment_status != "delivered"))
                                {
                                    if (pastCommitment.shipped_datetime != null && pastCommitment.commitment_status != "hold") return new ResponseDTO(false, "The order is already shipped, So you can't change");

                                    obj.assigned_by = pastCommitment.assigned_by;
                                    obj.requested_datetime = pastCommitment.requested_datetime;
                                    obj.approved_datetime = pastCommitment.approved_datetime;
                                    obj.ordered_datetime = pastCommitment.ordered_datetime;
                                    obj.received_datetime = pastCommitment.received_datetime;
                                    obj.assigned_datetime = pastCommitment.assigned_datetime;

                                    if (obj.emp_id != pastCommitment.emp_id)
                                    {
                                        obj.delivery_id = pastCommitment.delivery_id;
                                        query = Create_Commitment_RequestReqDTO.delivery_details_update();
                                        await _dp.Execute(query, obj, Ecom_db);
                                        obj.assigned_by = obj.created_by;
                                        obj.assigned_datetime = DateTime.Now;
                                    }

                                    query = Create_Commitment_RequestReqDTO.commitment_mast_assigned_update();
                                    await _dp.Execute(query, obj, Ecom_db);

                                    return new ResponseDTO(true, "Request Updated");
                                }
                                else
                                {
                                    return new ResponseDTO(true, "Request Updated");
                                }
                            }
                            else
                            {
                                if (pastCommitment.sub_assigned_datetime == null)
                                {
                                    if (pastCommitment.commitment_status != "received") return new ResponseDTO(false, "You cannot update the status to Assigned, as it is not in received status");
                                    if (pastCommitment.sub_courier_type != null) return new ResponseDTO(false, "You cannot assign. Its already courier");

                                    obj.sub_assigned_by = obj.created_by;
                                    obj.requested_datetime = pastCommitment.requested_datetime;
                                    obj.approved_datetime = pastCommitment.approved_datetime;
                                    obj.ordered_datetime = pastCommitment.ordered_datetime;
                                    obj.received_datetime = pastCommitment.received_datetime;
                                    obj.sub_assigned_datetime = DateTime.Now;
                                    obj.clinic_id = pastCommitment.received_clinic_id;
                                    query = Create_Commitment_RequestReqDTO.commitment_mast_sub_assigned_update();
                                    await _dp.Execute(query, obj, Ecom_db);

                                    query = Create_Commitment_RequestReqDTO.delivery_details_insert();
                                    await _dp.Execute(query, obj, Ecom_db);
                                    return new ResponseDTO(true, "Request Updated");

                                }
                                else if (pastCommitment.sub_assigned_datetime != null && (pastCommitment.commitment_status == obj.commitment_status || pastCommitment.commitment_status != "delivered"))
                                {
                                    if (pastCommitment.sub_shipped_datetime != null && pastCommitment.commitment_status != "hold") return new ResponseDTO(false, "The order is already shipped, So you can't change");

                                    obj.sub_assigned_by = pastCommitment.sub_assigned_by;
                                    obj.requested_datetime = pastCommitment.requested_datetime;
                                    obj.approved_datetime = pastCommitment.approved_datetime;
                                    obj.ordered_datetime = pastCommitment.ordered_datetime;
                                    obj.received_datetime = pastCommitment.received_datetime;
                                    obj.sub_assigned_datetime = pastCommitment.sub_assigned_datetime;

                                    if (obj.emp_id != pastCommitment.emp_id)
                                    {

                                        obj.delivery_id = pastCommitment.delivery_id;
                                        obj.clinic_id = pastCommitment.received_clinic_id;
                                        query = Create_Commitment_RequestReqDTO.delivery_details_update();
                                        await _dp.Execute(query, obj, Ecom_db);
                                        obj.sub_assigned_by = obj.created_by;
                                        obj.sub_assigned_datetime = DateTime.Now;
                                    }

                                    query = Create_Commitment_RequestReqDTO.commitment_mast_sub_assigned_update();
                                    await _dp.Execute(query, obj, Ecom_db);

                                    return new ResponseDTO(true, "Request Updated");
                                }
                                else
                                {
                                    return new ResponseDTO(true, "Request Updated");
                                }
                            }

                        }
                        else
                        {
                            if (pastCommitment.assigned_datetime == null)
                            {
                                if (pastCommitment.commitment_status != "received") return new ResponseDTO(false, "You cannot update the status to Assigned, as it is not in Received status");

                                if (obj.emp_id == null) return new ResponseDTO(false, "Please Assign The Delivery Boy");
                                obj.assigned_by = obj.created_by;
                                obj.requested_datetime = pastCommitment.requested_datetime;
                                obj.approved_datetime = pastCommitment.approved_datetime;
                                obj.ordered_datetime = pastCommitment.ordered_datetime;
                                obj.received_datetime = pastCommitment.received_datetime;
                                obj.assigned_datetime = DateTime.Now;
                                query = Create_Commitment_RequestReqDTO.commitment_mast_assigned_update();
                                await _dp.Execute(query, obj, Ecom_db);

                                obj.clinic_id = pastCommitment.received_clinic_id;
                                query = Create_Commitment_RequestReqDTO.delivery_details_insert();
                                await _dp.Execute(query, obj, Ecom_db);
                                return new ResponseDTO(true, "Request Updated");

                            }
                            else if (pastCommitment.assigned_datetime != null && (pastCommitment.commitment_status == obj.commitment_status || pastCommitment.commitment_status != "delivered"))
                            {
                                if (pastCommitment.shipped_datetime != null && pastCommitment.commitment_status != "hold") return new ResponseDTO(false, "The order is already shipped, So you can't change");
                                if (obj.emp_id == null) return new ResponseDTO(false, "Please Assign The Delivery Boy");
                                obj.assigned_by = pastCommitment.assigned_by;
                                obj.requested_datetime = pastCommitment.requested_datetime;
                                obj.approved_datetime = pastCommitment.approved_datetime;
                                obj.ordered_datetime = pastCommitment.ordered_datetime;
                                obj.received_datetime = pastCommitment.received_datetime;
                                obj.assigned_datetime = pastCommitment.assigned_datetime;

                                if (obj.emp_id != pastCommitment.emp_id)
                                {
                                    obj.delivery_id = pastCommitment.delivery_id;
                                    obj.clinic_id = pastCommitment.received_clinic_id;
                                    query = Create_Commitment_RequestReqDTO.delivery_details_update();
                                    await _dp.Execute(query, obj, Ecom_db);
                                    obj.assigned_by = obj.created_by;
                                    obj.assigned_datetime = DateTime.Now;
                                }

                                query = Create_Commitment_RequestReqDTO.commitment_mast_assigned_update();
                                await _dp.Execute(query, obj, Ecom_db);

                                return new ResponseDTO(true, "Request Updated");
                            }
                            else
                            {
                                if (obj.emp_id == null) return new ResponseDTO(false, "Please Assign The Delivery Boy");
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                    }
                    else if (obj.commitment_status == "shipped")
                    {
                        if (obj.dispatch_mode == "CHC Delivery")
                        {
                            if (pastCommitment.shipped_datetime == null)
                            {
                                if (pastCommitment.commitment_status != "assigned") return new ResponseDTO(false, "You cannot update the status to Shipped, as it is not in Assigned status");

                                obj.shipped_datetime = DateTime.Now;
                                query = Create_Commitment_RequestReqDTO.commitment_mast_received_update();
                                await _dp.Execute(query, obj, Ecom_db);

                                obj.delivery_id = pastCommitment.delivery_id;
                                query = Create_Commitment_RequestReqDTO.delivery_details_update();
                                await _dp.Execute(query, obj, Ecom_db);

                                return new ResponseDTO(true, "Request Updated");

                            }
                        }
                        else
                        {
                            if(obj.sub_delivery_datetime==null && pastCommitment.sub_delivery_datetime != null)
                            {
                                return new ResponseDTO(false, "Already Reached Pharmacy");
                            }
                            if (pastCommitment.product_provided_type == "Counter to Home delivery" && pastCommitment.sub_delivery_datetime==null && pastCommitment.shipped_datetime==null)
                            {
                                obj.sub_assigned_datetime = pastCommitment.sub_assigned_datetime != null ? pastCommitment.sub_assigned_datetime : DateTime.Now;
                                obj.sub_shipped_datetime = pastCommitment.sub_shipped_datetime != null ? pastCommitment.sub_shipped_datetime : DateTime.Now;
                                query = Create_Commitment_RequestReqDTO.update_sub_courier_query();
                                await _dp.Execute(query, obj, Ecom_db);
                            }
                            else
                            {
                                obj.assigned_datetime = pastCommitment.assigned_datetime!=null ? pastCommitment.assigned_datetime : DateTime.Now;
                                obj.shipped_datetime = pastCommitment.shipped_datetime != null ? pastCommitment.shipped_datetime : DateTime.Now;

                                query = Create_Commitment_RequestReqDTO.update_courier_query();
                                await _dp.Execute(query, obj, Ecom_db);
                            }
                            return new ResponseDTO(true, "Request Updated");


                        }
                    }
                    else if (obj.commitment_status == "delivered")
                    {
                        if (obj.dispatch_mode == "Courier")
                        {
                            if (pastCommitment.product_provided_type == "Counter to Home delivery" && pastCommitment.shipped_datetime == null && pastCommitment.sub_shipped_datetime!=null) 
                            {
                        
                                query = Create_Commitment_RequestReqDTO.update_reached_pharmacy_delivery();
                                await _dp.Execute(query, obj, Ecom_db);
                            }
                            else
                            {
                                query = Create_Commitment_RequestReqDTO.update_reached_customer_query();
                                await _dp.Execute(query, obj, Ecom_db);
                                var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.commitment_mast_select(), obj, Ecom_db)).FirstOrDefault();
                                ChcDeliveryConfirmationReqDTO cDC = new ChcDeliveryConfirmationReqDTO();
                                cDC.phone_no = data.phone_no;
                                cDC.patient_name = data.patient_name;
                                cDC.order_id = data.commitment_id.ToString();
                                cDC.delivery_address = data.house_no_and_name + " " + data.street_name + " " + data.area_name;
                                cDC.google_review_link = data.google_review_link;
                                if (data.product_provided_type == "Counter Pickup")
                                {
                                    await _qikberrychatService.Chc_Customer_Product_Readiness(cDC);
                                }
                                else
                                {
                                    await _qikberrychatService.Chc_Delivery_Confirmation(cDC);
                                }
                            }
                        }

                        return new ResponseDTO { Status=true,Message= "Updated successfuly" };

                    }
                    else if (obj.commitment_status == "hold")
                    {
                        if (pastCommitment.hold_datetime != null)
                        {

                        }
                        else
                        {

                        }
                    }
                    else if (obj.commitment_status == "cancelled")
                    {
                        if (pastCommitment.delivery_datetime != null && pastCommitment.product_provided_type != "Counter Pickup") return new ResponseDTO(false, "The Order is delivered, So Can't Cancelled");
                        if (pastCommitment.cancelled_datetime == null)
                        {
                            obj.cancelled_by = obj.created_by;
                            obj.cancelled_datetime = DateTime.Now;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_cancelled_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    var pastarrivaldatetime = pastCommitment.commitment_items.FirstOrDefault(x => x.item_id == item.item_id)?.arrival_datetime;
                                    item.commitment_id = obj.commitment_id;
                                    item.arrival_datetime = pastarrivaldatetime;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                            }
                            if (pastCommitment.emp_id != null)
                            {
                                query = Create_Commitment_RequestReqDTO.delivery_details_cancelled_update();
                                await _dp.Execute(query, obj, Ecom_db);
                            }

                            #region Push Notification

                            if (pastCommitment.patient_gu_id != null)
                            {
                                notify.Title = "❌ Commitment Cancelled";
                                notify.Body = $"❌ Commitment request for {pastCommitment.commitment_id} has been cancelled.";
                                notify.appName = AppName.pharmacyApp;
                                notify.DeviceToken = pastCommitment.patient_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }

                            #endregion

                            return new ResponseDTO(true, "Request Cancelled");
                        }
                        else if (pastCommitment.cancelled_datetime != null && pastCommitment.commitment_status == obj.commitment_status)
                        {
                            obj.cancelled_by = pastCommitment.cancelled_by;
                            obj.cancelled_datetime = pastCommitment.cancelled_datetime;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_cancelled_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    var pastarrivaldatetime = pastCommitment.commitment_items.FirstOrDefault(x => x.item_id == item.item_id)?.arrival_datetime;
                                    item.commitment_id = obj.commitment_id;
                                    item.arrival_datetime = pastarrivaldatetime;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                            }
                            if (pastCommitment.emp_id != null)
                            {
                                query = Create_Commitment_RequestReqDTO.delivery_details_cancelled_update();
                                await _dp.Execute(query, obj, Ecom_db);
                            }
                            return new ResponseDTO(true, "Request Cancelled");
                        }
                    }
                    else if (obj.commitment_status == "customer received")
                    {
                        if (pastCommitment.delivery_datetime == null)
                        {
                            return new ResponseDTO(false, "First confirm product reached pharmacy");
                        }
                        if (pastCommitment.patient_recived_datetime == null)
                        {
                            obj.patient_recived_datetime = DateTime.Now;
                        }
                        else
                        {
                            obj.patient_recived_datetime = pastCommitment.patient_recived_datetime;
                        }
                        query = $@"UPDATE {Tbl.commitment_mast}
                                    SET patient_recived_datetime = @patient_recived_datetime, remarks = @remarks
                                    WHERE commitment_id = @commitment_id;";
                        await _dp.Execute(query, obj, Ecom_db);

                        return new ResponseDTO(true, "Request Updated");

                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Get_Commitment_Request_List(Get_Commitment_Request_ListReqDTO obj) 
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = Get_Commitment_Request_ListReqDTO.commitment_mast_select(obj);
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, Create_Commitment_RequestReqDTO>(query, obj, Ecom_db);
                if (data != null)
                {
                    foreach (var item in data)
                    {
                        item.requested_emp_name = item.requested_by != null ? (await GetEmployeeObj(item.requested_by.Value))?.emp_name : null;
                        item.approved_emp_name = item.approved_by != null ? (await GetEmployeeObj(item.approved_by.Value))?.emp_name : null;
                        item.ordered_emp_name = item.ordered_by != null ? (await GetEmployeeObj(item.ordered_by.Value))?.emp_name : null;
                        item.crm_emp_name = item.crm_by != null ? (await GetEmployeeObj(item.crm_by.Value))?.emp_name : null;
                        item.communication_emp_name = item.communication_staff_id != null ? (await GetEmployeeObj(item.communication_staff_id.Value))?.emp_name : null;
                        item.received_emp_name = item.received_by != null ? (await GetEmployeeObj(item.received_by.Value))?.emp_name : null;
                        item.assigned_emp_name = item.assigned_by != null ? (await GetEmployeeObj(item.assigned_by.Value))?.emp_name : null;
                        item.cancelled_emp_name = item.cancelled_by != null ? (await GetEmployeeObj(item.cancelled_by.Value))?.emp_name : null;

                        item.sub_assigned_emp_name = item.sub_assigned_by != null ? (await GetEmployeeObj(item.sub_assigned_by.Value))?.emp_name : null;



                        query = Get_Commitment_Request_ListReqDTO.delivery_details_select();
                        var deliveryDetails = (await _dp.SelectQuery<Create_Commitment_RequestReqDTO>(query, new { commitment_id = item.commitment_id }, Ecom_db)).ToList();
                        if (deliveryDetails.Count > 0)
                        {
                            if (item.product_provided_type == "Counter to Home delivery" && deliveryDetails.Count>0)
                            {
                                int index = 1;
                                foreach (var emp_details in deliveryDetails)
                                {
                                    if (item.sub_assigned_datetime!=null && (item.sub_dispatch_mode== "CHC Delivery"|| item.sub_dispatch_mode==null) && index==1)
                                    {
                                        item.sub_delivery_id = emp_details.delivery_id;
                                        item.sub_emp_id = emp_details.emp_id;
                                        item.sub_delivery_boy_phone_no = emp_details.delivery_boy_phone_no;
                                        //item.delivery_id = emp_details.delivery_id;
                                        //item.emp_id = emp_details.emp_id;
                                        //item.delivery_boy_phone_no = emp_details.delivery_boy_phone_no;
                                        //item.start_location = emp_details.start_location;
                                        //item.end_location = emp_details.end_location;
                                        item.sub_start_location = emp_details.start_location;
                                        item.sub_end_location = emp_details.end_location;
                                    }
                                    else if (item.assigned_datetime != null && (item.dispatch_mode == "CHC Delivery" || item.dispatch_mode == null))
                                    {
                                        //if (index == 1 )
                                        //{
                                        //    item.sub_delivery_id = emp_details.delivery_id;
                                        //    item.sub_emp_id = emp_details.emp_id;
                                        //    item.sub_delivery_boy_phone_no = emp_details.delivery_boy_phone_no;
                                        //    item.sub_start_location = emp_details.start_location;
                                        //    item.sub_end_location = emp_details.end_location;
                                        //}
                                        //else
                                        //{
                                            item.delivery_id = emp_details.delivery_id;
                                            item.emp_id = emp_details.emp_id;
                                            item.delivery_boy_phone_no = emp_details.delivery_boy_phone_no;
                                            item.start_location = emp_details.start_location;
                                            item.end_location = emp_details.end_location;
                                            item.without_otp_reason = emp_details.without_otp_reason;
                                        //}
                                    }
                                    index++;
                                }
                            }
                            else
                            {
                                foreach (var emp_details in deliveryDetails)
                                {
                                    item.delivery_id = emp_details.delivery_id;
                                    item.emp_id = emp_details.emp_id;
                                    item.delivery_boy_phone_no = emp_details.delivery_boy_phone_no;
                                    item.start_location = emp_details.start_location;
                                    item.end_location = emp_details.end_location;
                                    item.without_otp_reason = emp_details.without_otp_reason;
                                }
                            }
                            item.delivery_emp_name = item.emp_id != null ? (await GetEmployeeObj(item.emp_id.Value))?.emp_name : null;
                            item.sub_delivery_emp_name = item.sub_emp_id != null ? (await GetEmployeeObj(item.sub_emp_id.Value))?.emp_name : null;
                        }

                        item.commitment_items = (await _dp.SelectQuery<Commitment_Request_Item_ResDTO>(Create_Commitment_RequestReqDTO.commitment_items_select(), new { commitment_id = item.commitment_id }, Ecom_db)).ToList();
                        item.main_commitment_id = item.commitment_items.Where(x => x.main_commitment_id != null).Select(x => x.main_commitment_id).FirstOrDefault();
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
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<bool> SentCommitementEmail(long commitment_id, long from_emp_id, long to_emp_id)
        {
            string subject = string.Empty;
            string body = string.Empty;
            try
            {
                var commitmentObj = (await _dp.SelectQuery<Create_Commitment_RequestReqDTO>(Create_Commitment_RequestReqDTO.commitment_mast_select(), new { commitment_id = commitment_id }, Ecom_db)).FirstOrDefault();
                if (commitmentObj != null)
                {
                    var fromEmpObj = await GetEmployeeObj(from_emp_id);
                    var toEmpObj = await GetEmployeeObj(to_emp_id);

                    string query = UpcomingDeliveryListResDTO.clinic_master_select();
                    var fromclinicData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { clinic_id = commitmentObj.clinic_id }, Ecom_db)).FirstOrDefault();
                    CommitementEmailtemplate emailObj = new CommitementEmailtemplate();
                    if (commitmentObj.commitment_status == "requested")
                    {
                        if (fromEmpObj != null)
                        {
                            subject = $"Confirmation: Your Commitment Request #{commitmentObj.commitment_id} Has Been Submitted";

                            emailObj.to_name = fromEmpObj.emp_name;
                            emailObj.from_name = "CHC Pharmacy System";
                            emailObj.commitment_id = commitmentObj.commitment_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.commitment_status = commitmentObj.commitment_status;
                            emailObj.requested_datetime = commitmentObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "This email confirms that your commitment request has been successfully submitted and is awaiting approval.";
                            emailObj.end_desctiption = "You will be notified once an update is available. You can also check the status of your request at any time by logging into the dashboard.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(fromEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(fromEmpObj.email_id, subject, body);
                            }
                        }

                        if (toEmpObj != null)
                        {
                            subject = $"Action Required: New Commitment Request #{commitmentObj.commitment_id} Awaits Your Approval";

                            emailObj.to_name = toEmpObj.emp_name;
                            emailObj.from_name = fromEmpObj.emp_name;
                            emailObj.commitment_id = commitmentObj.commitment_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.commitment_status = commitmentObj.commitment_status;
                            emailObj.requested_datetime = commitmentObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "A new commitment request requires your review and approval.";
                            emailObj.end_desctiption = "Please log in to the dashboard to review the full details and take the necessary action.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(toEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(toEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (commitmentObj.commitment_status == "approved")
                    {
                        //if (fromEmpObj != null)
                        //{
                        //    subject = $"Commitment Requested ID - {commitmentObj.commitment_id} as been approved by your side";
                        //    body = $"<p>Dear {fromEmpObj.emp_name},</p>" +
                        //           $"<p>A new commitment request has been approved with the following details:</p>" +
                        //           $"<ul>" +
                        //           $"<li><strong>Commitment ID:</strong> {commitmentObj.commitment_id}</li>" +
                        //           $"<li><strong>Requested By:</strong> {(commitmentObj.requested_by != null ? (await GetEmployeeObj(commitmentObj.requested_by.Value))?.emp_name : "N/A")}</li>" +
                        //           $"<li><strong>Clinic:</strong> {fromclinicData.area_name}</li>" +
                        //           $"<li><strong>Commitment Status:</strong> {commitmentObj.commitment_status}</li>" +
                        //           $"<li><strong>Requested On:</strong> {commitmentObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm")}</li>" +
                        //           $"<li><strong>Approved On:</strong> {commitmentObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm")}</li>" +
                        //           $"</ul>";
                        //    if (!string.IsNullOrEmpty(fromEmpObj.email_id))
                        //    {
                        //        await _deviceTokenService.SendEmail(fromEmpObj.email_id, subject, body);
                        //    }
                        //}

                        if (toEmpObj != null)
                        {
                            subject = $"Action Required: Commitment #{commitmentObj.commitment_id} is Approved and Ready for Order";

                            emailObj.to_name = toEmpObj.emp_name;
                            emailObj.from_name = fromEmpObj.emp_name;
                            emailObj.commitment_id = commitmentObj.commitment_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.commitment_status = commitmentObj.commitment_status;
                            emailObj.requested_datetime = commitmentObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.approved_datetime = commitmentObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "The following commitment request has been approved and is now ready for you to process the order.";
                            emailObj.end_desctiption = "Please log in to the dashboard to view the details and proceed with ordering.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(toEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(toEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (commitmentObj.commitment_status == "ordered")
                    {
                        //if (fromEmpObj != null)
                        //{
                        //    subject = $"Commitment Requested ID - {commitmentObj.commitment_id} as been Ordered by your side";
                        //    body = $"<p>Dear {fromEmpObj.emp_name},</p>" +
                        //           $"<p>A new commitment request has been ordered with the following details:</p>" +
                        //           $"<ul>" +
                        //           $"<li><strong>Commitment ID:</strong> {commitmentObj.commitment_id}</li>" +
                        //           $"<li><strong>Requested By:</strong> {(commitmentObj.requested_by != null ? (await GetEmployeeObj(commitmentObj.requested_by.Value))?.emp_name : "N/A")}</li>" +
                        //           $"<li><strong>Clinic:</strong> {fromclinicData.area_name}</li>" +
                        //           $"<li><strong>Commitment Status:</strong> {commitmentObj.commitment_status}</li>" +
                        //           $"<li><strong>Requested On:</strong> {commitmentObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm")}</li>" +
                        //           $"<li><strong>Approved On:</strong> {commitmentObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm")}</li>" +
                        //           $"<li><strong>Ordered On:</strong> {commitmentObj.ordered_datetime?.ToString("dd-MM-yyyy HH:mm")}</li>" +
                        //           $"</ul>";
                        //    if (!string.IsNullOrEmpty(fromEmpObj.email_id))
                        //    {
                        //        await _deviceTokenService.SendEmail(fromEmpObj.email_id, subject, body);
                        //    }
                        //}

                        if (toEmpObj != null)
                        {
                            subject = $"Action Required: Commitment #{commitmentObj.commitment_id} is Ordered - Awaiting CRM Update";

                            emailObj.to_name = toEmpObj.emp_name;
                            emailObj.from_name = fromEmpObj.emp_name;
                            emailObj.commitment_id = commitmentObj.commitment_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.commitment_status = commitmentObj.commitment_status;
                            emailObj.requested_datetime = commitmentObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.approved_datetime = commitmentObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.ordered_datetime = commitmentObj.ordered_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "The order for the commitment below has been placed. This request is now pending a CRM update to reflect the order status.";
                            emailObj.end_desctiption = "Please log in to the dashboard to update the CRM record accordingly.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(toEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(toEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (commitmentObj.commitment_status == "CRM updated")
                    {
                        //if (fromEmpObj != null)
                        //{
                        //    subject = $"Commitment Requested ID - {commitmentObj.commitment_id} as been Crm Updated by your side";
                        //    body = $"<p>Dear {fromEmpObj.emp_name},</p>" +
                        //           $"<p>A new commitment request has been Crm Updated with the following details:</p>" +
                        //           $"<ul>" +
                        //           $"<li><strong>Commitment ID:</strong> {commitmentObj.commitment_id}</li>" +
                        //           $"<li><strong>Requested By:</strong> {(commitmentObj.requested_by != null ? (await GetEmployeeObj(commitmentObj.requested_by.Value))?.emp_name : "N/A")}</li>" +
                        //           $"<li><strong>Clinic:</strong> {fromclinicData.area_name}</li>" +
                        //           $"<li><strong>Commitment Status:</strong> {commitmentObj.commitment_status}</li>" +
                        //           $"<li><strong>Requested On:</strong> {commitmentObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm")}</li>" +
                        //           $"<li><strong>Approved On:</strong> {commitmentObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm")}</li>" +
                        //           $"<li><strong>Ordered On:</strong> {commitmentObj.ordered_datetime?.ToString("dd-MM-yyyy HH:mm")}</li>" +
                        //           $"<li><strong>Crm Updated On:</strong> {commitmentObj.crm_datetime?.ToString("dd-MM-yyyy HH:mm")}</li>" +
                        //           $"</ul>";
                        //    if (!string.IsNullOrEmpty(fromEmpObj.email_id))
                        //    {
                        //        await _deviceTokenService.SendEmail(fromEmpObj.email_id, subject, body);
                        //    }
                        //}

                        if (toEmpObj != null)
                        {
                            subject = $"Action Required: Commitment #{commitmentObj.commitment_id} Order Confirmed - Proceed with GRN";

                            emailObj.to_name = toEmpObj.emp_name;
                            emailObj.from_name = fromEmpObj.emp_name;
                            emailObj.commitment_id = commitmentObj.commitment_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.commitment_status = commitmentObj.commitment_status;
                            emailObj.requested_datetime = commitmentObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.approved_datetime = commitmentObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.ordered_datetime = commitmentObj.ordered_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.crm_datetime = commitmentObj.crm_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "The order for Commitment #82 has been confirmed in the CRM. Please proceed with the Goods Receipt Note (GRN) process.";
                            emailObj.end_desctiption = "Please log in to the dashboard to complete the GRN process.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(toEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(toEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (commitmentObj.commitment_status == "received")
                    {
                        if (fromEmpObj != null)
                        {
                            subject = $"Commitment Requested ID - {commitmentObj.commitment_id} as been Received by your side";

                            emailObj.to_name = fromEmpObj.emp_name;
                            emailObj.from_name = toEmpObj.emp_name;
                            emailObj.commitment_id = commitmentObj.commitment_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.commitment_status = commitmentObj.commitment_status;
                            emailObj.requested_datetime = commitmentObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.approved_datetime = commitmentObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.ordered_datetime = commitmentObj.ordered_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.crm_datetime = commitmentObj.crm_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.received_datetime = commitmentObj.received_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "A new commitment request has been Received to Assign the delivery boy.";
                            emailObj.end_desctiption = "Please log in to the dashboard to Assign the delivery Boy.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(fromEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(fromEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (commitmentObj.commitment_status == "delivered")
                    {

                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("Email", ex.ToString());
                return false;
            }
            return true;
        }


        public async Task<string> Getemailtemplate(CommitementEmailtemplate Obj)
        {
            string status = string.Empty;
            Obj.commitment_id = (Obj.commitment_id != null && Obj.commitment_id != 0) ? Obj.commitment_id : Obj.bounce_id;

            switch ((Obj.commitment_status != null ? Obj.commitment_status : Obj.bounce_status))
            {
                case "requested":
                    status = "Requested";
                    break;
                case "approved":
                    status = "Approved";
                    break;
                case "ordered":
                    status = "Ordered";
                    break;
                case "CRM updated":
                    status = "CRM Updated";
                    break;
                case "received":
                    status = "Received";
                    break;
                case "delivered":
                    status = "Delivered";
                    break;
                default:
                    status = "Requested";
                    break;
            }

            string template = $@"<!DOCTYPE html>
<html lang=""en"">
<head>
  
</head>
<body style = ""background-color: #f5f7f9;
            color: #333333;
            line-height: 1.6;
            padding: 20px;"">
    <div class=""email-container"" style = ""max-width: 650px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.1);"">
        <div class=""email-header"" style = "" background: linear-gradient(180deg, #fff 30%, #fffaf0 80%, #efd1d1);
            color: white;
            padding: 25px 30px;
            text-align: center;"">
            <!-- <div class=""logo"">CHC Pharmacy</div> -->
            
            <h1 style=""font-size: 24px;
            color: #D33339;
            margin-bottom: 10px;"">{await CommitmentOrBounce(Obj.commitment_status)} Request #{Obj.commitment_id}</h1>
            <p style="" margin-bottom: 15px;
            font-size: 16px;
            color: #475569;"">Status: <span class=""status-requested"" style=""color: #f59e0b;
            font-weight: 600;"">{status}</span></p>
        </div>
        
        <div class=""email-body"" style = ""padding:15px 30px 0 30px;"">
            <p style="" margin-bottom: 15px;
            font-size: 14px;
            color: #475569;"">Dear <b>{Obj.to_name}</b>,</p>
            <p style="" margin-bottom: 15px;
            font-size: 14px;
            color: #475569;"">{Obj.start_desctiption}</p>
            
            <table class=""details-table"" style=""width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
            border-radius: 8px;
             font-size: 14px;
            overflow: hidden;
            box-shadow: 0 1px 5px rgba(0, 0, 0, 0.05);"">
                <tr>
                    <th style=""background-color: #f1f5f9;
            text-align: center;
            padding: 15px;
            font-weight: 600;
            color: #334155;
            border-bottom: 2px solid #e2e8f0;""  colspan=""2"">Request Details</th>
                   
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">{await CommitmentOrBounce(Obj.commitment_status)} ID</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">{Obj.commitment_id}</td>
                </tr>                
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">Requested Pharmacy</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">{Obj.requested_pharmacy}</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">{await CommitmentOrBounce(Obj.commitment_status)} Status</td>
                    <td class=""status-requested"" style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #f59e0b;
            font-weight: 600;"">{status}</td>
                </tr>

                {await GetTableDatetime(Obj, await CommitmentOrBounce(Obj.commitment_status))}


            </table>            
            
            
            <p style="" margin-bottom: 15px;
            font-size: 14px;
            color: #475569;"">{Obj.end_desctiption}</p>
            
            <div style=""font-size: 14px; 
            color: #475569;"">Best regards,<br><b>{Obj.from_name}</b></div>

            <a href=""https://dashboard.chcpharmacy.com/"" class=""button"" style=""display: inline-block;
            background: #D33339;
            color: white;
            text-decoration: none;
            padding: 12px 25px;
            border-radius: 5px;
            font-weight: 600;
            margin: 20px 0;
            transition: background 0.3s;"">Login to Dashboard</a>
        </div>
        
        <div class=""email-footer"" style=""  background: #f1f5f9;
            padding: 20px 30px;
            text-align: center;
            font-size: 14px;
            color: #64748b;"">
            <p>© 2025 CHC Pharmacy System. All rights reserved.</p>
            <p>This is an automated notification. Please do not reply to this email.</p>
        </div>

    </div>
</body>
</html>";
            return template;
        }


        public async Task<string> CommitmentOrBounce(string commitment_status)
        {
            return ((commitment_status != null && commitment_status != "") ? "Commitment" : "Bounce");
        }

        public async Task<string> GetTableDatetime(CommitementEmailtemplate Obj, string commitment_status)
        {

            string tabletd = $@"
        <tr>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.approved_datetime)}"">
                Requested Date
            </td>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.approved_datetime)}"">
                {Obj.requested_datetime}
            </td>
        </tr>";

            if (Obj.approved_datetime != null)
            {
                tabletd += $@"
        <tr>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.ordered_datetime)}"">
                Approved Date
            </td>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.ordered_datetime)}"">
                {Obj.approved_datetime}
            </td>
        </tr>";

                if (Obj.ordered_datetime != null)
                {
                    tabletd += $@"
        <tr>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.crm_datetime)}"">
                Ordered Date
            </td>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.crm_datetime)}"">
                {Obj.ordered_datetime}
            </td>
        </tr>";

                    if (Obj.crm_datetime != null || commitment_status == "Bounce")
                    {
                        if (Obj.crm_datetime != null)
                        {

                            tabletd += $@"
        <tr>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.received_datetime)}"">
                CRM Updated Date
            </td>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.received_datetime)}"">
                {Obj.crm_datetime}
            </td>
        </tr>";
                        }

                        if (Obj.received_datetime != null)
                        {
                            tabletd += $@"
        <tr>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; border-bottom: none;"">
                Received Date
            </td>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; border-bottom: none;"">
                {Obj.received_datetime}
            </td>
        </tr>";
                        }

                    }

                }
            }

            return tabletd;
        }

        public async Task<string> returnstyle(string datetime)
        {
            return datetime != null ? "" : "border-bottom: none;";
        }

        public async Task<ResponseDTO> Create_Bounce_Request(Create_Bounce_RequestReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                DeviceNotificationRequest notify = new DeviceNotificationRequest();
                if (obj.bounce_items == null || obj.bounce_items.Count == 0) return new ResponseDTO(false, "Please add the Bounce Product list");

                obj.product_provided_type = "Counter Pickup";
                if (obj.bounce_id == null)
                {

                    if (obj.bounce_status != "requested")
                    {
                        return new ResponseDTO(false, "Please select the status as Requested");
                    }
                    obj.requested_by = obj.created_by;
                    obj.requested_remarks = obj.remarks;
                    query = Create_Bounce_RequestReqDTO.bounce_mast_insert();
                    obj.bounce_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    if (obj.bounce_id != null && (obj.bounce_items != null && obj.bounce_items.Count > 0))
                    {
                        foreach (var item in obj.bounce_items)
                        {
                            item.bounce_id = obj.bounce_id;
                            item.created_by = obj.requested_by;
                            query = Create_Bounce_RequestReqDTO.bounce_items_insert();
                            await _dp.Execute(query, item, Ecom_db);
                        }
                        await SentBounceEmail(obj.bounce_id.Value, obj.created_by.Value, CommonFunctions.DataOnLive() ? 10 : 2);
                        return new ResponseDTO(true, "Request Created");
                    }

                }
                else
                {
                    var pastBounce = (await _dp.SelectQuery<Create_Bounce_RequestReqDTO>(Create_Bounce_RequestReqDTO.bounce_mast_select(), new { bounce_id = obj.bounce_id }, Ecom_db)).FirstOrDefault();
                    pastBounce.bounce_items = (await _dp.SelectQuery<Bounce_Request_Item_ResDTO>(Create_Bounce_RequestReqDTO.bounce_items_select(), new { bounce_id = obj.bounce_id }, Ecom_db)).ToList();

                    if (pastBounce == null)
                    {
                        return new ResponseDTO(false, "Bounce Request not found");
                    }
                    if (pastBounce.bounce_status == "cancelled" && obj.bounce_status != "cancelled")
                    {
                        return new ResponseDTO(false, "You cannot update the status as it is already cancelled");
                    }

                    if (obj.bounce_status == "requested")
                    {
                        if (pastBounce.bounce_status == obj.bounce_status)
                        {
                            obj.requested_datetime = pastBounce.requested_datetime;
                            obj.requested_remarks = obj.remarks;
                            query = Create_Bounce_RequestReqDTO.bounce_mast_update();
                            await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                            if (obj.bounce_items.Count > 0)
                            {
                                foreach (var item in obj.bounce_items)
                                {
                                    item.bounce_id = obj.bounce_id;
                                    if (item.item_id == null)
                                    {
                                        item.created_by = obj.created_by;
                                        query = Create_Bounce_RequestReqDTO.bounce_items_insert();
                                    }
                                    else
                                    {
                                        query = Create_Bounce_RequestReqDTO.bounce_items_update();
                                    }
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else
                        {
                            return new ResponseDTO(false, $"You cannot update the status to Ordered, as it is already in a {pastBounce.bounce_status} status");
                        }
                    }
                    else if (obj.bounce_status == "approved")
                    {
                        obj.bounce_type = "Full";
                        if (pastBounce.approved_datetime == null)
                        {
                            if (pastBounce.bounce_status != "requested") return new ResponseDTO(false, "You cannot update the status to Approved, as it is not in Requested status");
                            obj.requested_datetime = pastBounce.requested_datetime;
                            obj.approved_datetime = DateTime.Now;
                            obj.approved_by = obj.created_by;
                            obj.approval_remarks = obj.remarks;
                            query = Create_Bounce_RequestReqDTO.bounce_mast_approved_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.bounce_items.Count > 0)
                            {
                                foreach (var item in obj.bounce_items)
                                {
                                    item.bounce_id = obj.bounce_id;
                                    if (item.item_id == null)
                                    {
                                        item.created_by = obj.created_by;
                                        query = Create_Bounce_RequestReqDTO.bounce_items_approved_insert();
                                    }
                                    else
                                    {
                                        query = Create_Bounce_RequestReqDTO.bounce_items_approved_update();
                                    }
                                    await _dp.Execute(query, item, Ecom_db);
                                }

                                #region Push Notification

                                if (pastBounce.patient_gu_id != null)
                                {
                                    notify.Title = "✅ Bounce Request Approved";
                                    notify.Body = $"✅ Bounce for {pastBounce.bounce_id} approved! 🎉";
                                    notify.appName = AppName.pharmacyApp;
                                    notify.DeviceToken = pastBounce.patient_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }

                                #endregion

                                await SentBounceEmail(obj.bounce_id.Value, obj.approved_by.Value, CommonFunctions.DataOnLive() ? 11 : 2);
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else if (pastBounce.approved_datetime != null && pastBounce.bounce_status == obj.bounce_status)
                        {
                            obj.requested_datetime = pastBounce.requested_datetime;
                            obj.approved_datetime = pastBounce.approved_datetime;
                            obj.approved_by = pastBounce.approved_by;
                            obj.approval_remarks = obj.remarks;
                            query = Create_Bounce_RequestReqDTO.bounce_mast_approved_update();
                            await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                            if (obj.bounce_items.Count > 0)
                            {
                                foreach (var item in obj.bounce_items)
                                {
                                    item.bounce_id = obj.bounce_id;
                                    if (item.item_id == null)
                                    {
                                        item.created_by = obj.created_by;
                                        query = Create_Bounce_RequestReqDTO.bounce_items_approved_insert();
                                    }
                                    else
                                    {
                                        query = Create_Bounce_RequestReqDTO.bounce_items_approved_update();
                                    }
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else
                        {
                            return new ResponseDTO(false, $"You cannot update the status to Ordered, as it is already in a {pastBounce.bounce_status} status");
                        }

                    }
                    else if (obj.bounce_status == "ordered")
                    {
                        if (pastBounce.ordered_datetime == null)
                        {
                            if (pastBounce.bounce_status != "approved") return new ResponseDTO(false, "You cannot update the status to Ordered, as it is not in Approved status");

                            obj.requested_datetime = pastBounce.requested_datetime;
                            obj.approved_datetime = pastBounce.approved_datetime;
                            obj.ordered_by = obj.created_by;
                            obj.ordered_datetime = DateTime.Now;
                            obj.ordered_remarks = obj.remarks;
                            query = Create_Bounce_RequestReqDTO.bounce_mast_ordered_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.bounce_items.Count > 0)
                            {
                                foreach (var item in obj.bounce_items)
                                {
                                    item.bounce_id = obj.bounce_id;
                                    //item.expected_arrival_datetime = DateTime.Now;
                                    query = Create_Bounce_RequestReqDTO.bounce_items_ordered_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                #region Push Notification

                                if (pastBounce.patient_gu_id != null)
                                {
                                    notify.Title = "📦 Bounce Request Ordered";
                                    notify.Body = $"📦 Bounce request for {pastBounce.bounce_id} placed 🛍️. Awaiting product receipt. Track progress in the panel 📊";
                                    notify.appName = AppName.pharmacyApp;
                                    notify.DeviceToken = pastBounce.patient_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }

                                #endregion

                                await SentBounceEmail(obj.bounce_id.Value, obj.ordered_by.Value, CommonFunctions.DataOnLive() ? 27 : 2);
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else if (pastBounce.ordered_datetime != null && pastBounce.bounce_status == obj.bounce_status)
                        {
                            obj.ordered_by = pastBounce.created_by;
                            obj.requested_datetime = pastBounce.requested_datetime;
                            obj.approved_datetime = pastBounce.approved_datetime;
                            obj.ordered_datetime = pastBounce.ordered_datetime;
                            obj.ordered_remarks = obj.remarks;
                            query = Create_Bounce_RequestReqDTO.bounce_mast_ordered_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.bounce_items.Count > 0)
                            {
                                foreach (var item in obj.bounce_items)
                                {
                                    item.bounce_id = obj.bounce_id;
                                    query = Create_Bounce_RequestReqDTO.bounce_items_ordered_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else
                        {
                            return new ResponseDTO(false, $"You cannot update the status to Ordered, as it is already in a {pastBounce.bounce_status} status");
                        }

                    }
                    else if (obj.bounce_status == "received")
                    {
                        if (obj.partial_item_id.Length == 0 && obj.bounce_type == "Partial")
                        {
                            return new ResponseDTO(false, "Can't updated full item into parital. Please select and few items");
                        }

                        if (pastBounce.received_datetime == null)
                        {
                            if (pastBounce.bounce_status != "ordered") return new ResponseDTO(false, "You cannot update the status to Received, as it is not in ordered status");
                            obj.received_by = obj.created_by;

                            obj.requested_datetime = pastBounce.requested_datetime;
                            obj.approved_datetime = pastBounce.approved_datetime;
                            obj.ordered_datetime = pastBounce.ordered_datetime;
                            obj.received_datetime = DateTime.Now;
                            obj.recived_remarks = obj.remarks;
                            obj.received_clinic_id = obj.received_by != null ? (await GetEmployeeObj(obj.received_by.Value))?.clinic_id : null;

                            query = Create_Bounce_RequestReqDTO.bounce_mast_received_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            if (obj.partial_item_id != null && obj.bounce_type == "Partial" && obj.partial_item_id.Count() > 0 && obj.partial_item_id.Count() != obj.bounce_items.Count())
                            {
                                query = Create_Bounce_RequestReqDTO.bounce_mast_Partial_insert();
                                obj.received_by = null;
                                obj.received_datetime = null;
                                obj.requested_by = pastBounce.requested_by;
                                obj.approved_by = pastBounce.approved_by;
                                obj.ordered_by = pastBounce.ordered_by;
                                obj.bounce_status = "ordered";
                                obj.requested_remarks = pastBounce.requested_remarks;
                                obj.approval_remarks = pastBounce.approval_remarks;
                                obj.ordered_remarks = pastBounce.ordered_remarks;
                                long partial_bounce_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                                if (partial_bounce_id > 0 && obj.bounce_items.Count > 0)
                                {
                                    var itemsToRemove = new List<Bounce_Request_Item_ResDTO>(); // Assuming BounceItem is the type

                                    foreach (var item in obj.bounce_items)
                                    {
                                        if (!(obj.partial_item_id.Contains(item.item_id.Value)))
                                        {
                                            item.bounce_id = item.main_bounce_id ?? pastBounce.bounce_id;
                                            item.main_bounce_id = partial_bounce_id;

                                            item.created_by = pastBounce.created_by;

                                            query = Create_Bounce_RequestReqDTO.bounce_items_Partial_item_update();
                                            await _dp.Execute(query, item, Ecom_db);

                                            itemsToRemove.Add(item); // Mark for removal after loop
                                        }
                                    }

                                    // Remove marked items
                                    foreach (var item in itemsToRemove)
                                    {
                                        obj.bounce_items.Remove(item);
                                    }
                                }

                            }

                            if (obj.bounce_items.Count > 0)
                            {
                                foreach (var item in obj.bounce_items)
                                {
                                    item.bounce_id = obj.bounce_id;
                                    item.arrival_datetime = DateTime.Now;
                                    query = Create_Bounce_RequestReqDTO.bounce_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }

                                await SentBounceEmail(obj.bounce_id.Value, obj.received_by.Value, CommonFunctions.DataOnLive() ? 27 : 2);
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else if (pastBounce.received_datetime != null && pastBounce.bounce_status == obj.bounce_status)
                        {
                            obj.received_by = pastBounce.received_by;
                            obj.requested_datetime = pastBounce.requested_datetime;
                            obj.approved_datetime = pastBounce.approved_datetime;
                            obj.ordered_datetime = pastBounce.ordered_datetime;
                            obj.received_datetime = pastBounce.received_datetime;
                            obj.recived_remarks = obj.remarks;
                            obj.received_clinic_id = obj.received_by != null ? (await GetEmployeeObj(obj.received_by.Value))?.clinic_id : null;

                            query = Create_Bounce_RequestReqDTO.bounce_mast_received_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            if (obj.partial_item_id != null && obj.bounce_type == "Partial" && obj.partial_item_id.Count() > 0 && obj.partial_item_id.Count() != obj.bounce_items.Count())
                            {
                                query = Create_Bounce_RequestReqDTO.bounce_mast_Partial_insert();
                                obj.received_by = null;
                                obj.received_datetime = null;
                                obj.requested_by = pastBounce.requested_by;
                                obj.approved_by = pastBounce.approved_by;
                                obj.ordered_by = pastBounce.ordered_by;
                                obj.bounce_status = "ordered";
                                long partial_bounce_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                                if (partial_bounce_id > 0 && obj.bounce_items.Count > 0)
                                {
                                    var itemsToRemove = new List<Bounce_Request_Item_ResDTO>(); // Assuming BounceItem is the type

                                    foreach (var item in obj.bounce_items)
                                    {
                                        if (!(obj.partial_item_id.Contains(item.item_id.Value)))
                                        {
                                            item.bounce_id = item.main_bounce_id ?? pastBounce.bounce_id;
                                            item.main_bounce_id = partial_bounce_id;
                                            item.created_by = pastBounce.created_by;

                                            query = Create_Bounce_RequestReqDTO.bounce_items_Partial_item_update();
                                            await _dp.Execute(query, item, Ecom_db);

                                            itemsToRemove.Add(item); // Mark for removal after loop
                                        }
                                    }

                                    // Remove marked items
                                    foreach (var item in itemsToRemove)
                                    {
                                        obj.bounce_items.Remove(item);
                                    }
                                }
                            }

                            if (obj.bounce_items.Count > 0)
                            {
                                foreach (var item in obj.bounce_items)
                                {
                                    var pastarrivaldatetime = pastBounce.bounce_items.FirstOrDefault(x => x.item_id == item.item_id)?.arrival_datetime;
                                    item.bounce_id = obj.bounce_id;
                                    item.arrival_datetime = pastarrivaldatetime == null ? DateTime.Now : pastarrivaldatetime;
                                    query = Create_Bounce_RequestReqDTO.bounce_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else
                        {
                            return new ResponseDTO(false, $"You cannot update the status to Ordered, as it is already in a {pastBounce.bounce_status} status");
                        }
                    }
                    else if (obj.bounce_status == "assigned")
                    {

                        if (pastBounce.assigned_datetime == null)
                        {
                            if (pastBounce.bounce_status != "received") return new ResponseDTO(false, "You cannot update the status to Assigned, as it is not in Received status");
                            if (obj.emp_id == null) return new ResponseDTO(false, "Please Assign The Delivery Boy");
                            obj.assigned_by = obj.created_by;
                            obj.requested_datetime = pastBounce.requested_datetime;
                            obj.approved_datetime = pastBounce.approved_datetime;
                            obj.ordered_datetime = pastBounce.ordered_datetime;
                            obj.received_datetime = pastBounce.received_datetime;
                            obj.assigned_datetime = DateTime.Now;
                            query = Create_Bounce_RequestReqDTO.bounce_mast_assigned_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            obj.clinic_id = pastBounce.received_clinic_id;
                            query = Create_Bounce_RequestReqDTO.delivery_details_insert();
                            await _dp.Execute(query, obj, Ecom_db);
                            return new ResponseDTO(true, "Request Updated");

                        }
                        else if (pastBounce.assigned_datetime != null && (pastBounce.bounce_status == obj.bounce_status || pastBounce.bounce_status != "delivered"))
                        {
                            if (obj.emp_id == null) return new ResponseDTO(false, "Please Assign The Delivery Boy");
                            obj.assigned_by = pastBounce.assigned_by;
                            obj.requested_datetime = pastBounce.requested_datetime;
                            obj.approved_datetime = pastBounce.approved_datetime;
                            obj.ordered_datetime = pastBounce.ordered_datetime;
                            obj.received_datetime = pastBounce.received_datetime;
                            obj.assigned_datetime = pastBounce.assigned_datetime;

                            if (obj.emp_id != pastBounce.emp_id)
                            {
                                obj.delivery_id = pastBounce.delivery_id;
                                obj.clinic_id = pastBounce.received_clinic_id;
                                query = Create_Bounce_RequestReqDTO.delivery_details_update();
                                await _dp.Execute(query, obj, Ecom_db);
                                obj.assigned_by = obj.created_by;
                                obj.assigned_datetime = DateTime.Now;
                            }

                            query = Create_Bounce_RequestReqDTO.bounce_mast_assigned_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            return new ResponseDTO(true, "Request Updated");
                        }
                        else
                        {
                            if (obj.emp_id == null) return new ResponseDTO(false, "Please Assign The Delivery Boy");
                            return new ResponseDTO(true, "Request Updated");
                        }

                    }
                    else if (obj.bounce_status == "shipped")
                    {
                        if (pastBounce.shipped_datetime == null)
                        {
                            if (pastBounce.bounce_status != "assigned") return new ResponseDTO(false, "You cannot update the status to Shipped, as it is not in Assigned status");

                            obj.shipped_datetime = DateTime.Now;
                            query = Create_Bounce_RequestReqDTO.bounce_mast_received_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            obj.delivery_id = pastBounce.delivery_id;
                            query = Create_Bounce_RequestReqDTO.delivery_details_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            return new ResponseDTO(true, "Request Updated");

                        }
                        else if (pastBounce.shipped_datetime != null && pastBounce.bounce_status == obj.bounce_status)
                        {

                        }
                        else
                        {

                        }
                    }
                    else if (obj.bounce_status == "delivered")
                    {
                        if (pastBounce.delivery_datetime != null)
                        {

                        }
                        else
                        {

                        }
                    }
                    else if (obj.bounce_status == "hold")
                    {
                        if (pastBounce.hold_datetime != null)
                        {

                        }
                        else
                        {

                        }
                    }
                    else if (obj.bounce_status == "cancelled")
                    {
                        if (pastBounce.delivery_datetime != null) return new ResponseDTO(false, "The Order is delivered, So Can't Cancelled");
                        if (pastBounce.cancelled_datetime == null)
                        {
                            obj.cancelled_by = obj.created_by;
                            obj.cancelled_datetime = DateTime.Now;
                            query = Create_Bounce_RequestReqDTO.bounce_mast_cancelled_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            if (obj.bounce_items.Count > 0)
                            {
                                foreach (var item in obj.bounce_items)
                                {
                                    var pastarrivaldatetime = pastBounce.bounce_items.FirstOrDefault(x => x.item_id == item.item_id)?.arrival_datetime;
                                    item.bounce_id = obj.bounce_id;
                                    item.arrival_datetime = pastarrivaldatetime;
                                    query = Create_Bounce_RequestReqDTO.bounce_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                            }
                            if (pastBounce.emp_id != null)
                            {
                                query = Create_Bounce_RequestReqDTO.delivery_details_cancelled_update();
                                await _dp.Execute(query, obj, Ecom_db);
                            }

                            #region Push Notification

                            if (pastBounce.patient_gu_id != null)
                            {
                                notify.Title = "❌ Bounce Cancelled";
                                notify.Body = $"❌ Bounce request for {pastBounce.bounce_id} has been cancelled.";
                                notify.appName = AppName.pharmacyApp;
                                notify.DeviceToken = pastBounce.patient_gu_id.ToString();
                                await _firebaseService.SendToDevice(notify);
                            }

                            #endregion

                            return new ResponseDTO(true, "Request Cancelled");
                        }
                        else if (pastBounce.cancelled_datetime != null && pastBounce.bounce_status == obj.bounce_status)
                        {
                            obj.cancelled_by = pastBounce.cancelled_by;
                            obj.cancelled_datetime = pastBounce.cancelled_datetime;
                            query = Create_Bounce_RequestReqDTO.bounce_mast_cancelled_update();
                            await _dp.Execute(query, obj, Ecom_db);

                            if (obj.bounce_items.Count > 0)
                            {
                                foreach (var item in obj.bounce_items)
                                {
                                    var pastarrivaldatetime = pastBounce.bounce_items.FirstOrDefault(x => x.item_id == item.item_id)?.arrival_datetime;
                                    item.bounce_id = obj.bounce_id;
                                    item.arrival_datetime = pastarrivaldatetime;
                                    query = Create_Bounce_RequestReqDTO.bounce_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                            }
                            if (pastBounce.emp_id != null)
                            {
                                query = Create_Bounce_RequestReqDTO.delivery_details_cancelled_update();
                                await _dp.Execute(query, obj, Ecom_db);
                            }
                            return new ResponseDTO(true, "Request Cancelled");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Get_Bounce_Request_List(Get_Bounce_Request_ListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = Get_Bounce_Request_ListReqDTO.bounce_mast_select(obj);
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, Create_Bounce_RequestReqDTO>(query, obj, Ecom_db);
                if (data != null)
                {
                    foreach (var item in data)
                    {
                        item.requested_emp_name = item.requested_by != null ? (await GetEmployeeObj(item.requested_by.Value))?.emp_name : null;
                        item.approved_emp_name = item.approved_by != null ? (await GetEmployeeObj(item.approved_by.Value))?.emp_name : null;
                        item.ordered_emp_name = item.ordered_by != null ? (await GetEmployeeObj(item.ordered_by.Value))?.emp_name : null;
                        item.received_emp_name = item.received_by != null ? (await GetEmployeeObj(item.received_by.Value))?.emp_name : null;
                        item.assigned_emp_name = item.assigned_by != null ? (await GetEmployeeObj(item.assigned_by.Value))?.emp_name : null;
                        item.cancelled_emp_name = item.cancelled_by != null ? (await GetEmployeeObj(item.cancelled_by.Value))?.emp_name : null;

                        query = Get_Bounce_Request_ListReqDTO.delivery_details_select();
                        var deliveryDetails = (await _dp.SelectQuery<Create_Bounce_RequestReqDTO>(query, new { bounce_id = item.bounce_id }, Ecom_db)).FirstOrDefault();
                        if (deliveryDetails != null)
                        {
                            item.delivery_id = deliveryDetails.delivery_id;
                            item.emp_id = deliveryDetails.emp_id;
                            item.delivery_boy_phone_no = deliveryDetails.delivery_boy_phone_no;
                            item.start_location = deliveryDetails.start_location;
                            item.end_location = deliveryDetails.end_location;
                            item.delivery_emp_name = item.emp_id != null ? (await GetEmployeeObj(item.emp_id.Value))?.emp_name : null;
                        }

                        item.bounce_items = (await _dp.SelectQuery<Bounce_Request_Item_ResDTO>(Create_Bounce_RequestReqDTO.bounce_items_select(), new { bounce_id = item.bounce_id }, Ecom_db)).ToList();
                        item.main_bounce_id = item.bounce_items.Where(x => x.main_bounce_id != null).Select(x => x.main_bounce_id).FirstOrDefault();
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
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<bool> SentBounceEmail(long bounce_id, long from_emp_id, long to_emp_id)
        {
            string subject = string.Empty;
            string body = string.Empty;
            try
            {
                var bounceObj = (await _dp.SelectQuery<Create_Bounce_RequestReqDTO>(Create_Bounce_RequestReqDTO.bounce_mast_select(), new { bounce_id = bounce_id }, Ecom_db)).FirstOrDefault();
                if (bounceObj != null)
                {
                    var fromEmpObj = from_emp_id != 0 ? await GetEmployeeObj(from_emp_id) : null;
                    var toEmpObj = to_emp_id != 0 ? await GetEmployeeObj(to_emp_id) : null;

                    string query = UpcomingDeliveryListResDTO.clinic_master_select();
                    var fromclinicData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { clinic_id = bounceObj.clinic_id }, Ecom_db)).FirstOrDefault();
                    CommitementEmailtemplate emailObj = new CommitementEmailtemplate();
                    if (bounceObj.bounce_status == "requested")
                    {
                        if (fromEmpObj != null)
                        {
                            subject = $"Confirmation: Your Bounce Request #{bounceObj.bounce_id} Has Been Submitted";

                            emailObj.to_name = fromEmpObj.emp_name;
                            emailObj.from_name = "CHC Pharmacy System";
                            emailObj.bounce_id = bounceObj.bounce_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.bounce_status = bounceObj.bounce_status;
                            emailObj.requested_datetime = bounceObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "This email confirms that your bounce request has been successfully submitted and is awaiting approval.";
                            emailObj.end_desctiption = "You will be notified once an update is available. You can also check the status of your request at any time by logging into the dashboard.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(fromEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(fromEmpObj.email_id, subject, body);
                            }
                        }

                        if (toEmpObj != null)
                        {
                            subject = $"Action Required: New Bounce Request #{bounceObj.bounce_id} Awaits Your Approval";

                            emailObj.to_name = toEmpObj.emp_name;
                            emailObj.from_name = fromEmpObj.emp_name;
                            emailObj.bounce_id = bounceObj.bounce_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.bounce_status = bounceObj.bounce_status;
                            emailObj.requested_datetime = bounceObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "A new bounce request requires your review and approval.";
                            emailObj.end_desctiption = "Please log in to the dashboard to review the full details and take the necessary action.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(toEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(toEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (bounceObj.bounce_status == "approved")
                    {

                        if (toEmpObj != null)
                        {
                            subject = $"Action Required: Bounce #{bounceObj.bounce_id} is Approved and Ready for Order";

                            emailObj.to_name = toEmpObj.emp_name;
                            emailObj.from_name = fromEmpObj.emp_name;
                            emailObj.bounce_id = bounceObj.bounce_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.bounce_status = bounceObj.bounce_status;
                            emailObj.requested_datetime = bounceObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.approved_datetime = bounceObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "The following bounce request has been approved and is now ready for you to process the order.";
                            emailObj.end_desctiption = "Please log in to the dashboard to view the details and proceed with ordering.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(toEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(toEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (bounceObj.bounce_status == "ordered")
                    {

                        if (toEmpObj != null)
                        {
                            subject = $"Action Required: Bounce #{bounceObj.bounce_id} is Order Confirmed - Proceed with GRN";

                            emailObj.to_name = toEmpObj.emp_name;
                            emailObj.from_name = fromEmpObj.emp_name;
                            emailObj.bounce_id = bounceObj.bounce_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.bounce_status = bounceObj.bounce_status;
                            emailObj.requested_datetime = bounceObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.approved_datetime = bounceObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.ordered_datetime = bounceObj.ordered_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "The order for the bounce below has been placed.  Please proceed with the Goods Receipt Note (GRN) process.";
                            emailObj.end_desctiption = "Please log in to the dashboard to complete the GRN process.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(toEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(toEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (bounceObj.bounce_status == "received")
                    {
                        if (fromEmpObj != null)
                        {
                            subject = $"Bounce Requested ID - {bounceObj.bounce_id} as been Received by your side";

                            emailObj.to_name = fromEmpObj.emp_name;
                            emailObj.from_name = toEmpObj.emp_name;
                            emailObj.bounce_id = bounceObj.bounce_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.bounce_status = bounceObj.bounce_status;
                            emailObj.requested_datetime = bounceObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.approved_datetime = bounceObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.ordered_datetime = bounceObj.ordered_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.received_datetime = bounceObj.received_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = "A new bounce request has been Received to Assign the delivery boy.";
                            emailObj.end_desctiption = "Please log in to the dashboard to Assign the delivery Boy.";

                            body = await Getemailtemplate(emailObj);

                            if (!string.IsNullOrEmpty(fromEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(fromEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (bounceObj.bounce_status == "delivered")
                    {

                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("Email", ex.ToString());
                return false;
            }
            return true;
        }


        public async Task<ResponseDTO> Insert_ROL_excel(Rol_Excel_Insert_ResDTO obj)
        {
            ErrorMessage = string.Empty;

            try
            {
                if (obj.file == null || obj.file.Length == 0)
                    return new ResponseDTO(false, "No file selected");

                string validation = Validation.ExcelFileValidation(obj.file);
                if (validation != null)
                    return new ResponseDTO(false, validation);

                // EXPECTING THESE HEADERS (ANY ORDER)
                var expectedHeaders = new List<string>()
        {
            "Product",
            "Department",
            "WarehouseStock",
            "OrderedQty",
            "SaleUnit",
            "RolQty",
            "Store"
        };

                List<ClinicReqDTO> clinic_list = new List<ClinicReqDTO>();
                clinic_list = await GetClinicList(new ClinicReqDTO { });

                string[] Department_arr = { "Medicine", "FMCG", "Surgical", "ND FMCG" };
                string[] clinic_shortcut = { "WM", "VM", "MW", "VGM", "HUB","ADM" ,"KTR"};

                List<Rol_Draft_items_ResDTO> excelRows = new List<Rol_Draft_items_ResDTO>();

                using (var stream = new MemoryStream())
                {
                    obj.file.CopyTo(stream);
                    using (var workbook = new ClosedXML.Excel.XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var headerRow = worksheet.FirstRowUsed().RowUsed();

                        // 🔥 DYNAMIC HEADER MAPPING
                        Dictionary<string, int> headerMap = new Dictionary<string, int>();

                        foreach (var header in expectedHeaders)
                        {
                            var cell = headerRow.Cells().FirstOrDefault(c =>
                                c.Value.ToString().Trim().Equals(header, StringComparison.OrdinalIgnoreCase));

                            if (cell == null)
                                return new ResponseDTO(false, $"Missing header: {header}");

                            // Save column index
                            headerMap[header] = cell.Address.ColumnNumber;
                        }

                        var rows = worksheet.RangeUsed().RowsUsed().Skip(1);
                        int rowNo = 2;

                        foreach (var row in rows)
                        {
                            string product = row.Cell(headerMap["Product"]).GetString().Trim();
                            string department = row.Cell(headerMap["Department"]).GetString().Trim();
                            string warehouseStock = row.Cell(headerMap["WarehouseStock"]).GetString().Trim();
                            string orderedQty = row.Cell(headerMap["OrderedQty"]).GetString().Trim();
                            string saleUnit = row.Cell(headerMap["SaleUnit"]).GetString().Trim();
                            string rolQty = row.Cell(headerMap["RolQty"]).GetString().Trim();
                            string storeText = row.Cell(headerMap["Store"]).GetString().Trim();

                            long store_id = 0;

                            // ====== VALIDATIONS ======

                            if (string.IsNullOrWhiteSpace(product))
                                return new ResponseDTO(false, $"Row {rowNo}: Product should not be empty");

                            if (string.IsNullOrWhiteSpace(department))
                                return new ResponseDTO(false, $"Row {rowNo}: Department should not be empty");

                            if (!decimal.TryParse(warehouseStock, out _))
                                return new ResponseDTO(false, $"Row {rowNo}: WarehouseStock must be numeric");

                            if (!decimal.TryParse(orderedQty, out _))
                                return new ResponseDTO(false, $"Row {rowNo}: OrderedQty must be numeric");

                            if (!decimal.TryParse(saleUnit, out _))
                                return new ResponseDTO(false, $"Row {rowNo}: SaleUnit must be numeric");

                            if (!decimal.TryParse(rolQty, out _))
                                return new ResponseDTO(false, $"Row {rowNo}: RolQty must be numeric");

                            // Store validation
                            if (string.IsNullOrWhiteSpace(storeText))
                                return new ResponseDTO(false, $"Row {rowNo}: Store cannot be empty");

                            bool department_exists = Department_arr
                                .Select(x => x.ToLower())
                                .Contains(department.ToLower());

                            if (!department_exists)
                            {
                                return new ResponseDTO(false,
                                    $"Row {rowNo} Department '{department}' not matching. Allowed: {string.Join(", ", Department_arr)}");
                            }

                            if (!clinic_shortcut.Select(x => x.ToLower()).Contains(storeText.ToLower()))
                                return new ResponseDTO(false, $"Row {rowNo}: Clinic shortcut '{storeText}' not found");

                            // Assign store_id based on shortcut
                            if (storeText.Equals("WM", StringComparison.OrdinalIgnoreCase)) store_id = 1;
                            else if (storeText.Equals("VM", StringComparison.OrdinalIgnoreCase)) store_id = 2;
                            else if (storeText.Equals("MW", StringComparison.OrdinalIgnoreCase)) store_id = 4;
                            else if (storeText.Equals("VGM", StringComparison.OrdinalIgnoreCase)) store_id = 5;
                            else if (storeText.Equals("HUB", StringComparison.OrdinalIgnoreCase)) store_id = 3;
                            else if (storeText.Equals("ADM", StringComparison.OrdinalIgnoreCase)) store_id = 7;
                            else if (storeText.Equals("KTR", StringComparison.OrdinalIgnoreCase)) store_id = 8;

                            if (store_id == 0)
                                return new ResponseDTO(false, $"Row {rowNo}: Store not valid");

                            // Add row
                            excelRows.Add(new Rol_Draft_items_ResDTO
                            {
                                product_code = null,
                                Product = product,
                                Department = department,
                                WarehouseStock = warehouseStock,
                                OrderedQty = orderedQty,
                                SaleUnit = saleUnit,
                                RolQty = rolQty,
                                Store = storeText,
                                clinic_id = store_id,
                                created_by = obj.created_by
                            });

                            rowNo++;
                        }
                    }
                }

                return new ResponseDTO(excelRows);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                return new ResponseDTO(false, ResponseMessage.Please_Try_Again);
            }
        }

        public async Task<ResponseDTO> Update_Rol_request(Rol_Update_Item_Master_ResDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            string rol_id = "";
            try
            {
                if (obj.rol_id == null)
                {
                    List<Rol_Update_Item_ResDTO> medecine_list = new List<Rol_Update_Item_ResDTO>();
                    List<Rol_Update_Item_ResDTO> FMGC_list = new List<Rol_Update_Item_ResDTO>();
                    List<Rol_Update_Item_ResDTO> Surgical_list = new List<Rol_Update_Item_ResDTO>();
                    List<Rol_Draft_items_ResDTO> draft_medecine_list = new List<Rol_Draft_items_ResDTO>();
                    List<Rol_Draft_items_ResDTO> draft_FMGC_list = new List<Rol_Draft_items_ResDTO>();
                    List<Rol_Draft_items_ResDTO> draft_Surgical_list = new List<Rol_Draft_items_ResDTO>();

                    string[] department_arr = { "Medicine", "FMCG", "Surgical", "ND FMCG" };

                    if (obj.rol_items.Count > 0)
                    {
                        foreach (var item in obj.rol_items)
                        {
                            if (item.product_type.ToLower() == department_arr[0].ToLower())
                            {
                                medecine_list.Add(item);
                            }
                            if (item.product_type.ToLower() == department_arr[1].ToLower() || item.product_type.ToLower() == department_arr[3].ToLower())
                            {
                                FMGC_list.Add(item);
                            }
                            if (item.product_type.ToLower() == department_arr[2].ToLower())
                            {
                                Surgical_list.Add(item);
                            }
                        }
                    }

                    if (obj.rol_draft_items.Count > 0)
                    {
                        foreach (var item in obj.rol_draft_items)
                        {
                            if (item.Department.ToLower() == department_arr[0].ToLower())
                            {
                                draft_medecine_list.Add(item);
                            }
                            if (item.Department.ToLower() == department_arr[1].ToLower() || item.Department.ToLower() == department_arr[3].ToLower())
                            {
                                draft_FMGC_list.Add(item);
                            }
                            if (item.Department.ToLower() == department_arr[2].ToLower())
                            {
                                draft_Surgical_list.Add(item);
                            }
                        }
                    }
                    obj.requested_by = obj.created_by;
                    obj.requested_datetime = DateTime.Now;
                    if (medecine_list.Count > 0)
                    {
                        obj.product_type = department_arr[0];
                        query = Rol_Excel_Insert_ResDTO.rol_mast_insert();
                        obj.rol_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                        rol_id = obj.rol_id.ToString();

                        foreach (var item in medecine_list)
                        {
                            query = Rol_Update_Item_ResDTO.rol_items_insert();
                            item.rol_id = obj.rol_id;
                            item.created_by = obj.created_by;
                            await _dp.Execute(query, item, Ecom_db);
                        }
                        foreach (var item in draft_medecine_list)
                        {
                            query = Rol_Draft_items_ResDTO.Rol_Draft_Items_Insert_Query();
                            item.rol_id = obj.rol_id;
                            item.created_by = obj.created_by;
                            await _dp.Execute(query, item, Ecom_db);
                        }

                        await SentROLEmail(obj.rol_id.Value, obj.created_by.Value, CommonFunctions.DataOnLive() ? 10 : 3,obj.order_type);
                    }
                    if (FMGC_list.Count > 0)
                    {
                        obj.product_type = department_arr[1];
                        query = Rol_Excel_Insert_ResDTO.rol_mast_insert();
                        obj.rol_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                        rol_id = rol_id == "" ? obj.rol_id.ToString() : rol_id + ", " + obj.rol_id.ToString();
                        foreach (var item in FMGC_list)
                        {
                            query = Rol_Update_Item_ResDTO.rol_items_insert();
                            item.rol_id = obj.rol_id;
                            item.created_by = obj.created_by;
                            await _dp.Execute(query, item, Ecom_db);
                        }
                        foreach (var item in draft_FMGC_list)
                        {
                            query = Rol_Draft_items_ResDTO.Rol_Draft_Items_Insert_Query();
                            item.rol_id = obj.rol_id;
                            item.created_by = obj.created_by;
                            await _dp.Execute(query, item, Ecom_db);
                        }

                        await SentROLEmail(obj.rol_id.Value, obj.created_by.Value, CommonFunctions.DataOnLive() ? 10 : 3, obj.order_type);
                    }
                    if (Surgical_list.Count > 0)
                    {
                        obj.product_type = department_arr[2];
                        query = Rol_Excel_Insert_ResDTO.rol_mast_insert();
                        obj.rol_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                        rol_id = rol_id == "" ? obj.rol_id.ToString() : rol_id + ", " + obj.rol_id.ToString();
                        foreach (var item in Surgical_list)
                        {
                            query = Rol_Update_Item_ResDTO.rol_items_insert();
                            item.rol_id = obj.rol_id;
                            item.created_by = obj.created_by;
                            await _dp.Execute(query, item, Ecom_db);
                        }
                        foreach (var item in draft_Surgical_list)
                        {
                            query = Rol_Draft_items_ResDTO.Rol_Draft_Items_Insert_Query();
                            item.rol_id = obj.rol_id;
                            item.created_by = obj.created_by;
                            await _dp.Execute(query, item, Ecom_db);
                        }

                        await SentROLEmail(obj.rol_id.Value, obj.created_by.Value, CommonFunctions.DataOnLive() ? 10 : 3, obj.order_type);
                    }

                    return new ResponseDTO(true, $"Requested Successfully" +
                        $" ID {rol_id}");

                }
                else
                {
                    var past_rol = (await _dp.SelectQuery<Rol_Update_Item_Master_ResDTO>(Rol_Update_Item_Master_ResDTO.Rol_Mast_List_Get_Query(), new { rol_id = obj.rol_id }, Ecom_db)).FirstOrDefault();
                    past_rol.rol_items = (await _dp.SelectQuery<Rol_Update_Item_ResDTO>(Get_Rol_Request_ListReqDTO.Rol_Items_Get_Query(), new { rol_id = obj.rol_id }, Ecom_db)).ToList();

                    if (past_rol.cancelled_datetime != null)
                    {
                        return new ResponseDTO(false, "This item already cancelled");
                    }
                    else if (obj.rol_status == ROL_STATUS.Requested.ToString())
                    {
                        if (past_rol.approved_datetime == null)
                        {
                            obj.requested_datetime = past_rol.requested_datetime == null ? DateTime.Now : past_rol.requested_datetime;
                            obj.requested_by = obj.created_by;
                            obj.requested_remarks = obj.remarks == null ? past_rol.requested_remarks : obj.remarks;
                            query = Rol_Update_Item_Master_ResDTO.Rol_Update_Request_Query();
                            await _dp.Execute(query, obj, Ecom_db);

                            return new ResponseDTO(true, "Request Updated");

                        }
                        else
                        {
                            return new ResponseDTO(false, $"This is already {past_rol.rol_status}");
                        }

                    }
                    else if (obj.rol_status == ROL_STATUS.Approved.ToString())
                    {
                        if (past_rol.requested_datetime == null) return new ResponseDTO(true, "Do not update the status approved");
                        if (past_rol.ordered_datetime == null)
                        {
                            obj.approved_datetime = past_rol.approved_datetime == null ? DateTime.Now : past_rol.approved_datetime;
                            obj.approved_by = obj.created_by;
                            obj.approval_remarks = obj.remarks == null ? past_rol.approval_remarks : obj.remarks;
                            query = Rol_Update_Item_Master_ResDTO.Rol_Update_Approved_Query();
                            await _dp.Execute(query, obj, Ecom_db);

                            foreach (var item in obj.rol_items)
                            {
                                query = Rol_Update_Item_ResDTO.Rol_Items_Approved_Query();
                                await _dp.Execute(query, item, Ecom_db);
                            }

                            await SentROLEmail(obj.rol_id.Value, obj.approved_by.Value, CommonFunctions.DataOnLive() ? (past_rol.product_type == ROL_PRODUCT_TYPE.FMCG.ToString() ? 30 : 11) : 3,obj.order_type);

                            return new ResponseDTO(true, "Request Approved");
                        }
                        else
                        {
                            return new ResponseDTO(false, $"This is already {past_rol.rol_status}");
                        }

                    }
                    else if (obj.rol_status == ROL_STATUS.Ordered.ToString())
                    {
                        if (past_rol.requested_datetime == null || past_rol.approved_datetime == null) return new ResponseDTO(true, "Do not update the status ordered");
                        if (past_rol.received_by == null)
                        {
                            obj.ordered_by = obj.created_by;
                            obj.ordered_datetime = past_rol.ordered_datetime == null ? DateTime.Now : past_rol.ordered_datetime;
                            obj.ordered_remarks = obj.remarks == null ? past_rol.ordered_remarks : obj.remarks;
                            query = Rol_Update_Item_Master_ResDTO.Rol_Update_Ordered_Query();
                            await _dp.Execute(query, obj, Ecom_db);
                            foreach (var item in obj.rol_items)
                            {
                                query = Rol_Update_Item_ResDTO.Rol_Items_Ordered_Query();
                                await _dp.Execute(query, item, Ecom_db);
                            }

                            return new ResponseDTO(true, "Request Ordered");

                        }
                        else
                        {
                            return new ResponseDTO(false, $"This is already {past_rol.rol_status}");
                        }

                    }
                    else if (obj.rol_status == ROL_STATUS.Received.ToString())
                    {
                        if (past_rol.requested_datetime == null || past_rol.approved_datetime == null || past_rol.ordered_datetime == null) return new ResponseDTO(false, "Do not update the status received");

                        obj.received_by = obj.created_by;
                        obj.remarks = obj.remarks == null ? past_rol.received_remarks : obj.remarks;

                        query = Rol_Update_Item_Master_ResDTO.Rol_Update_Received_Query();

                        await _dp.Execute(query, obj, Ecom_db);

                        foreach (var item in obj.rol_items)
                        {
                            query = Rol_Update_Item_ResDTO.Rol_Items_Received_Query();
                            await _dp.Execute(query, item, Ecom_db);
                        }

                        List<Rol_Update_Item_ResDTO> recived_items;
                        query = Rol_Update_Item_ResDTO.Get_Rol_Ordered_Items_Available_Query();
                        recived_items = (await _dp.SelectQuery<Rol_Update_Item_ResDTO>(query, new { rol_id = obj.rol_id }, Ecom_db)).ToList();

                        bool check_all_items_received = true;

                        foreach (var item in recived_items)
                        {
                            if (item.received_status == null)
                            {
                                check_all_items_received = false; break;
                            }
                        }

                        if (check_all_items_received)
                        {
                            obj.received_datetime = DateTime.Now;
                            obj.rol_status = ROL_STATUS.Completed.ToString();
                            query = Rol_Update_Item_Master_ResDTO.Rol_Update_Received_Query();
                            await _dp.Execute(query, obj, Ecom_db);

                        }

                        return new ResponseDTO(true, !check_all_items_received ? "Product received" : "All Products received");

                    }
                    else if (obj.rol_status == ROL_STATUS.Cancelled.ToString())
                    {
                        if (past_rol.ordered_datetime != null)
                        {
                            return new ResponseDTO(false, "Do not able cancel the order");
                        }
                        if (string.IsNullOrWhiteSpace(obj.remarks))
                        {
                            return new ResponseDTO(false, "Enter cancel remarks");
                        }
                        else
                        {
                            obj.cancelled_by = obj.created_by;
                            obj.cancelled_datetime = DateTime.Now;
                            query = Rol_Update_Item_Master_ResDTO.Rol_Update_Cancel_Query();
                            await _dp.Execute(query, obj, Ecom_db);
                        }
                        return new ResponseDTO(true, "Rol cancelled");

                    }
                }

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Get_Rol_List(Get_Rol_Request_ListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = Get_Rol_Request_ListReqDTO.Rol_List_Get_Query(obj);
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, Get_Rol_Request_ListResDTO>(query, obj, Ecom_db);
                if (data != null)
                {
                    foreach (var item in data)
                    {
                        query = Get_Rol_Request_ListReqDTO.Rol_Items_Get_Query();
                        item.rol_items = (await _dp.SelectQuery<Get_RolItem_Request_ListResDTO>(query, new { rol_id = item.rol_id }, Ecom_db)).ToList();
                        foreach (var rol_item in item.rol_items)
                        {
                            query = Rol_Draft_items_ResDTO.Draft_Items_Get_Query();

                            rol_item.draft_items = (await _dp.SelectQuery<Rol_Draft_items_ResDTO>(query, new { rol_id = item.rol_id, product_name = rol_item.product_name }, Ecom_db)).ToList();
                        }
                        query = Rol_Draft_items_ResDTO.Rol_Draft_Items_Get_Query();
                        item.rol_draft_items = (await _dp.SelectQuery<Rol_Draft_items_ResDTO>(query, new { rol_id = item.rol_id }, Ecom_db)).ToList();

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
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

     
        public async Task<bool> SentROLEmail(long rol_id, long from_emp_id, long to_emp_id,string order_type)
        {
            string subject = string.Empty;
            string body = string.Empty;
            try
            {
                var rolObj = (await _dp.SelectQuery<Get_Rol_Request_ListResDTO>(Get_Rol_Request_ListResDTO.rol_mast_select(), new { rol_id = rol_id }, Ecom_db)).FirstOrDefault();

                if (rolObj != null)
                {
                    var fromEmpObj = from_emp_id != 0 ? await GetEmployeeObj(from_emp_id) : null;
                    var toEmpObj = to_emp_id != 0 ? await GetEmployeeObj(to_emp_id) : null;

                    string query = UpcomingDeliveryListResDTO.clinic_master_select();
                    var fromclinicData = (await _dp.SelectQuery<UpcomingDeliveryListResDTO>(query, new { clinic_id = rolObj.clinic_id }, Ecom_db)).FirstOrDefault();
                    ROLEmailtemplate emailObj = new ROLEmailtemplate();


                    if (rolObj.rol_status == "Requested")
                    {
                        if (fromEmpObj != null)
                        {
                            subject = $"Confirmation: Your {(order_type=="ROL"?"ROL": "Special Indent")} Request #{rolObj.rol_id} Has Been Submitted";

                            emailObj.to_name = fromEmpObj.emp_name;
                            emailObj.from_name = "CHC Pharmacy System";
                            emailObj.rol_id = rolObj.rol_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.rol_status = rolObj.rol_status;
                            emailObj.requested_datetime = rolObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = $"This email confirms that your {(order_type == "ROL" ? "ROL" : "Special Indent")}  request has been successfully submitted and is awaiting approval.";
                            emailObj.end_desctiption = "You will be notified once an update is available. You can also check the status of your request at any time by logging into the dashboard.";
                            emailObj.order_type = order_type;

                            body = await GetROLEmailTemplate(emailObj);

                            if (!string.IsNullOrEmpty(fromEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(fromEmpObj.email_id, subject, body);
                            }
                        }

                        if (toEmpObj != null)
                        {
                            subject = $"Action Required: New {(order_type == "ROL" ? "ROL" : "Special Indent")} Request #{rolObj.rol_id} Awaits Your Approval";

                            emailObj.to_name = toEmpObj.emp_name;
                            emailObj.from_name = fromEmpObj.emp_name;
                            emailObj.rol_id = rolObj.rol_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.rol_status = rolObj.rol_status;
                            emailObj.requested_datetime = rolObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = $"A new {(order_type == "ROL" ? "ROL" : "Special Indent")}  request requires your review and approval.";
                            emailObj.end_desctiption = "Please log in to the dashboard to review the full details and take the necessary action.";
                            emailObj.order_type = order_type;

                            body = await GetROLEmailTemplate(emailObj);

                            if (!string.IsNullOrEmpty(toEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(toEmpObj.email_id, subject, body);
                            }
                        }
                    }
                    else if (rolObj.rol_status == "Approved")
                    {

                        if (toEmpObj != null)
                        {
                            subject = $"Action Required: {(order_type == "ROL" ? "ROL" : "Special Indent")} #{rolObj.rol_id} is Approved and Ready for Order";

                            emailObj.to_name = toEmpObj.emp_name;
                            emailObj.from_name = fromEmpObj.emp_name;
                            emailObj.rol_id = rolObj.rol_id.Value;
                            emailObj.requested_pharmacy = fromclinicData != null ? fromclinicData.area_name : "N/A";
                            emailObj.rol_status = rolObj.rol_status;
                            emailObj.requested_datetime = rolObj.requested_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.approved_datetime = rolObj.approved_datetime?.ToString("dd-MM-yyyy HH:mm");
                            emailObj.start_desctiption = $"The following {(order_type == "ROL" ? "ROL" : "Special Indent")}  request has been approved and is now ready for you to process the order.";
                            emailObj.end_desctiption = "Please log in to the dashboard to view the details and proceed with ordering.";
                            emailObj.order_type = order_type;

                            body = await GetROLEmailTemplate(emailObj);

                            if (!string.IsNullOrEmpty(toEmpObj.email_id))
                            {
                                await _deviceTokenService.SendEmail(toEmpObj.email_id, subject, body);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("Email", ex.ToString());
                return false;
            }
            return true;
        }


        public async Task<string> GetROLEmailTemplate(ROLEmailtemplate Obj)
        {
            string status = Obj.rol_status;

            string template = $@"<!DOCTYPE html>
<html lang=""en"">
<head>
  
</head>
<body style = ""background-color: #f5f7f9;
            color: #333333;
            line-height: 1.6;
            padding: 20px;"">
    <div class=""email-container"" style = ""max-width: 650px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.1);"">
        <div class=""email-header"" style = "" background: linear-gradient(180deg, #fff 30%, #fffaf0 80%, #efd1d1);
            color: white;
            padding: 25px 30px;
            text-align: center;"">
            <!-- <div class=""logo"">CHC Pharmacy</div> -->
            
            <h1 style=""font-size: 24px;
            color: #D33339;
            margin-bottom: 10px;"">{Obj.order_type} Request #{Obj.rol_id}</h1>
            <p style="" margin-bottom: 15px;
            font-size: 16px;
            color: #475569;"">Status: <span class=""status-requested"" style=""color: #f59e0b;
            font-weight: 600;"">{status}</span></p>
        </div>
        
        <div class=""email-body"" style = ""padding:15px 30px 0 30px;"">
            <p style="" margin-bottom: 15px;
            font-size: 14px;
            color: #475569;"">Dear <b>{Obj.to_name}</b>,</p>
            <p style="" margin-bottom: 15px;
            font-size: 14px;
            color: #475569;"">{Obj.start_desctiption}</p>
            
            <table class=""details-table"" style=""width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
            border-radius: 8px;
             font-size: 14px;
            overflow: hidden;
            box-shadow: 0 1px 5px rgba(0, 0, 0, 0.05);"">
                <tr>
                    <th style=""background-color: #f1f5f9;
            text-align: center;
            padding: 15px;
            font-weight: 600;
            color: #334155;
            border-bottom: 2px solid #e2e8f0;""  colspan=""2"">Request Details</th>
                   
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">{Obj.order_type} ID</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">{Obj.rol_id}</td>
                </tr>                
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">Requested Pharmacy</td>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">{Obj.requested_pharmacy}</td>
                </tr>
                <tr>
                    <td style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #475569;"">{Obj.order_type} Status</td>
                    <td class=""status-requested"" style="" padding: 15px;
            border-bottom: 1px solid #e2e8f0;
            color: #f59e0b;
            font-weight: 600;"">{status}</td>
                </tr>

                {await GetROLTableDatetime(Obj)}


            </table>            
            
            
            <p style="" margin-bottom: 15px;
            font-size: 14px;
            color: #475569;"">{Obj.end_desctiption}</p>
            
            <div style=""font-size: 14px; 
            color: #475569;"">Best regards,<br><b>{Obj.from_name}</b></div>

            <a href=""https://dashboard.chcpharmacy.com/"" class=""button"" style=""display: inline-block;
            background: #D33339;
            color: white;
            text-decoration: none;
            padding: 12px 25px;
            border-radius: 5px;
            font-weight: 600;
            margin: 20px 0;
            transition: background 0.3s;"">Login to Dashboard</a>
        </div>
        
        <div class=""email-footer"" style=""  background: #f1f5f9;
            padding: 20px 30px;
            text-align: center;
            font-size: 14px;
            color: #64748b;"">
            <p>© 2025 CHC Pharmacy System. All rights reserved.</p>
            <p>This is an automated notification. Please do not reply to this email.</p>
        </div>

            </div>
        </body>
        </html>";
            return template;
        }

        public async Task<string> GetROLTableDatetime(ROLEmailtemplate Obj)
        {

            string tabletd = $@"
        <tr>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.approved_datetime)}"">
                Requested Date
            </td>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.approved_datetime)}"">
                {Obj.requested_datetime}
            </td>
        </tr>";

            if (Obj.approved_datetime != null)
            {
                tabletd += $@"
        <tr>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.ordered_datetime)}"">
                Approved Date
            </td>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; {await returnstyle(Obj.ordered_datetime)}"">
                {Obj.approved_datetime}
            </td>
        </tr>";

                if (Obj.ordered_datetime != null)
                {
                    tabletd += $@"
        <tr>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; border-bottom: none;"">
                Ordered Date
            </td>
            <td style=""padding: 15px; border-bottom: 1px solid #e2e8f0; color: #475569; border-bottom: none;"">
                {Obj.ordered_datetime}
            </td>
        </tr>";

                }
            }

            return tabletd;
        }

        public async Task<ResponseDTO> Get_Tele_Order_List(Get_Tele_Order_ResDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = Get_Tele_Order_ResDTO.Tele_Order_Get_Query(obj);
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, Tele_Order_Response_ResDTO>(query, obj, Ecom_db);

                if (data != null)
                {
                    foreach(var item in data)
                    {
                        var delivery_dtl = (await _dp.SelectQuery<Tele_Order_Response_ResDTO>(Get_Tele_Order_ResDTO.delivery_details_select(), new { tele_order_id = item.tele_order_id}, Ecom_db)).FirstOrDefault();
                        if (delivery_dtl != null)
                        {
                            item.start_location = delivery_dtl.start_location;
                            item.end_location = delivery_dtl.end_location;
                            item.without_otp_reason = delivery_dtl.without_otp_reason;
                        }
                        query = Update_Tele_Order_Items.Tele_Order_Items_Select_Query();
                        item.tele_Order_Items=(await _dp.SelectQuery<Update_Tele_Order_Items>(query,new { tele_order_id=item.tele_order_id },Ecom_db)).ToList();
                    }
                    var response = new
                    {
                        totalCount = totalCount,
                        items = data
                    };
                    return new ResponseDTO(response);
                }

            }
            catch (Exception error)
            {
                CommonFunctions.ILoging("", error.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Update_Tele_Order_Request(Create_Tele_Order_RequestReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var validation = Tele_Order_Form_Validation(obj);
                if (!validation.Status)
                {
                    return validation;
                }
                if (obj.tele_order_id == null)
                {
                    if(obj.tele_order_status== TELE_ORDER_STATUS.requested.ToString())
                    {
                        obj.requested_datetime = DateTime.Now;
                        obj.requested_by = obj.created_by;

                        if (obj.delivery_type == "Home Delivery" && obj.requested_role== "pharmacist")
                        {
                            if (obj.delivered_by_id == null)
                            {
                                return new ResponseDTO(false, "Select Delivery Person");
                            }

                            obj.assigned_datetime = DateTime.Now;
                            obj.assigned_by= obj.created_by;
                            obj.tele_order_status = TELE_ORDER_STATUS.assigned.ToString();

                        }
                        else  if (obj.delivery_type == "Courier" && obj.requested_role == "pharmacist")
                        {
                            if (obj.courier_name == null)
                            {
                                return new ResponseDTO(false, "Select Courier Type");
                            }

                            obj.shipped_datetime = DateTime.Now;
                            obj.shipped_by = obj.created_by;
                            obj.tele_order_status = TELE_ORDER_STATUS.shipped.ToString();


                        }
                        if(obj.user_type== "pharmacist")
                        {
                            obj.requested_remarks = obj.remarks;
                        }
                        else
                        {
                            obj.request_pharmacy_remarks = obj.remarks;
                        }

                        query = Create_Tele_Order_RequestReqDTO.insert_tele_order_request();
                        obj.tele_order_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                        foreach(var item in obj.tele_Order_Items)

                        {
                            query = Update_Tele_Order_Items.insert_tele_order_items();
                            item.tele_order_id = obj.tele_order_id;
                            item.created_by = obj.created_by;
                            await _dp.Execute(query, item, Ecom_db);
                        }
                        if (obj.delivery_type == "Home Delivery" && obj.requested_role == "pharmacist")
                        {
                            obj.delivery_boy_phone_no = (await GetEmployeeObj(obj.delivered_by_id.Value)).phone_no;
                            query = Create_Tele_Order_RequestReqDTO.Insert_Delivery_Dtl_Query();
                            await _dp.Execute(query, obj, Ecom_db);
                        }
                        if (obj.delivery_type == "Counter" && obj.user_type == "pharmacist")
                        {
                            query = $@"SELECT * FROM {Tbl.clinic_master} WHERE clinic_id=@clinic_id";
                            var data = (await _dp.SelectQuery<ClinicReqDTO>(query, new { clinic_id = obj.clinic_id }, Ecom_db)).FirstOrDefault();
                            ChcDeliveryConfirmationReqDTO cDC = new ChcDeliveryConfirmationReqDTO();

                            cDC.phone_no = obj.patient_ph;
                            cDC.patient_name = obj.patient_name;
                            cDC.order_id = obj.tele_order_id.ToString();
                            cDC.google_review_link = data.google_review_link;
                      
                            await _qikberrychatService.Chc_Customer_Product_Readiness(cDC);
                            


                        }

                        return new ResponseDTO(true, "Request Created");
                    }
                    else
                    {
                        return new ResponseDTO(false, "Something went wrong");
                    }

                }
                else
                {

                    query = Create_Tele_Order_RequestReqDTO.Tele_Order_List_GetById_Query();

                    var past_obj = (await _dp.SelectQuery<Create_Tele_Order_RequestReqDTO>(query, new { tele_order_id = obj.tele_order_id }, Ecom_db)).FirstOrDefault();

                    obj.delivery_id = past_obj.delivery_id;

                    if (obj.delivered_by_id !=null)
                    {
                        obj.delivery_boy_phone_no = (await GetEmployeeObj(obj.delivered_by_id.Value)).phone_no;
                    }

                    query= Update_Tele_Order_Items.Tele_Order_Items_Select_Query();

                    past_obj.tele_Order_Items= (await _dp.SelectQuery<Update_Tele_Order_Items>(query, new { tele_order_id = obj.tele_order_id },Ecom_db)).ToList();

                    if (obj.cancelled_datetime != null || obj.delivered_datetime != null)
                    {
                        return new ResponseDTO(false, $"Already {obj.tele_order_status}");

                    }
                    obj.patient_ph = obj.patient_ph ?? past_obj.patient_ph;
                    obj.delivery_address_id = obj.delivery_address_id ?? past_obj.delivery_address_id;
                    obj.patient_availability_datetime = obj.patient_availability_datetime ?? past_obj.patient_availability_datetime;
                    obj.patient_ph = obj.patient_ph ?? past_obj.patient_ph;
                    if (obj.user_type == "pharmacist" )
                    {
                        obj.requested_remarks = obj.remarks ?? past_obj.requested_remarks;
                        obj.request_pharmacy_remarks = past_obj.request_pharmacy_remarks;
                    }
                    else
                    {
                        obj.request_pharmacy_remarks = obj.remarks ?? past_obj.request_pharmacy_remarks;
                        obj.requested_remarks =  past_obj.requested_remarks;
                    }

                    if (obj.tele_order_status == TELE_ORDER_STATUS.requested.ToString())
                    {
                      
                        obj.requested_by = obj.created_by;
                        obj.remarks = obj.remarks ?? past_obj.requested_remarks;
                        obj.tele_order_status = past_obj.tele_order_status;
                        if(obj.user_type=="crm"&& past_obj.ws_bill_no != null)
                        {
                            return new ResponseDTO(false, "Cannot be Update the status");
                        }

                        if (obj.delivery_type == "Home Delivery" && obj.user_type== "pharmacist")
                        {
                            if (past_obj.shipped_datetime != null && past_obj.hold_datetime==null)
                            {
                                return new ResponseDTO(false, "Order Already Shipped");
                            }
                            obj.assigned_datetime =past_obj.assigned_datetime?? DateTime.Now;
                            obj.assigned_by = obj.created_by;
                            obj.tele_order_status = TELE_ORDER_STATUS.assigned.ToString();
                            obj.courier_name = null;
                            obj.shipped_datetime = null;
                            
                        }
                        else if (obj.delivery_type == "Courier" && obj.user_type == "pharmacist")
                        {
                            obj.shipped_datetime = past_obj.shipped_datetime ?? DateTime.Now;
                            obj.shipped_by = obj.created_by;
                            obj.tele_order_status = TELE_ORDER_STATUS.shipped.ToString();
                            obj.assigned_datetime = null;
                            obj.delivered_by_id = null;

                        }
                        else if (obj.delivery_type == "Courier" && obj.user_type == "pharmacist")
                        {
                            obj.assigned_datetime = null;
                            obj.delivered_by_id = null;
                            obj.courier_name = null;
                            obj.shipped_datetime = null;

                        }

                            query = Create_Tele_Order_RequestReqDTO.update_tele_order_request();

                        await _dp.Execute(query, obj, Ecom_db);

                        await Update_Tele_Order_Items_Func(past_obj.tele_Order_Items, obj.tele_Order_Items, obj.tele_order_id, obj.created_by);
                        if (obj.delivery_type == "Home Delivery")
                        {
                            if (obj.delivery_id == null)
                            {
                                query = Create_Tele_Order_RequestReqDTO.Insert_Delivery_Dtl_Query();

                                await _dp.Execute(query, obj, Ecom_db);
                            }
                            else
                            {
                                query = Create_Tele_Order_RequestReqDTO.Update_Delivery_Dtl_Query();

                                await _dp.Execute(query, obj, Ecom_db);
                            }
                        }
                        else if (obj.delivery_type == "Counter" && obj.user_type == "pharmacist")
                        {
                            query = $@"SELECT * FROM {Tbl.clinic_master} WHERE clinic_id=@clinic_id";
                            var data = (await _dp.SelectQuery<ClinicReqDTO>(query, new { clinic_id = obj.clinic_id }, Ecom_db)).FirstOrDefault();
                            ChcDeliveryConfirmationReqDTO cDC = new ChcDeliveryConfirmationReqDTO();

                            cDC.phone_no = past_obj.patient_ph;
                            cDC.patient_name = past_obj.patient_name;
                            cDC.order_id = obj.tele_order_id.ToString();
                            cDC.google_review_link = data.google_review_link;
                            if (obj.delivery_type == "Counter")
                            {
                                await _qikberrychatService.Chc_Customer_Product_Readiness(cDC);
                            }


                        }

                        return new ResponseDTO(true, !string.IsNullOrEmpty(obj.ws_bill_no)? "Request Updated" : "Product Requested");

                    }
                    //else if (obj.tele_order_status == TELE_ORDER_STATUS.assignedPharmacy.ToString())
                    //{
                    //    if (past_obj.assigned_datetime != null)
                    //    {
                    //        return new ResponseDTO(false, "Cannot be update");
                    //    }

                    //    obj.request_pharmacy_datetime = obj.request_pharmacy_datetime ?? past_obj.request_pharmacy_datetime ?? DateTime.Now;
                    //    obj.request_pharmacy_by = obj.created_by;
                    //    obj.remarks = obj.remarks ?? past_obj.request_pharmacy_remarks;

                    //    query = Create_Tele_Order_RequestReqDTO.Update_Tele_Order_AssignPharmacy_Query();

                    //    await _dp.Execute(query, obj, Ecom_db);

                    //    await Update_Tele_Order_Items_Func(past_obj.tele_Order_Items, obj.tele_Order_Items, obj.tele_order_id, obj.created_by);

                    //    return new ResponseDTO(true, "Assigned to pharmacy");
                    //}
                    //else if (obj.tele_order_status == TELE_ORDER_STATUS.assigned.ToString())
                    //{
                    //    if (past_obj.shipped_datetime != null && past_obj.hold_datetime == null)
                    //    {
                    //        return new ResponseDTO(false, "Cannot be update");
                    //    }
                    //    if (obj.delivery_type != "CHC Delivery")
                    //    {
                    //        return new ResponseDTO(false, "Change the status Assigned Courier");
                    //    }

                    //    obj.assigned_datetime = obj.assigned_datetime ?? past_obj.assigned_datetime ?? DateTime.Now;

                    //    obj.assigned_by = obj.created_by;

                    //    query = Create_Tele_Order_RequestReqDTO.Update_Tele_Order_AssignDelivery_Person_Query();

                    //    await _dp.Execute(query, obj, Ecom_db);

                    //    await Update_Tele_Order_Items_Func(past_obj.tele_Order_Items, obj.tele_Order_Items, obj.tele_order_id, obj.created_by);

                    //    if (obj.delivery_id == null)
                    //    {
                    //        query = Create_Tele_Order_RequestReqDTO.Insert_Delivery_Dtl_Query();

                    //        await _dp.Execute(query, obj, Ecom_db);
                    //    }
                    //    else
                    //    {
                    //        query = Create_Tele_Order_RequestReqDTO.Update_Delivery_Dtl_Query();

                    //        await _dp.Execute(query, obj, Ecom_db);
                    //    }
                    //    return new ResponseDTO(true, "Assigned");
                    //}
                    else if (obj.tele_order_status == TELE_ORDER_STATUS.cancelled.ToString())
                    {
                        obj.cancelled_by = obj.created_by;
                        obj.cancelled_datetime = DateTime.Now;
                        query = Create_Tele_Order_RequestReqDTO.Update_Tele_Order_Cancelled_Query();
                        await _dp.Execute(query, obj, Ecom_db);
                        if (obj.delivery_id != null)
                        {
                            query = Create_Tele_Order_RequestReqDTO.Cancel_Delivery_Dtl_Query();
                            await _dp.Execute(query, obj, Ecom_db);
                        }
                        return new ResponseDTO(true, "Request Cancelled");

                    }
                    //else if (obj.tele_order_status == TELE_ORDER_STATUS.shipped.ToString())
                    //{
                    //    if (obj.delivery_type != "Courier")
                    //    {
                    //        return new ResponseDTO(false, "Change the status Assigned");
                    //    }
                    //    obj.shipped_datetime = past_obj.shipped_datetime ?? DateTime.Now;
                    //    query = Create_Tele_Order_RequestReqDTO.Update_Tele_Order_Shipped_Query();
                    //    await _dp.Execute(query, obj, Ecom_db);
                    //    await Update_Tele_Order_Items_Func(past_obj.tele_Order_Items, obj.tele_Order_Items, obj.tele_order_id, obj.created_by);

                    //    return new ResponseDTO(true, "Updated Courier");

                    //}
                    else if (obj.tele_order_status == TELE_ORDER_STATUS.delivered.ToString() && obj.delivery_type != "Home Delivery")
                    {
                        if((obj.delivery_type== "Courier" || obj.delivery_type== "Home Delivery") && past_obj.shipped_datetime == null || past_obj.ws_bill_no==null)
                        {
                            return new ResponseDTO(false, "Cannot Update the status");
                        }
                       

                        obj.delivered_datetime = past_obj.delivered_datetime ?? DateTime.Now;
                        query = Create_Tele_Order_RequestReqDTO.Update_Tele_Order_Delivered_Query();
                        await _dp.Execute(query, obj, Ecom_db);
                      
                        return new ResponseDTO(true, "Updated Successfully");

                    }
                    else
                    {
                        return new ResponseDTO(false, "Something went wrong");
                    }

                }

            }
            catch (Exception error)
            {
                CommonFunctions.ILoging("", error.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        private async Task Update_Tele_Order_Items_Func(List<Update_Tele_Order_Items> pastItems, List<Update_Tele_Order_Items> newItems, long? teleOrderId, long? userId)
        {
            pastItems ??= new List<Update_Tele_Order_Items>();
            newItems ??= new List<Update_Tele_Order_Items>();

            var existingIds = pastItems.Where(x => x.tele_order_item_id != null).Select(x => x.tele_order_item_id).ToList();

            var incomingIds = newItems.Where(x => x.tele_order_item_id != null).Select(x => x.tele_order_item_id).ToList();

            var toDelete = existingIds.Except(incomingIds).ToList();

            // 🔴 DELETE removed
            if (toDelete.Any())
            {

                await _dp.Execute(Update_Tele_Order_Items.Remove_Tele_Items_Query(),new
                    {
                        ids = toDelete,
                        userId = userId,
                        deleted_datetime = DateTime.Now
                    },
                    Ecom_db
                );
            }


            // 🟢 INSERT / UPDATE
            foreach (var item in newItems)
            {
                if (item.tele_order_item_id == null)
                {
                    item.tele_order_id = teleOrderId;
                    item.created_by = userId;

                    await _dp.Execute(Update_Tele_Order_Items.insert_tele_order_items(),item,Ecom_db);
                }
                else
                {
                    await _dp.Execute(Update_Tele_Order_Items.Update_Tele_Order_Items_Query(),item,Ecom_db
                    );
                }
            }
        }

        private ResponseDTO Tele_Order_Form_Validation(Create_Tele_Order_RequestReqDTO obj)
        {
            if (obj == null)
                return new ResponseDTO(false, "Invalid request");

            // 🔹 Common validations
            if (obj.patient_id == null || obj.patient_id == 0)
                return new ResponseDTO(false, "Patient is required");

            if (string.IsNullOrWhiteSpace(obj.tele_order_status))
                return new ResponseDTO(false, "Tele order status is required");

            if (string.IsNullOrWhiteSpace(obj.patient_ph))
                return new ResponseDTO(false, "Patient phone number is required");

            if ((obj.delivery_address_id == null || obj.delivery_address_id == 0 )&& obj.delivery_type!= "Counter")
                return new ResponseDTO(false, "Delivery address is required");


            return new ResponseDTO(true, "Valid");
        }



    }




    public class CommitementEmailtemplate
    {
        public long? commitment_id { get; set; }
        public long? bounce_id { get; set; }
        public string from_name { get; set; }
        public string to_name { get; set; }
        public string start_desctiption { get; set; }
        public string end_desctiption { get; set; }
        public string requested_pharmacy { get; set; }
        public string commitment_status { get; set; }
        public string bounce_status { get; set; }
        public string requested_datetime { get; set; }
        public string approved_datetime { get; set; }
        public string ordered_datetime { get; set; }
        public string crm_datetime { get; set; }
        public string received_datetime { get; set; }
        public string delivered_datetime { get; set; }
    }

    public class BounceEmailtemplate
    {
        public long? bounce_id { get; set; }
        public string from_name { get; set; }
        public string to_name { get; set; }
        public string start_desctiption { get; set; }
        public string end_desctiption { get; set; }
        public string requested_pharmacy { get; set; }
        public string bounce_status { get; set; }
        public string requested_datetime { get; set; }
        public string approved_datetime { get; set; }
        public string ordered_datetime { get; set; }
        public string crm_datetime { get; set; }
        public string received_datetime { get; set; }
        public string delivered_datetime { get; set; }
    }
    public class ROLEmailtemplate
    {
        public long? rol_id { get; set; }
        public string from_name { get; set; }
        public string to_name { get; set; }
        public string start_desctiption { get; set; }
        public string end_desctiption { get; set; }
        public string requested_pharmacy { get; set; }
        public string rol_status { get; set; }
        public string requested_datetime { get; set; }
        public string approved_datetime { get; set; }
        public string ordered_datetime { get; set; }
        public string order_type { get; set; }
    }


}
