using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IClinic_manager;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IToken;
using Microsoft.OpenApi.Writers;
using System.Runtime.InteropServices;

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

        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public ClinicService(IDapperSqlService dp, IConfiguration config, IQikberrychatService qikberrychatService, ITokenService tokenService, IHelperService helperService)
        {
            _dp = dp;
            _config = config;

            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _qikberrychatService = qikberrychatService;
            _tokenService = tokenService;
            _helperService = helperService;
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
                    query = ClinicReqDTO.clinic_master_insert();
                    obj.clinic_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    changed = 1;
                }
                else
                {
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
            string query = string.Empty;
            try
            {
                query = GetEmployeeListBaseOnRoleReqDTO.employee_master_select();
                var data = (await _dp.SelectQuery<GetEmployeeListBaseOnRoleResDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> DeliveryPersonLogin(DeliveryPersonLoginReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                if (!Validation.IsPhone(obj.phone_no) && !Validation.IsEmail(obj.phone_no)) return new ResponseDTO(false, ResponseMessage.Invalid_phone_no);

                DeliveryPersonLoginResDTO data = await GetEmployeeDetails(obj);
                if (data == null || data.emp_type_id != 4) return new ResponseDTO(false, ResponseMessage.Access_Denied);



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

                if (obj.order_status == "delivered")
                {
                    if (obj.verify_otp == null || obj.verify_otp == 0)
                    {
                        return new ResponseDTO(false, "Please Enter OTP");
                    }
                }

                if (obj.order_status == "hold" || (await _dp.SelectQuery<dynamic>(EndDeliveryReqDTO.orders_select(), obj, Ecom_db)).Any())
                {
                    query = EndDeliveryReqDTO.delivery_details_update(obj);
                    await _dp.Execute(query, obj, Ecom_db);
                    query = EndDeliveryReqDTO.orders_update(obj);
                    await _dp.Execute(query, obj, Ecom_db);
                    if (obj.order_status == "delivered")
                    {
                        var data = (await _dp.SelectQuery<OrderDetailsMessage>(OrderDetailsMessage.orders_select(), obj, Ecom_db)).FirstOrDefault();
                        ChcDeliveryConfirmationReqDTO cDC = new ChcDeliveryConfirmationReqDTO();
                        cDC.phone_no = data.phone_no;
                        cDC.patient_name = data.patient_name;
                        cDC.order_id = data.order_id.ToString();
                        cDC.delivery_address = data.house_no_and_name + " " + data.street_name + " " + data.area_name;
                        cDC.google_review_link = data.google_review_link;
                        await _qikberrychatService.Chc_Delivery_Confirmation(cDC);

                        Coins_Credit_DebitReqDTO ccdObj = new Coins_Credit_DebitReqDTO();
                        ccdObj.patient_id = data.patient_id;

                        ccdObj.credited_coins = data.net_payable / 100;

                        await _helperService.Coins_Credit_Debit(ccdObj);

                        return new ResponseDTO(true, "Thank You for Delivery");
                    }
                    else return new ResponseDTO(true, "Delivery Hold");
                }
                else
                {
                    return new ResponseDTO(false, "Please Enter Valid OTP");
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

                if (obj.commitment_items == null || obj.commitment_items.Count == 0) return new ResponseDTO(false, "Please add the Committed Product list");

                if (obj.commitment_id == null)
                {
                    query = Create_Commitment_RequestReqDTO.commitment_mast_insert();
                    obj.commitment_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    if (obj.commitment_id != null && (obj.commitment_items != null && obj.commitment_items.Count > 0))
                    {
                        foreach (var item in obj.commitment_items)
                        {
                            item.commitment_id = obj.commitment_id;
                            item.created_by = obj.created_by;
                            query = Create_Commitment_RequestReqDTO.commitment_items_insert();
                            await _dp.Execute(query, item, Ecom_db);
                        }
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

                    if (obj.commitment_status == "requested")
                    {
                        if (pastCommitment.commitment_status == obj.commitment_status)
                        {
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
                            return new ResponseDTO(false, "You cannot update the status to Requested, as it is already in a different status");
                        }
                    }
                    else if (obj.commitment_status == "approved")
                    {
                        if (pastCommitment.approved_datetime != null)
                        {
                            obj.approved_datetime = pastCommitment.approved_datetime;
                            obj.approved_by = pastCommitment.approved_by;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_approved_update();
                            await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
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
                            obj.approved_datetime = DateTime.Now;
                            obj.approved_by = obj.created_by;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_approved_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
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
                    }
                    else if (obj.commitment_status == "ordered")
                    {
                        if (pastCommitment.ordered_datetime != null)
                        {
                            obj.ordered_by = pastCommitment.created_by;
                            obj.ordered_datetime = pastCommitment.ordered_datetime;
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
                            obj.ordered_by = obj.created_by;
                            obj.ordered_datetime = DateTime.Now;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_ordered_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    item.commitment_id = obj.commitment_id;                                    
                                    item.expected_arrival_datetime = DateTime.Now;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_ordered_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                    }
                    else if (obj.commitment_status == "received")
                    {
                        if (pastCommitment.received_datetime != null)
                        {
                            obj.received_by = pastCommitment.created_by;
                            obj.received_datetime = pastCommitment.received_datetime;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_received_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    var pastarrivaldatetime = pastCommitment.commitment_items.FirstOrDefault(x => x.item_id == item.item_id)?.arrival_datetime;
                                    item.commitment_id = obj.commitment_id;
                                    item.arrival_datetime = pastarrivaldatetime == null? DateTime.Now:pastarrivaldatetime;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                        else
                        {
                            obj.received_by = obj.created_by;
                            obj.received_datetime = DateTime.Now;
                            query = Create_Commitment_RequestReqDTO.commitment_mast_received_update();
                            await _dp.Execute(query, obj, Ecom_db);
                            if (obj.commitment_items.Count > 0)
                            {
                                foreach (var item in obj.commitment_items)
                                {
                                    item.commitment_id = obj.commitment_id;
                                    item.arrival_datetime = DateTime.Now;
                                    query = Create_Commitment_RequestReqDTO.commitment_items_received_update();
                                    await _dp.Execute(query, item, Ecom_db);
                                }
                                return new ResponseDTO(true, "Request Updated");
                            }
                        }
                    }
                    else if (obj.commitment_status == "assigned")
                    {
                        if (pastCommitment.assigned_datetime != null)
                        {

                        }
                        else
                        {

                        }
                    }
                    else if (obj.commitment_status == "shipped")
                    {
                        if (pastCommitment.shipped_datetime != null)
                        {

                        }
                        else
                        {

                        }

                    }
                    else if (obj.commitment_status == "delivered")
                    {
                        if (pastCommitment.delivery_datetime != null)
                        {

                        }
                        else
                        {

                        }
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
                        if (pastCommitment.cancelled_datetime != null)
                        {

                        }
                        else
                        {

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






    }
}
