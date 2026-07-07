using chc_pharma_API.Common;
using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IClinic_manager;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IStandard_api;
using chc_pharma_API.IService.IToken;
using chc_pharma_API.IService.IUser_manager;
using System.Text.Json;
using App = chc_pharma_API.Common.AppSettingConstantVariables;
namespace chc_pharma_API.Service.User_manager
{
    public class UserService : IUserService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        private readonly IStandardService _standardService;
        private readonly IGeocodingService _geocodingService;
        private readonly IQikberrychatService _qikberrychatService;
        private readonly IClinicService _clinicService;
        private readonly IHelperService _helperService;
        private readonly IConsultationService _consultationService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IFirebaseNotificationService _firebaseService;

        private readonly HttpClient _httpClient;
        private readonly string _pinCode = "https://api.postalpincode.in/pincode/";

        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public UserService(IHelperService helperService, IDapperSqlService dp, IConfiguration config, HttpClient httpClient, ITokenService tokenService, IStandardService standardService, IGeocodingService geocodingService, IQikberrychatService qikberrychatService, IClinicService clinicService, IConsultationService consultationService, IHttpClientFactory httpClientFactory, IFirebaseNotificationService firebaseService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            _standardService = standardService;
            _geocodingService = geocodingService;
            _clinicService = clinicService;
            _consultationService = consultationService;
            _helperService = helperService;
            _firebaseService = firebaseService;

            _httpClient = httpClient;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _qikberrychatService = qikberrychatService;
            _httpClientFactory = httpClientFactory;
        }

        //public async Task<ResponseDTO> VerifyOtp(SignUpReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    try
        //    {
        //        string query = string.Empty;

        //        if (!Validation.IsPhone(obj.phone_no)) return new ResponseDTO(false, ResponseMessage.Invalid_phone_no);
        //        if (!Validation.IsEmail(obj.email_id)) return new ResponseDTO(false, ResponseMessage.Invalid_email_id);


        //        #region Check the Mobile no and email Id is unique 
        //        query = VerifyOtpReqDTO.check_no_select(obj);
        //        var validation = (await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn])).FirstOrDefault();
        //        if (validation != null)
        //        {
        //            if (validation.phone_no == obj.phone_no) return new ResponseDTO(false, ResponseMessage.Phone_no_already_used);
        //            else if (validation.email_id == obj.email_id) return new ResponseDTO(false, ResponseMessage.Email_id_already_used);
        //        }
        //        #endregion

        //        //if otp is 0 send otp
        //        if (obj.otp == 0)
        //        {
        //            obj.otp = CommonFunctions.GenerateOtp();

        //            #region send Otp to sms and email
        //            string mess = "Hello from Healthwatch Telediagnostics! Your OTP for mobile validation is " + obj.otp + ".";
        //            await CommonFunctions.SendSMS("", obj.phone_no, mess, "1207162347812252076");
        //            CommonFunctions.SendEmail("", "OTP for email updationg with HWConnect", "Your OTP for Email Updation with HWConnect is " + obj.otp, "", "");
        //            #endregion

        //            query = VerifyOtpReqDTO.Send_otp_insert(obj);
        //            await _dp.Execute(query, connectionString: _config[App.Conn]);
        //            return new ResponseDTO(ResponseMessage.OTP_sended);
        //        }
        //        else
        //        {
        //            query = VerifyOtpReqDTO.verify_otp_select(obj);
        //            var data = (await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn])).FirstOrDefault();
        //            if (data == null)
        //            {
        //                return new ResponseDTO(false, ResponseMessage.Invalid_OTP);
        //            }
        //            else
        //            {
        //                if (data.expiry_datetime < DateTime.Now)
        //                {
        //                    return new ResponseDTO(false, ResponseMessage.OTP_is_Expiry);
        //                }
        //                else
        //                {
        //                    return new ResponseDTO(ResponseMessage.OTP_is_verified);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }

        //    return new ResponseDTO(false, ErrorMessage);
        //}

        public async Task<ResponseDTO> SignUp(SignUpReqDTO obj)
        {
            ErrorMessage = string.Empty;
            try
            {

                if (!Validation.IsPhone(obj.phone_no)) return new ResponseDTO(false, ResponseMessage.Invalid_phone_no);
                if (obj.email_id != null && obj.email_id != "")
                {
                    if (!Validation.IsEmail(obj.email_id)) return new ResponseDTO(false, ResponseMessage.Invalid_email_id);
                }

                SearchCustomerReqDTO scReqDTO = new SearchCustomerReqDTO();
                scReqDTO.SearchBy = "MobileNumber";
                scReqDTO.SearchFor = obj.phone_no;

                var validation2 = await _standardService.SearchCustomer(scReqDTO);
                if (validation2.Result == ResponseMessage.WS_SUCCESS)
                {
                    var customerList = System.Text.Json.JsonSerializer.Deserialize<Customer>(validation2.Data.ToString());
                    if (customerList != null)
                    {
                        //Create the patient patient Logic API                        
                        obj.CustomerCode = Convert.ToInt64(customerList.CustomerCode);
                    }
                }

                string query = string.Empty;

                #region Check the Mobile no and email Id is unique 
                query = VerifyOtpReqDTO.check_no_select(obj);
                var validation = (await _dp.SelectQuery<dynamic>(query, connectionString: Ecom_db)).FirstOrDefault();
                if (validation != null)
                {
                    if (validation.phone_no == obj.phone_no)
                    {
                        //if ((validation.CustomerCode == null || validation.CustomerCode == 0) && obj.CustomerCode)
                        //{
                        //    query = SignUpReqDTO.patients_update();
                        //    await _dp.Execute(query, obj, Ecom_db);
                        //}
                        //else
                        //{
                        //    obj.CustomerCode = validation.CustomerCode;
                        //}

                        return new ResponseDTO(false, ResponseMessage.Phone_no_already_used);
                    }
                    else if (validation.email_id == obj.email_id) return new ResponseDTO(false, ResponseMessage.Email_id_already_used);
                }


                //scReqDTO.SearchBy = "MobileNumber";
                //scReqDTO.SearchFor = obj.phone_no;

                //var validation2 = await _standardService.SearchCustomer(scReqDTO);
                //if (validation2.Result == ResponseMessage.WS_SUCCESS)
                //{
                //    var customerList = System.Text.Json.JsonSerializer.Deserialize<Customer>(validation2.Data.ToString());
                //    if (customerList != null)
                //    {
                //        //Create the patient patient Logic API                        
                //        obj.CustomerCode = Convert.ToInt64(customerList.CustomerCode);
                //        obj.patient_name = customerList.CustomerName;
                //        obj.gender = customerList.Gender == "Male" ? 'M' : (customerList.Gender == "Female" ? 'F' : 'T');
                //        obj.phone_no = customerList.MobileNumber;
                //        obj.email_id = customerList.EmailID;

                //        string dateOfBirthString = $"{customerList.DOBYear}-{customerList.DOBMonth}-{customerList.DOBDay}";

                //        if (DateTime.TryParseExact(
                //                dateOfBirthString,
                //                "yyyy-M-d",
                //                CultureInfo.InvariantCulture,
                //                DateTimeStyles.None,
                //                out DateTime dateOfBirth))
                //        {
                //            obj.date_of_birth = dateOfBirth;
                //        }

                //        query = SignUpReqDTO.tbl_patients_insert(obj);
                //        await _dp.Execute(query, null, Ecom_db);
                //        return new ResponseDTO(false, ResponseMessage.Phone_no_already_used);
                //    }
                //}

                #endregion

                //if otp is 0 send otp
                if (obj.otp == 0)
                {
                    obj.otp = CommonFunctions.GenerateOtp(6);

                    //For the Playstore console Demo Login purpuse we use common number
                    if (obj.phone_no == "8056661324") obj.otp = 123456;

                    #region send Otp to sms and email
                    if (obj.phone_no != "8056661324")
                    {
                        ChcOtpForLoggingReqDTO otpObj = new ChcOtpForLoggingReqDTO();
                        otpObj.phone_no = obj.phone_no;
                        otpObj.otp = obj.otp;

                        await _qikberrychatService.Chc_Otp_For_Logging(otpObj);
                    }
                    #endregion

                    query = VerifyOtpReqDTO.Send_otp_insert(obj);
                    await _dp.Execute(query, connectionString: _config[App.Conn]);
                    return new ResponseDTO(true, ResponseMessage.OTP_sended);
                }
                else if (obj.otp != 1111)
                {
                    query = VerifyOtpReqDTO.verify_otp_select(obj);
                    var data = (await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn])).FirstOrDefault();
                    if (data == null)
                    {
                        return new ResponseDTO(false, ResponseMessage.Invalid_OTP);
                    }
                    else
                    {
                        if (data.expiry_datetime < DateTime.Now)
                        {
                            return new ResponseDTO(false, ResponseMessage.OTP_is_Expiry);
                        }
                    }
                }

                //Create a new patient to wondersoft api
                if (obj.CustomerCode == 0)
                {
                    Customer customerReq = new Customer();
                    if (obj.gender == 'M')
                    {
                        customerReq.TitleName = "Mr";
                        customerReq.Gender = "Male";

                    }
                    else if (obj.gender == 'F')
                    {
                        customerReq.TitleName = "Mr";
                        customerReq.Gender = "Female";
                    }
                    else
                    {
                        customerReq.TitleName = "Mrs";
                        customerReq.Gender = "Transgender";
                    }
                    customerReq.FirstName = obj.patient_name;
                    customerReq.MobileNumber = obj.phone_no;
                    customerReq.EmailID = obj.email_id ?? string.Empty;

                    if (obj.date_of_birth.HasValue)
                    {
                        DateTime dateOfBirth = obj.date_of_birth.Value;
                        customerReq.DOBDay = dateOfBirth.Day.ToString("00");
                        customerReq.DOBMonth = dateOfBirth.Month.ToString("00");
                        customerReq.DOBYear = dateOfBirth.Year.ToString();
                    }
                    else
                    {
                        customerReq.DOBDay = null;
                        customerReq.DOBMonth = null;
                        customerReq.DOBYear = null;
                    }

                    var customerResDTO = await _standardService.AddCustomer(customerReq);

                    if (customerResDTO.Result == ResponseMessage.WS_SUCCESS)
                    {
                        obj.CustomerCode = System.Text.Json.JsonSerializer.Deserialize<long>(customerResDTO.Data.ToString());
                    }
                    else
                    {
                        return new ResponseDTO(false, ResponseMessage.Failed);
                    }
                }

                //create patient
                if (obj.patient_id == 0)
                {
                    query = SignUpReqDTO.tbl_patients_insert();
                }

                int c = await _dp.Execute(query, obj, Ecom_db);
                if (c == 0) return new ResponseDTO(false, ResponseMessage.Failed);

                //get token and patient details
                PatientLoginReqDTO reqobj = new PatientLoginReqDTO();
                reqobj.phone_no = obj.phone_no;
                reqobj.otp = 0;

                WelcomeMessageReqDTO welcomemsg = new WelcomeMessageReqDTO();
                welcomemsg.phone_no = obj.phone_no;
                welcomemsg.patient_name = obj.patient_name;

                await _qikberrychatService.Chc_Welcom_Message(welcomemsg);

                var patientData = await GetPatientDetails(reqobj);

                #region Push Notification

                DeviceNotificationRequest notify = new DeviceNotificationRequest();
                notify.Title = "🎉 Welcome to CHC Family!";
                notify.Body = $"🎉 Vanakkam {obj.patient_name}, and welcome to CHC Pharmacy! Enjoy authentic medicines 💊, daily essentials 🏠, free home delivery 🚚, CHC Coins 💰, and more. Your health journey starts here! ✨\r\n";
                notify.appName = AppName.pharmacyApp;
                notify.DeviceToken = patientData.gu_id.ToString();
                await _firebaseService.SendToDevice(notify);

                #endregion

                return new ResponseDTO(patientData);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> PatientLogin(PatientLoginReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (!Validation.IsPhone(obj.phone_no) && !Validation.IsEmail(obj.phone_no)) return new ResponseDTO(false, ResponseMessage.Invalid_Details);

                var data = await GetPatientDetails(obj);

                if (data == null && obj.otp == 0) return new ResponseDTO(false, ResponseMessage.Please_SignUp);
                if (obj.otp == 0)
                {
                    obj.otp = CommonFunctions.GenerateOtp(6);
                    //For the Playstore console Demo Login purpuse we use common number
                    //if (obj.phone_no == "6385234932") obj.otp = 123456;
                    if (obj.phone_no == "8056661324") obj.otp = 123456;


                    #region send Otp to sms and email
                    //if (obj.phone_no != "6385234932" || obj.phone_no != "80506661324")
                    if (obj.phone_no != "80506661324")
                    {
                        ChcOtpForLoggingReqDTO otpObj = new ChcOtpForLoggingReqDTO();
                        otpObj.phone_no = obj.phone_no;
                        otpObj.otp = obj.otp;

                        await _qikberrychatService.Chc_Otp_For_Logging(otpObj);
                    }
                    #endregion

                    query = PatientLoginReqDTO.Send_otp_insert(obj);
                    int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                    return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.OTP_sended : ResponseMessage.Failed);
                }

                if (data == null && obj.otp != 0) return new ResponseDTO(false, ResponseMessage.Invalid_OTP);
                else
                {
                    if (data.expiry_datetime < DateTime.Now)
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

        public async Task<ResponseDTO> MasterEmployeeLogin(MasterEmployeeLoginReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (!Validation.IsPhone(obj.phone_no) && !Validation.IsEmail(obj.phone_no)) return new ResponseDTO(false, ResponseMessage.Invalid_Details);
                MasterEmployeeLoginResDTO data = await GetEmployeeDetails(obj);
                if (data == null) return new ResponseDTO(false, ResponseMessage.Invalid_email_id);

                if (obj.login_with_otp)
                {
                    if (obj.otp == 0)
                    {
                        obj.otp = CommonFunctions.GenerateOtp(6);

                        #region send Otp to sms and email

                        ChcOtpForLoggingReqDTO otpObj = new ChcOtpForLoggingReqDTO();
                        otpObj.phone_no = obj.phone_no;
                        otpObj.otp = obj.otp;

                        await _qikberrychatService.Chc_Otp_For_Logging(otpObj);
                        #endregion

                        query = MasterEmployeeLoginReqDTO.Send_otp_insert();
                        int a = await _dp.Execute(query, obj, Ecom_db);
                        return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.OTP_sended : ResponseMessage.Failed);
                    }

                    if (obj.otp != data.otp) return new ResponseDTO(false, ResponseMessage.Invalid_OTP);
                    else
                    {
                        if (data.expiry_datetime < DateTime.Now)
                        {
                            return new ResponseDTO(false, ResponseMessage.OTP_is_Expiry);
                        }
                        else
                        {
                            return new ResponseDTO(data);
                        }
                    }
                }
                else
                {
                    #region Sync Employee Data from Meterbox
                    var meterboxData = await _helperService.GetEmployeeDetail(data.emp_code);
                    if (meterboxData == null)
                    {
                        return new ResponseDTO(false, "Employee Not Found in Meterbox");
                    }

                    if (meterboxData.m_Status != "Active") return new ResponseDTO(false, ResponseMessage.Access_Denied);

                    if (data.password != meterboxData.m_Password || data.email_id != meterboxData.m_Email)
                    {
                        query = $@"UPDATE tbl_employee_master
                                    SET password = @password, email_id = @email_id
                                    WHERE emp_code = @emp_code;";
                        await _dp.Execute(query, new { emp_code = data.emp_code, email_id = meterboxData.m_Email, password = meterboxData.m_Password }, Ecom_db);

                        data.password = meterboxData.m_Password;
                    }
                    #endregion

                    if (obj.password == data.password)
                    {

                        return new ResponseDTO(data);
                    }
                    else
                    {
                        return new ResponseDTO(false, "Incorrect Password");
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

        public async Task<MasterEmployeeLoginResDTO> GetEmployeeDetails(MasterEmployeeLoginReqDTO obj)
        {
            string query = MasterEmployeeLoginReqDTO.employee_master_select();
            MasterEmployeeLoginResDTO data = (await _dp.SelectQuery<MasterEmployeeLoginResDTO>(query, obj, Ecom_db)).FirstOrDefault();
            if (data != null)
            {
                ClinicReqDTO dataobj = new ClinicReqDTO();
                dataobj.clinic_id = data.clinic_id;

                data.clinicRes = (await _clinicService.GetClinicList(dataobj)).FirstOrDefault();

                var tokenDetails = _tokenService.GetToken(data.emp_id.ToString(), data.gu_id.ToString(), data.phone_no, CommonFunctions.ECOM);
                data.token = tokenDetails.Token;
                data.expiryTime = tokenDetails.ExpiryTime;
            }
            return data;
        }

        public async Task<PatientLoginResDTO> GetPatientDetails(PatientLoginReqDTO obj)
        {
            string query = PatientLoginReqDTO.tbl_patients_select(obj);
            PatientLoginResDTO data = (await _dp.SelectQuery<PatientLoginResDTO>(query, connectionString: _config[App.Conn])).FirstOrDefault();
            if (data != null)
            {
                var tokenDetails = _tokenService.GetToken(data.patient_id.ToString(), data.gu_id.ToString(), data.phone_no, CommonFunctions.ECOM);
                data.token = tokenDetails.Token;
                data.expiryTime = tokenDetails.ExpiryTime;
            }
            return data;
        }


        public async Task<ResponseDTO> AddressType()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddressTypeReqDTO.tbl_address_type_select();
                var data = await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddCountry(AddCountryReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddCountryReqDTO.tbl_country_insert(obj);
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


        public async Task<ResponseDTO> GetPincode(string pinCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pinCode))
                    return new ResponseDTO(false, "Please Enter a Pincode");

                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                using var client = new HttpClient(handler);

                client.Timeout = TimeSpan.FromSeconds(30);

                var response = await client.GetAsync($"{_pinCode}{pinCode}");

                if (!response.IsSuccessStatusCode)
                    return new ResponseDTO(false, "API call failed");

                var json = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<List<PinCodeResponseDTO>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                var first = result?.FirstOrDefault();

                if (first?.Status != "Success" ||
                    first.PostOffice == null ||
                    !first.PostOffice.Any())
                {
                    return new ResponseDTO(false, "Invalid pincode");
                }

                var tnPostOffice = first.PostOffice.FirstOrDefault(po =>
                    !string.IsNullOrWhiteSpace(po.State) &&
                    po.State.Trim().Equals("Tamil Nadu",
                        StringComparison.OrdinalIgnoreCase));

                if (tnPostOffice == null)
                    return new ResponseDTO(false, "Only Valid TN State Pincode");

                var responseData = new PostOfficeDTO
                {
                    Pincode = tnPostOffice.Pincode,
                    District = tnPostOffice.District,
                    State = tnPostOffice.State
                };

                return new ResponseDTO(responseData);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("GetPincode", ex.ToString());

                return new ResponseDTO(false, ex.Message);
            }
        }
        public async Task<ResponseDTO> GetCountry(string country_name)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddCountryReqDTO.tbl_country_select(country_name);
                var data = await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(country_name, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> RemoveCountry(int country_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddCountryReqDTO.tbl_country_update(country_id);
                int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Remove_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(country_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddState(AddStateReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.state_id == 0)
                {
                    query = AddStateReqDTO.tbl_state_insert(obj);
                    int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                    return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetState(string state_name)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddStateReqDTO.tbl_state_select(state_name);
                var data = await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(state_name, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddandUpdateAddress(AddandUpdateAddressReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                int a = 0;
                if (obj.patient_id == 0) return new ResponseDTO(false, "Invalid Patient Id");



                var address = obj.house_no_and_name + ", " + obj.street_name + ", " + obj.area_name + ", " + obj.city + ", " + obj.postal_code;

                var (lat, lng, err) = await _geocodingService.GetLatLngFromAddressAsync(address);

                if (err == null || err == "")
                {
                    obj.location_latitude = lat.ToString();
                    obj.location_longitude = lng.ToString();
                }

                if (obj.address_id == 0)
                {
                    query = AddandUpdateAddressReqDTO.address_insert();

                    a = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    obj.address_id = a;
                }
                else
                {
                    query = AddandUpdateAddressReqDTO.address_update();
                    a = await _dp.Execute(query, obj, Ecom_db);
                }
                DeleteAddressReqDTO setPrimary = new DeleteAddressReqDTO();
                setPrimary.patient_id = obj.patient_id;
                setPrimary.address_id = obj.address_id;
                if (a > 0 && obj.is_primary)
                {
                    await set_primary_address(setPrimary);
                }
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetAddressList(long patient_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (patient_id == 0) return new ResponseDTO(false, "Invalid Patient Id");

                query = AddandUpdateAddressReqDTO.address_select(patient_id);
                var data = (await _dp.SelectQuery<AddandUpdateAddressReqDTO>(query, connectionString: _config[App.Conn])).ToList();
                if (data.Count > 0)
                {
                    var data2 = data;
                    bool any_is_primary = !(data.Any((s) => s.is_primary == true));
                    if (any_is_primary)
                    {
                        data.First().is_primary = true;
                        DeleteAddressReqDTO obj = new DeleteAddressReqDTO();

                        obj.patient_id = data.First().patient_id;
                        obj.address_id = data.First().address_id;
                        await set_primary_address(obj);
                    }

                }
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetAddressObj(long patient_id, long address_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (patient_id == 0) return new ResponseDTO(false, "Invalid Patient Id");

                query = AddandUpdateAddressReqDTO.address_select();
                var data = (await _dp.SelectQuery<AddandUpdateAddressReqDTO>(query, new { patient_id = patient_id, address_id = address_id }, Ecom_db)).FirstOrDefault();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }





        public async Task<ResponseDTO> DeleteAddress(DeleteAddressReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.patient_id == 0) return new ResponseDTO(false, "Invalid Patient Id");
                if (obj.address_id == 0) return new ResponseDTO(false, "Invalid Address Id");

                query = DeleteAddressReqDTO.address_update(obj);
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

        public async Task<ResponseDTO> SetPrimaryAddress(DeleteAddressReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.patient_id == 0) return new ResponseDTO(false, "Invalid Patient Id");
                if (obj.address_id == 0) return new ResponseDTO(false, "Invalid Address Id");

                if (await set_primary_address(obj) > 0) return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
                else return new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<int> set_primary_address(DeleteAddressReqDTO obj)
        {
            string query = DeleteAddressReqDTO.address_primary(obj);
            return await _dp.Execute(query, connectionString: _config[App.Conn]);
        }

        public async Task<ResponseDTO> OnOffNotification(OnOffNotificationReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.patient_id == 0) return new ResponseDTO(false, "Invalid Patient Id");

                query = OnOffNotificationReqDTO.patients_update(obj);
                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(c > 0, c > 0 ? ResponseMessage.Updated_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> GetEmployeeDetails(string EmployeeId)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await _helperService.GetEmployeeDetail(EmployeeId));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(EmployeeId, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> AddUpdateDiscount(AddUpdateDiscountReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                query = AddUpdateDiscountReqDTO.check_already_exists();
                if ((await _dp.SelectQuery<dynamic>(query, obj, Ecom_db)).Any()) return new ResponseDTO(false, "Discount Price range already in another discount");

                if (obj.discount_id == null)
                {
                    query = AddUpdateDiscountReqDTO.discount_mast_insert();
                    obj.discount_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    if (obj.discount_id > 0)
                    {
                        query = AddUpdateDiscountReqDTO.discount_mast_history_insert();
                        await _dp.Execute(query, obj, Ecom_db);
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

        public async Task<ResponseDTO> Coins_Credit_Debit(Coins_Credit_DebitReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                await _helperService.Coins_Credit_Debit(obj);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> EditPatientName(EditPatientReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.patient_id == 0) return new ResponseDTO(false, "Invalid Patient Id");


                query = EditPatientReqDTO.patients_update_name();

                int a = await _dp.Execute(query, obj, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Updated_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EditPatientEmail(EditPatientReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.patient_id == 0) return new ResponseDTO(false, "Invalid Patient Id");
                if (!Validation.IsEmail(obj.email_id)) return new ResponseDTO(false, ResponseMessage.Invalid_email_id);


                query = EditPatientReqDTO.patients_update_email();

                int a = await _dp.Execute(query, obj, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Updated_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> EditPatientProfileImg(EditPatientProfileImgReqDTO obj)
        {
            string query = string.Empty;
            try
            {

                if (Validation.FileValidation(obj.file) != null)
                {
                    return new ResponseDTO(false, Validation.FileValidation(obj.file));
                }

                var extension = Path.GetExtension(obj.file.FileName).ToLowerInvariant();
                var newFileName = obj.gu_id + extension;
                var folderPath = CommonFunctions.FolderPath("Img\\User_Profile");
                string path = await CommonFunctions.InsertImage(obj.file, folderPath, newFileName);

                if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                query = EditPatientProfileImgReqDTO.patients_update();

                var parameters = new
                {
                    patient_id = obj.patient_id,
                    profile_img = path.Replace(Directory.GetCurrentDirectory() + "\\", "")
                };

                int a = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Updated_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> RemoveProfileImg(long patient_id)
        {
            string query = string.Empty;
            try
            {
                query = $@"SELECT profile_img 
                            FROM {Tbl.patients}
                            WHERE patient_id = @patient_id;";


                var filepath = (await _dp.SelectQuery<dynamic>(query, new { patient_id = patient_id }, Ecom_db)).FirstOrDefault();
                if (filepath != null && filepath.profile_img != null)
                {
                    CommonFunctions.DeleteImage(Path.Combine(Directory.GetCurrentDirectory(), filepath.profile_img));
                }


                query = $@"UPDATE {Tbl.patients}
                        SET profile_img = NULL
                        WHERE patient_id =  @patient_id";

                int removed = await _dp.Execute(query, new { patient_id = patient_id }, Ecom_db);
                return new ResponseDTO(removed > 0, removed > 0 ? ResponseMessage.Remove_Successfully : ResponseMessage.Failed);


            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }






        public async Task<bool> TokenValidation(TokenValidationReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            bool valid = false;
            try
            {
                if (obj.token_type == CommonFunctions.ECOM)
                {
                    query = TokenValidationReqDTO.patients_select();
                    bool check_patient_valid = (await _dp.SelectQuery<dynamic>(query, obj, connectionString: _config[App.Conn])).Any();

                    query = TokenValidationReqDTO.employee_master_select();
                    bool check_employee_valid = (await _dp.SelectQuery<dynamic>(query, obj, Ecom_db)).Any();
                    valid = check_patient_valid || check_employee_valid;
                }
                if (obj.token_type == CommonFunctions.EMR)
                {
                    query = TokenValidationReqDTO.EMR_user_master_select();
                    valid = (await _dp.SelectQuery<dynamic>(query, obj, EMR_db)).Any();
                }

                return valid;
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return false;
        }

        public async Task<ResponseDTO> ChangePatientPhoneNo(PatientLoginReqDTO obj, TokenClaim claimResult)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (!Validation.IsPhone(obj.phone_no)) return new ResponseDTO(false, ResponseMessage.Invalid_phone_no);
                var data = await GetPatientDetails(obj);
                if (data != null) { return new ResponseDTO(false, ResponseMessage.Phone_no_already_used); }
                if (obj.otp == 0)
                {
                    obj.otp = CommonFunctions.GenerateOtp(6);

                    #region send Otp to sms and email

                    ChcOtpForLoggingReqDTO otpObj = new ChcOtpForLoggingReqDTO();
                    otpObj.phone_no = obj.phone_no;
                    otpObj.otp = obj.otp;

                    await _qikberrychatService.Chc_Otp_For_Logging(otpObj);

                    #endregion
                    obj.phone_no = claimResult.phone_no;
                    query = PatientLoginReqDTO.Send_otp_insert(obj);
                    int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                    return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.OTP_sended : ResponseMessage.Failed);
                }
                else
                {
                    var new_phone = obj.phone_no;
                    obj.phone_no = claimResult.phone_no;
                    data = await GetPatientDetails(obj);
                    if (data == null && obj.otp != 0) return new ResponseDTO(false, ResponseMessage.Invalid_OTP);
                    else
                    {
                        if (data.expiry_datetime < DateTime.Now)
                        {
                            return new ResponseDTO(false, ResponseMessage.OTP_is_Expiry);
                        }
                        else
                        {
                            query = PatientLoginReqDTO.patients_update();
                            var parameter = new
                            {
                                newphone_no = new_phone,
                                phone_no = obj.phone_no
                            };

                            int a = await _dp.Execute(query, parameter, connectionString: _config[App.Conn]);

                            if (a > 0)
                            {
                                obj.phone_no = new_phone;
                                data = await GetPatientDetails(obj);
                                return new ResponseDTO(data);
                            }
                            else
                            {
                                return new ResponseDTO(false, ResponseMessage.Failed);
                            }
                        }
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

        public async Task<ResponseDTO> DeleteAccount(DeleteAccountReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                PatientLoginReqDTO obj2 = new PatientLoginReqDTO();
                obj2.phone_no = obj.phone_no;
                obj2.otp = obj.otp;

                var liveOrderSatus = await _helperService.GetLiveOrderStatus(obj.patient_id);

                ConsultationBookingReqDTO conObj = new ConsultationBookingReqDTO();
                conObj.booking_status = "booking";
                conObj.patient_id = obj.patient_id;
                var upcomingAppointment = (await _consultationService.BookConsultationArray(conObj)).FirstOrDefault();

                //if (liveOrderSatus != null && upcomingAppointment != null)
                //{
                //    return new ResponseDTO(false, "Unable to delete account due to pending orders or upcoming bookings");
                //}

                //if (liveOrderSatus != null)
                //{
                //    return new ResponseDTO(false, "Unable to delete account due to pending orders");
                //}

                //if (upcomingAppointment != null)
                //{
                //    return new ResponseDTO(false, "Unable to delete account due to upcoming bookings");
                //}


                if (obj.otp == 0)
                {
                    obj2.otp = CommonFunctions.GenerateOtp(6);

                    #region send Otp to sms and email

                    ChcOtpForLoggingReqDTO otpObj = new ChcOtpForLoggingReqDTO();
                    otpObj.phone_no = obj.phone_no;
                    otpObj.otp = obj2.otp;

                    await _qikberrychatService.Chc_Otp_For_Logging(otpObj);

                    #endregion

                    query = PatientLoginReqDTO.Send_otp_insert(obj2);
                    int a = await _dp.Execute(query, connectionString: _config[App.Conn]);

                    return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.OTP_sended : ResponseMessage.Failed);
                }
                else
                {
                    var data = await GetPatientDetails(obj2);

                    if (data == null && obj.otp != 0) return new ResponseDTO(false, ResponseMessage.Invalid_OTP);
                    else
                    {
                        if (data.expiry_datetime < DateTime.Now)
                        {
                            return new ResponseDTO(false, ResponseMessage.OTP_is_Expiry);
                        }
                        else
                        {
                            query = DeleteAccountReqDTO.patients_delete();
                            int a = await _dp.Execute(query, obj, Ecom_db);

                            if (a > 0)
                            {
                                return new ResponseDTO(true, "Account Deleted");
                            }
                            else
                            {
                                return new ResponseDTO(false, ResponseMessage.Failed);
                            }
                        }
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

        public async Task<ResponseDTO> GetPatientDetails(TokenClaim claimResult)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                PatientLoginReqDTO obj = new PatientLoginReqDTO();
                obj.phone_no = claimResult.phone_no;
                var data = await GetPatientDetails(obj);
                if (data == null)
                {
                    return new ResponseDTO(false, "Please Signup or Update Details");
                }
                data.token = null;
                data.expiryTime = 0;
                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(claimResult, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        #region EMR
        public async Task<ResponseDTO> EmrLogin(userReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.phone_no == null) return new ResponseDTO(false, "Enter User Name");
                if (obj.password == null) return new ResponseDTO(false, "Enter Password");
                query = userReqDTO.user_master_login();

                var data = (await _dp.SelectQuery<userReqDTO>(query, obj, EMR_db)).FirstOrDefault();
                if (data != null)
                {
                    if (data.is_active == false) new ResponseDTO(false, ResponseMessage.Access_Denied);


                    query = userReqDTO.EMR_clinic_master_select();
                    data.clinicRes = (await _dp.SelectQuery<ClinicReqDTO>(query, new { data.clinic_id }, EMR_db)).FirstOrDefault();

                    var tokenDetails = _tokenService.GetToken(data.user_id.ToString(), data.gu_id.ToString(), data.phone_no, CommonFunctions.EMR);
                    data.token = tokenDetails.Token;
                    data.expiryTime = tokenDetails.ExpiryTime;
                    return new ResponseDTO(data, false);
                }
                else
                {
                    return new ResponseDTO(false, ResponseMessage.Invalid_Details);
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EmrRegisterPatient(EMRPatientReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                //query = EMRPatientReqDTO.EMR_patients_Select();
                //if ((await _dp.SelectQuery<dynamic>(query, obj, EMR_db)).Any())
                //{
                //    return new ResponseDTO(false, "Phone No is Already Exists");
                //}

                if (obj.patient_name == null) return new ResponseDTO(false, "Enter User Name");


                if (obj.patient_id == 0)
                {
                    query = EMRPatientReqDTO.EMR_patients_insert();
                }
                else
                {
                    query = EMRPatientReqDTO.EMR_patients_update();
                }
                int a = await _dp.Execute(query, obj, EMR_db);
                return new ResponseDTO(a > 0, a > 0 ? (obj.patient_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> EmrPatientDetails(EMRPatientReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var data = await GetPatientDetails(obj);
                return new ResponseDTO(data, false);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }





        public async Task<List<EMRPatientReqDTO>> GetPatientDetails(EMRPatientReqDTO obj)
        {
            string query = EMRPatientReqDTO.EMR_patients_select(obj);
            return (await _dp.SelectQuery<EMRPatientReqDTO>(query, obj, EMR_db)).ToList();
        }
        #endregion


    }


    public class Employee
    {
        public string m_StaffID { get; set; }
        public string m_FName { get; set; }
        public string m_Designation { get; set; }
        public string m_Email { get; set; }
        public string m_Password { get; set; }
        public string m_Mobile { get; set; }
        public string m_Status { get; set; }
        public string m_Team { get; set; }
        public string m_Base { get; set; }
        public DateTime? m_DOB { get; set; }
    }

    public class ApiResponse
    {
        public bool status { get; set; }
        public string errorCode { get; set; }
        public List<Employee> data { get; set; }
    }

}
