using chc_pharma_API.Common;
using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IToken;
using System.Globalization;

namespace chc_pharma_API.Service.Consultation_manager
{
    public class PhysiotheraphyService : IPhysiotheraphyService
    {

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        private readonly IQikberrychatService _qikberrychatService;
        private readonly IPaymentService _paymentService;
        private readonly IFirebaseNotificationService _firebaseService;
        private readonly IReminderService _reminderService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public PhysiotheraphyService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService, IQikberrychatService qikberrychatService, IPaymentService paymentService, IFirebaseNotificationService firebaseService, IReminderService reminderService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            _qikberrychatService = qikberrychatService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _paymentService = paymentService;
            _firebaseService = firebaseService;
            _reminderService = reminderService;
        }


        public async Task<ResponseDTO> AddUpdate_Physiotheraphy_specialty_type(AddUpdate_Physiotheraphy_specialty_typeReqDTO obj)
        {
            string query = string.Empty;
            ErrorMessage = string.Empty;
            try
            {

                if (obj == null)
                    return new ResponseDTO(false, "Invalid request");

                long specialtyId;

                if (string.IsNullOrWhiteSpace(obj.specialty_type))
                    return new ResponseDTO(false, "Specialty type is required");

                if (obj.home_fee <= 0 || obj.clinic_fee <= 0 || obj.online_fee <= 0 || obj.clinic_fee == null || obj.online_fee == null || obj.home_fee == null)
                    return new ResponseDTO(false, "All fees must be greater than 0");

                if (obj.physiotherapy_specialty_type_id == null || obj.physiotherapy_specialty_type_id == 0)
                {

                    obj.gu_id = Guid.NewGuid();

                    query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_type_mast_insert();
                    specialtyId = await _dp.ExecuteAndGetId(
                        query,
                        obj,
                        Ecom_db);

                    if (specialtyId <= 0)
                        return new ResponseDTO(false, ResponseMessage.Failed);

                    obj.physiotherapy_specialty_type_id = specialtyId;

                    ErrorMessage = ResponseMessage.Saved_Successfully;
                }
                else
                {
                    specialtyId = obj.physiotherapy_specialty_type_id.Value;

                    var guidList = await _dp.SelectQuery<Guid>(
                        AddUpdate_Physiotheraphy_specialty_typeReqDTO.physiotherapy_specialty_type_get_guid(),
                        new { physiotherapy_specialty_type_id = specialtyId },
                        Ecom_db);

                    if (!guidList.Any())
                        return new ResponseDTO(false, "GUID not found");

                    obj.gu_id = guidList.First();

                    query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_type_mast_update();

                    await _dp.Execute(query, obj, Ecom_db);
                    ErrorMessage = ResponseMessage.Updated_Successfully;
                }
                if (specialtyId > 0)
                {
                    var existingFee = await _dp.SelectQuery<int>(
                        $@"select count(1) from {Tbl.physiotherapy_specialty_type_trans} where physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id",
                        new { physiotherapy_specialty_type_id = specialtyId }, Ecom_db);
                    string feeQuery;

                    if (existingFee.FirstOrDefault() > 0)
                    {
                        feeQuery = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_type_trans_update();
                    }
                    else
                    {
                        feeQuery = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_type_trans_insert();
                    }
                    await _dp.Execute(feeQuery, new
                    {
                        physiotherapy_specialty_type_id = specialtyId,
                        home_fee = obj.home_fee,
                        clinic_fee = obj.clinic_fee,
                        online_fee = obj.online_fee
                    }, Ecom_db);
                }


                if (specialtyId > 0 && obj.img_name != null)
                {
                    var validationMsg = Validation.FileValidation(obj.img_name);
                    if (validationMsg != null)
                        return new ResponseDTO(false, validationMsg);

                    var oldPathList = await _dp.SelectQuery<string>(
                        AddUpdate_Physiotheraphy_specialty_typeReqDTO.physiotherapy_specialty_type_get_img(),
                        new { physiotherapy_specialty_type_id = specialtyId },
                        Ecom_db);

                    string oldImgPath = oldPathList?.FirstOrDefault();

                    var extension = Path.GetExtension(obj.img_name.FileName);
                    var fileName = $"{obj.gu_id}{extension}";
                    var folderPath = CommonFunctions.FolderPath("Img\\Physiotherapy\\SpecialityType");
                    Directory.CreateDirectory(folderPath);

                    string newPath = await CommonFunctions.InsertImage(obj.img_name, folderPath, fileName);

                    if (!string.IsNullOrEmpty(oldImgPath))
                    {
                        string oldFullPath = Path.Combine(Directory.GetCurrentDirectory(), oldImgPath);
                        CommonFunctions.DeleteImage(oldFullPath);
                    }

                    query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.physiotherapy_specialty_type_img_insert();
                    int rows = await _dp.Execute(
                        query,
                        new
                        {
                            physiotherapy_specialty_type_id = specialtyId,
                            File_path = newPath.Replace(Directory.GetCurrentDirectory() + "\\", "")
                        },
                        Ecom_db);

                    if (rows == 0)
                        return new ResponseDTO(false, "Image path not updated in DB");
                }

                return new ResponseDTO(true, ErrorMessage);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetPhysiotheraphySpecialityType(string specialty_type)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_mast_select();

                var data = (await _dp.SelectQuery<dynamic>(
                    query,
                    new { specialty_type },
                    Ecom_db
                )).ToList();

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> UpdatePhysiotherapySpecialtyTypePriority(UpdatePhysiotherapySpecialtyTypePriorityReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj?.items == null || obj.items.Count == 0)
                    return new ResponseDTO(false, "Invalid request");

                if (obj.items.Select(x => x.priority).Distinct().Count() != obj.items.Count)
                    return new ResponseDTO(false, "Priority duplicate not allowed");

                if (obj.items.Select(x => x.physiotherapy_specialty_type_id).Distinct().Count() != obj.items.Count)
                    return new ResponseDTO(false, "Duplicate specialty type id not allowed");

                query = UpdatePhysiotherapySpecialtyTypePriorityReqDTO.temp_priority_reset();
                string updateQuery = UpdatePhysiotherapySpecialtyTypePriorityReqDTO.priority_update();


                await _dp.Execute(query, null, Ecom_db);

                foreach (var item in obj.items)
                {
                    await _dp.Execute(updateQuery, new
                    {
                        physiotherapy_specialty_type_id = item.physiotherapy_specialty_type_id,
                        priority = item.priority,
                        created_by = obj.created_by
                    }, Ecom_db);
                }

                return new ResponseDTO(true, "Priority updated successfully");
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetPhysiotheraphySpecialityType_SP(GetPhysiotheraphySpecialityType_SPReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetPhysiotheraphySpecialityType_SPReqDTO.physiotherapy_specialty_type_select(obj);

                var (totalCount, data) = await _dp.SelectQueryWithCount<long, dynamic>(query, obj, Ecom_db);

                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };

                //var data = (await _dp.SelectQuery<dynamic>(query,obj,Ecom_db)).ToList();
                return new ResponseDTO(response);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        //Master GetAvailableDoctorPhysiotheraphyList
        public async Task<ResponseDTO> GetAvailableDoctorPhysiotheraphyList(GetAvailableDoctorPhysiotheraphyReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetAvailableDoctorPhysiotheraphyReqDTO.physiotherapy_doctors_specialty_type_select();
                var data = (await _dp.SelectQuery<GetAvailableDoctorPhysiotheraphyResDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        //public async Task<ResponseDTO> GetDoctorPhysiotheraphyCurrentAvailableList(GetDoctorPhysiotheraphyCurrentAvailableListReqDTO obj)
        //{


        //}

        //public async Task<ResponseDTO> UpdatePhysiotheraphyAvailableTime(UpdatePhysiotheraphyAvailableTimeReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {
        //        if (obj.available_id == null)
        //        {
        //            query = UpdateDoctorAvailableTimeReqDTO.doctor_available_select();
        //            obj.available_id = (await _dp.SelectQuery<long>(query, obj, Ecom_db)).FirstOrDefault();


        //            if (obj.available_id == 0)
        //            {
        //                query = UpdateDoctorAvailableTimeReqDTO.doctor_available_insert();
        //                obj.available_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
        //            }
        //            else
        //            {
        //                await _dp.Execute(UpdateDoctorAvailableTimeReqDTO.doctor_available_update(), obj, Ecom_db);
        //            }

        //            if (obj.available_id != null)
        //            {
        //                query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_update();
        //                int changed = await _dp.Execute(query, obj, Ecom_db);
        //                if (changed == 0)
        //                {
        //                    query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_insert();
        //                    await _dp.Execute(query, obj, Ecom_db);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            //try to revoke the slot today and tommarrow
        //            if (obj.is_active == false)
        //            {
        //                query = UpdateDoctorAvailableTimeReqDTO.days_select();

        //                obj.day_type = (await _dp.SelectQuery<string>(query, obj, Ecom_db)).FirstOrDefault();
        //                if (obj.day_type != null)
        //                {
        //                    if (DateTime.Now.ToString("ddd") == obj.day_type)
        //                    {
        //                        obj.booking_datetime = DateTime.Now;
        //                    }
        //                    else if (DateTime.Today.AddDays(1).ToString("ddd") == obj.day_type)
        //                    {
        //                        obj.booking_datetime = DateTime.Today.AddDays(1);
        //                    }

        //                    if (obj.booking_datetime != null)
        //                    {
        //                        query = UpdateDoctorAvailableTimeReqDTO.consultation_bookings_select();
        //                        int consult_type_id = (await _dp.SelectQuery<int>(query, obj, Ecom_db)).FirstOrDefault();
        //                        if (consult_type_id != 0)
        //                        {
        //                            if (consult_type_id == 1)
        //                            {
        //                                return new ResponseDTO(false, "You have an online appointment, so this slot cannot be revoked.");
        //                            }
        //                            else if (consult_type_id == 2)
        //                            {
        //                                return new ResponseDTO(false, "You have a clinic appointment, so this slot cannot be revoked.");
        //                            }
        //                            else
        //                            {
        //                                return new ResponseDTO(false, "You have an appointment, so this slot cannot be revoked.");
        //                            }
        //                        }
        //                    }
        //                }
        //            }

        //            query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_update();
        //            int changed = await _dp.Execute(query, obj, Ecom_db);
        //            if (changed == 0)
        //            {
        //                query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_insert();
        //                await _dp.Execute(query, obj, Ecom_db);
        //            }
        //        }



        //        // Update and assign the clinic

        //        query = $@"SELECT clinic_id 
        //                    FROM {Tbl.doctor_available} as a
        //                    LEFT JOIN {Tbl.doctor_day_time} as b
        //                    ON a.available_id = b.available_id AND b.is_active = 1
        //                    WHERE a.doctors_id = @doctors_id
        //                    and a.consult_type_id = 2
        //                    and a.is_active = 1
        //                    GROUP BY clinic_id;";

        //        var data = (await _dp.SelectQuery<long?>(query, new { doctors_id = obj.doctors_id }, Ecom_db)).ToList();

        //        if (data != null && data.Count > 0)
        //        {
        //            query = $@"DELETE {Tbl.clinic_doctor}
        //                        WHERE doctors_id = @doctors_id 
        //                        AND clinic_id NOT IN (SELECT value FROM STRING_SPLIT(@clinic_id, ','));";

        //            var clinic_id = string.Join(",", data);
        //            await _dp.Execute(query, new { doctors_id = obj.doctors_id, clinic_id = clinic_id }, Ecom_db);

        //            foreach (var item_clinic_id in data)
        //            {
        //                if (item_clinic_id == null) continue;

        //                obj.clinic_id = item_clinic_id;
        //                query = $@"UPDATE {Tbl.clinic_doctor}
        //                            SET is_active = 1
        //                            WHERE doctors_id = @doctors_id
        //                            AND clinic_id = @clinic_id;";
        //                int updated = await _dp.Execute(query, obj, Ecom_db);
        //                if (updated == 0)
        //                {
        //                    query = $@"INSERT INTO {Tbl.clinic_doctor}
        //                            (clinic_id, doctors_id)
        //                            VALUES(@clinic_id, @doctors_id)";
        //                    await _dp.Execute(query, obj, Ecom_db);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            query = $@"DELETE tbl_clinic_doctor
        //                        WHERE doctors_id = @doctors_id;";

        //            await _dp.Execute(query, new { doctors_id = obj.doctors_id }, Ecom_db);
        //        }





        //        return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }
        //    return new ResponseDTO(false, ErrorMessage);
        //}



        public async Task<ResponseDTO> PhysiotheraphyBookConsultation(PhysiotheraphyBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                DeviceNotificationRequest notify = new DeviceNotificationRequest();
                int changed = 0;

                if (obj.physiotheraphy_bookings_id == 0)
                {
                    query = PhysiotheraphyBookingReqDTO.physiotheraphy_bookings_insert();
                    obj.physiotheraphy_bookings_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    changed = obj.physiotheraphy_bookings_id > 0 ? 1 : 0;
                }
                else
                {
                    query = PhysiotheraphyBookingReqDTO.physiotheraphy_bookings_update();
                    changed = await _dp.Execute(query, obj, Ecom_db);
                }

                if (obj.transaction_id != null && obj.transaction_id != "")
                {
                    var data = await _paymentService.GetPaymentDetailsFromRazorpay(obj.transaction_id);
                    obj.payment_method = data?.Method;

                    PaymentReqDTO paymentReqDTO = new PaymentReqDTO();
                    paymentReqDTO.physiotheraphy_bookings_id = obj.physiotheraphy_bookings_id;
                    paymentReqDTO.doctors_id = obj.doctors_id;
                    paymentReqDTO.patient_id = obj.patient_id;
                    paymentReqDTO.payment_method = obj.payment_method;
                    paymentReqDTO.payment_datetime = obj.payment_datetime;
                    paymentReqDTO.payment_status = obj.payment_status;
                    paymentReqDTO.transaction_id = obj.transaction_id;
                    paymentReqDTO.amount = obj.amount;

                    await _paymentService.UpdatePayment(paymentReqDTO);
                }


                var t = Task.Run(async delegate
                {
                    query = PhysiotheraphyAppointmentBookingResDTO.Physiotheraphy_appointmentBooking_trigger_message();
                    var res = (await _dp.SelectQuery<PhysiotheraphyAppointmentBookingResDTO>(query, new { physiotheraphy_bookings_id = obj.physiotheraphy_bookings_id }, Ecom_db)).FirstOrDefault();
                    if (res != null)
                    {
                        await Task.Delay(1000);

                        if (obj.physiotheraphy_consult_type_id == 3) //Home
                        {
                            #region Patient

                            if (res.phone_no != null && res.phone_no != "")
                            {
                                ChcOnlineAppointmentsPatientReqDTO oap = new ChcOnlineAppointmentsPatientReqDTO();
                                oap.phone_no = res.phone_no;
                                oap.patient_name = res.patient_name;
                                oap.specility_type = res.specialty_type;
                                oap.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                oap.booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                await _qikberrychatService.Chc_Online_Appointments_Patient(oap);

                                if (res.patient_gu_id != null)
                                {
                                    notify.Title = "📅 Appointment Booked - See You Soon!";
                                    notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Online appointment is confirmed for {oap.booking_date} at {oap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
                                    notify.appName = AppName.pharmacyApp;
                                    notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Date", oap.booking_date },
                                                        { "Booking Time", oap.booking_time },
                                                        { "Specility Type", res.specialty_type }
                                                    };
                                    notify.DeviceToken = res.patient_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }
                            }


                            #endregion

                            #region Doctor
                            if (res.doctor_phone_no != null && res.doctor_phone_no != "")
                            {

                                ChcOnlineAppointmentsDoctorReqDTO oad = new ChcOnlineAppointmentsDoctorReqDTO();

                                oad.phone_no = res.doctor_phone_no;
                                oad.doctor_name = res.doctor_name;
                                oad.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                oad.booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                oad.app_link = AppName.doctor_app_link_android;

                                await _qikberrychatService.Chc_Online_Appointments_Doctor(oad);

                                if (res.doc_gu_id != null)
                                {
                                    notify.Title = "🩺 New Appointment";
                                    notify.Body = $"🩺 Vanakkam, Doctor! New Online patient appointment: {oad.booking_date} at {oad.booking_time} 📅. Details available in your CHC Doctors App 📱";
                                    notify.appName = AppName.doctorApp;
                                    notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Date", oad.booking_date },
                                                        { "Booking Time", oad.booking_time },
                                                        { "Specility Type", res.specialty_type },
                                                        { "Mode", "Online" },
                                                        { "Patient Name", res.patient_name }
                                                    };
                                    notify.DeviceToken = res.doc_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }

                            }

                            #endregion


                            #region Push Notification



                            #endregion

                        }
                        else //clinic
                        {
                            #region Patient
                            if (res.phone_no != null && res.phone_no != "")
                            {
                                ChcOnlineAppointmentsPatientReqDTO cap = new ChcOnlineAppointmentsPatientReqDTO();
                                cap.phone_no = res.phone_no;
                                cap.patient_name = res.patient_name;
                                cap.specility_type = res.specialty_type;
                                cap.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                cap.booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                cap.google_location = res.direction_link;

                                await _qikberrychatService.Chc_Clinic_Appointments_Patient(cap);

                                if (res.patient_gu_id != null)
                                {
                                    notify.Title = "📅 Appointment Booked - See You Soon!";
                                    notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Clinic appointment is confirmed for {cap.booking_date} at {cap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
                                    notify.appName = AppName.pharmacyApp;
                                    notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Date", cap.booking_date },
                                                        { "Booking Time", cap.booking_time },
                                                        { "Specility Type", res.specialty_type },
                                                        { "Mode", "Clinic" },
                                                        { "Clinic Location", res.direction_link }
                                                    };
                                    notify.DeviceToken = res.patient_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }
                            }
                            #endregion

                            #region Doctor
                            if (res.doctor_phone_no != null && res.doctor_phone_no != "")
                            {
                                ChcClinicAppointmentsDoctorReqDTO cad = new ChcClinicAppointmentsDoctorReqDTO();
                                cad.phone_no = res.doctor_phone_no;
                                cad.doctor_name = res.doctor_name;
                                cad.patient_first_name = res.patient_name;
                                cad.patient_last_name = "";
                                cad.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                cad.booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                cad.app_link = AppName.doctor_app_link_android;
                                cad.direction_link = res.direction_link;

                                await _qikberrychatService.Chc_Clinic_Appointments_Doctor(cad);

                                if (res.doc_gu_id != null)
                                {
                                    notify.Title = "🩺 New Appointment";
                                    notify.Body = $"🩺 Vanakkam, Doctor! New Clinic patient appointment: {cad.booking_date} at {cad.booking_time} 📅. Details available in your CHC Doctors App 📱";
                                    notify.appName = AppName.doctorApp;
                                    notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Date", cad.booking_date },
                                                        { "Booking Time", cad.booking_time },
                                                        { "Specility Type", res.specialty_type },
                                                        { "Mode", "Clinic" },
                                                        { "Patient Name", res.patient_name },
                                                        { "Clinic Location", res.direction_link }
                                                    };
                                    notify.DeviceToken = res.doc_gu_id.ToString();
                                    await _firebaseService.SendToDevice(notify);
                                }
                            }
                            #endregion

                        }

                        if (obj.transaction_id != null && obj.transaction_id != "")
                        {
                            #region Payment received message
                            if (res.phone_no != null && res.phone_no != "")
                            {
                                Chc_Payment_ConfirmReqDTO pc = new Chc_Payment_ConfirmReqDTO();
                                pc.phone_no = res.phone_no;
                                pc.patient_name = res.patient_name;
                                pc.amount = obj.amount.ToString();
                                pc.payment_type = obj.payment_method;

                                await _qikberrychatService.Chc_Payment_Confirm(pc);
                            }
                            #endregion
                        }
                    }

                });


                return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.Booked : ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> PhysiotheraphyBookConsultationV2(PhysiotheraphyBookingReqDTOV2 obj)
        {
            ErrorMessage = string.Empty;
            string qury = string.Empty;
            try
            {
                if (obj == null) return new ResponseDTO(false, "Invalid request.");
                if (string.IsNullOrEmpty(obj.order_from))
                {
                    obj.order_from = "web";
                }
                DeviceNotificationRequest notify = new DeviceNotificationRequest();
                int changed = 0;

                if (obj.physiotheraphy_consult_type_id != 3 && obj.physiotheraphy_consult_type_id != 4 && obj.physiotheraphy_consult_type_id != 5)
                    return new ResponseDTO(false, "consult_type_id must be 3 (Home) or 4 (Physio Clinic) or 5 (Physio_online).");

                if (obj.physiotheraphy_consult_type_id == 3)
                {
                    obj.clinic_id = null;

                    if (!obj.address_id.HasValue || obj.address_id <= 0)
                        return new ResponseDTO(false, "address_id is required for Home visit.");
                }

                else if (obj.physiotheraphy_consult_type_id == 4)
                {
                    obj.address_id = null;

                    if (!obj.clinic_id.HasValue || obj.clinic_id <= 0)
                        return new ResponseDTO(false, "clinic_id is required for Physio Clinic.");
                }

                else if (obj.physiotheraphy_consult_type_id == 5)
                {
                    obj.clinic_id = null;
                    obj.address_id = null;

                    if (!obj.booking_datetime.HasValue)
                        return new ResponseDTO(false, "Online Booking Date Is Required");
                }

                if (obj.physiotherapy_specialty_type_id == 0) return new ResponseDTO(false, "physiotherapy_specialty_type_id is required ");


                if (obj.physiotheraphy_consult_type_id == 3)
                {
                    obj.clinic_id = null;
                }
                else if (obj.physiotheraphy_consult_type_id == 5)
                {
                    obj.clinic_id = null;
                    obj.address_id = null;
                }


                if (obj.physiotheraphy_bookings_id == null || obj.physiotheraphy_bookings_id == 0)
                {
                    if (CommonFunctions.DataOnLive())
                    {
                        obj.doctors_id = 14;
                        qury = PhysiotheraphyBookingReqDTOV2.physio_booking_insert();
                        obj.physiotheraphy_bookings_id = await _dp.ExecuteAndGetId(qury, obj, Ecom_db);
                        changed = obj.physiotheraphy_bookings_id > 0 ? 1 : 0;
                    }
                    else
                    {
                        obj.doctors_id = 1;
                        qury = PhysiotheraphyBookingReqDTOV2.physio_booking_insert();
                        obj.physiotheraphy_bookings_id = await _dp.ExecuteAndGetId(qury, obj, Ecom_db);
                        changed = obj.physiotheraphy_bookings_id > 0 ? 1 : 0;
                    }


                }
                else
                {
                    qury = PhysiotheraphyBookingReqDTOV2.physio_booking_update();
                    changed = await _dp.Execute(qury, obj, Ecom_db);

                }
                if (!string.IsNullOrEmpty(obj.transaction_id))
                {
                    var paymentData = await _paymentService.GetPaymentDetailsFromRazorpay(obj.transaction_id);
                    obj.payment_method = paymentData.Method;

                    PaymentReqDTO paymentReqDTO = new PaymentReqDTO
                    {
                        physiotheraphy_bookings_id = obj.physiotheraphy_bookings_id,
                        patient_id = obj.patient_id,
                        payment_method = paymentData.Method,
                        payment_datetime = obj.payment_datetime,
                        payment_status = obj.booking_payment_status,
                        transaction_id = obj.transaction_id,
                        amount = obj.amount,

                    };

                    await _paymentService.UpdatePayment(paymentReqDTO);
                }

                var snapshot = new
                {
                    obj.physiotheraphy_consult_type_id,
                    obj.physiotheraphy_bookings_id,
                    obj.transaction_id,
                    obj.amount,
                    obj.payment_method
                };

                _ = Task.Run(async () =>
                {
                    try
                    {
                        string bgQuery = PhysiotheraphyBookingResDTOV2.physio_booking_trigger_message();

                        var res = (await _dp.SelectQuery<PhysiotheraphyBookingResDTOV2>(bgQuery, new { physiotheraphy_bookings_id = snapshot.physiotheraphy_bookings_id }, Ecom_db)).FirstOrDefault();

                        if (res == null) return;

                        if (res != null)
                        {
                            await Task.Delay(1000);

                            if (obj.physiotheraphy_consult_type_id == 3) //home
                            {
                                #region patient

                                if (res.patient_phone_no != null && res.patient_phone_no != "")
                                {
                                    ChcHomeVisitAppointmentsPatientReqDTO oap = new ChcHomeVisitAppointmentsPatientReqDTO();
                                    oap.phone_no = res.patient_phone_no;
                                    oap.patient_name = res.patient_name;
                                    oap.specility_type = res.specialty_type;
                                    oap.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                    oap.booking_time = DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture);

                                    await _qikberrychatService.Chc_HomeVisit_Appointments_Patient(oap);

                                    //if (res.patient_gu_id != null)
                                    //{
                                    //    notify.Title = "📅 Appointment Booked - See You Soon!";
                                    //    notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Physiotherapy appointment is confirmed for {oap.booking_date} at {oap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
                                    //    notify.appName = AppName.pharmacyApp;
                                    //    notify.Data = new Dictionary<string, string>
                                    //                {
                                    //                    { "Booking Date", oap.booking_date },
                                    //                    { "Booking Time", oap.booking_time },
                                    //                    { "Specility Type", res.specialty_type },
                                    //                    { "Mode", "Home" },
                                    //                };
                                    //    notify.DeviceToken = res.patient_gu_id.ToString();
                                    //    await _firebaseService.SendToDevice(notify);
                                    //}
                                }
                                #endregion


                                #region Clinic

                                //if (res.consult_type_id == 3)
                                //{
                                //    var hac = new ChcPhysioClinicApoinmentReqDTO();
                                //    hac.clinic_id = res.clinic_id.Value;
                                //    hac.wp_number = res.clinic_phone_no;
                                //    hac.clinic_area_name = res.clinic_area_name;
                                //    hac.patient_name = res.patient_name;
                                //    hac.patient_number = res.patient_phone_no;
                                //    hac.doctor_name = res.doctor_name;
                                //    hac.specialty_type = res.specialty_type;
                                //    hac.consult_type = res.consult_type;
                                //    hac.booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                                //    hac.booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture));
                                //    await _qikberrychatService.Chc_Physio_Clinic_Appointments(hac);
                                //}
                                #endregion


                                #region Doctor

                                if (!string.IsNullOrEmpty(res.doctor_phone_no))
                                {
                                    var had = new ChcPhysioHomeAppoinmentDoctorDTO
                                    {
                                        phone_no = res.doctor_phone_no,
                                        doctor_name = res.doctor_name,
                                        patient_name = res.patient_name,
                                        house_no_and_name = res.house_no_and_name,
                                        street_name = res.street_name,
                                        area_name = res.area_name,
                                        city = res.city,
                                        postal_code = res.postal_code,
                                        booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                        booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                        app_link = AppName.doctor_app_link_android,
                                    };
                                    await _qikberrychatService.Chc_Physio_Home_Appoinment_Doctor(had);

                                    if (res.doctor_gu_id != null)
                                    {
                                        await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                        {
                                            Title = "🩺 New Appointment",
                                            Body = $"🩺 Vanakkam, Doctor! New Home Visit appointment: {had.booking_date} at {had.booking_time} 📅. Details available in your CHC Doctors App 📱",
                                            appName = AppName.doctorApp,
                                            DeviceToken = res.doctor_gu_id.ToString(),
                                            Data = new Dictionary<string, string>
                                            {
                                                { "Booking Date",    had.booking_date?.ToString("dd-MM-yyyy") },
                                                { "Booking Time",    had.booking_time?.ToString("hh:mm tt") },
                                                { "Specility Type",  res.specialty_type },
                                                { "Mode",            "Home" },
                                                { "Patient Name",    res.patient_name }

                                            }
                                        });
                                    }
                                    //anand sms
                                    if (CommonFunctions.DataOnLive() == true)
                                    {
                                        var cad1 = new ChcPhysioCliniAppoinmentDoctorReqDTO
                                        {
                                            phone_no = "8810295169",
                                            doctor_name = res.doctor_name,
                                            patient_name = res.patient_name,
                                            area_name = res.clinic_area_name,
                                            booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                            booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                            app_link = AppName.doctor_app_link_android,
                                            direction_link = res.direction_link,
                                        };
                                        await _qikberrychatService.Chc_Physio_Clinic_Appointments_Doctor(cad1);
                                    }
                                    else
                                    {
                                        var cad2 = new ChcPhysioCliniAppoinmentDoctorReqDTO
                                        {
                                            phone_no = "6385234932",
                                            doctor_name = res.doctor_name,
                                            patient_name = res.patient_name,
                                            area_name = res.clinic_area_name,
                                            booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                            booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                            app_link = AppName.doctor_app_link_android,
                                            direction_link = res.direction_link,
                                        };
                                        await _qikberrychatService.Chc_Physio_Clinic_Appointments_Doctor(cad2);
                                    }

                                }

                                #endregion
                            }
                            else if (obj.physiotheraphy_consult_type_id == 4) //clinic
                            {
                                #region Patient
                                if (res.patient_phone_no != null && res.patient_phone_no != "")
                                {
                                    ChcOnlineAppointmentsPatientReqDTO cap = new ChcOnlineAppointmentsPatientReqDTO();
                                    cap.phone_no = res.patient_phone_no;
                                    cap.patient_name = res.patient_name;
                                    cap.specility_type = res.specialty_type;
                                    cap.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                    cap.booking_time = DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                    cap.google_location = res.direction_link;

                                    await _qikberrychatService.Chc_Clinic_Appointments_Patient(cap);

                                    //if (res.patient_gu_id != null)
                                    //{
                                    //    notify.Title = "📅 Appointment Booked - See You Soon!";
                                    //    notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Clinic appointment is confirmed for {cap.booking_date} at {cap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
                                    //    notify.appName = AppName.pharmacyApp;
                                    //    notify.Data = new Dictionary<string, string>
                                    //                {
                                    //                    { "Booking Date", cap.booking_date },
                                    //                    { "Booking Time", cap.booking_time },
                                    //                    { "Specility Type", res.specialty_type },
                                    //                    { "Mode", "Clinic" },
                                    //                    { "Clinic Location", res.direction_link }
                                    //                };
                                    //    notify.DeviceToken = res.patient_gu_id.ToString();
                                    //    await _firebaseService.SendToDevice(notify);
                                    //}
                                }
                                #endregion

                                #region Clinic
                                if (res.clinic_id != 0)
                                {
                                    var cac = new ChcPhysioClinicApoinmentReqDTO();
                                    cac.clinic_id = res.clinic_id.Value;
                                    cac.wp_number = res.clinic_phone_no;
                                    cac.clinic_area_name = res.clinic_area_name;
                                    cac.patient_name = res.patient_name;
                                    cac.patient_number = res.patient_phone_no;
                                    cac.doctor_name = res.doctor_name;
                                    cac.specialty_type = res.specialty_type;
                                    cac.consult_type = res.consult_type;
                                    cac.booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                                    cac.booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture));

                                    await _qikberrychatService.Chc_Physio_Clinic_Appointments(cac);
                                }
                                #endregion

                                #region Doctor 

                                if (!string.IsNullOrEmpty(res.doctor_phone_no))
                                {
                                    var cad = new ChcPhysioCliniAppoinmentDoctorReqDTO
                                    {
                                        phone_no = res.doctor_phone_no,
                                        doctor_name = res.doctor_name,
                                        patient_name = res.patient_name,
                                        area_name = res.clinic_area_name,
                                        booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                        booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                        app_link = AppName.doctor_app_link_android,
                                        direction_link = res.direction_link,
                                    };
                                    await _qikberrychatService.Chc_Physio_Clinic_Appointments_Doctor(cad);

                                    if (res.doctor_gu_id != null)
                                    {
                                        await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                        {
                                            Title = "🩺 New Appointment",
                                            Body = $"🩺 Vanakkam, Doctor! New Clinic patient appointment: {cad.booking_date} at {cad.booking_time} 📅. Details available in your CHC Doctors App 📱",
                                            appName = AppName.doctorApp,
                                            DeviceToken = res.doctor_gu_id.ToString(),
                                            Data = new Dictionary<string, string>
                                            {
                                                { "Booking Date",    cad.booking_date?.ToString("dd-MM-yyyy") },
                                                { "Booking Time",    cad.booking_time?.ToString("hh:mm tt") },
                                                { "Specility Type",  res.specialty_type },
                                                { "Mode",            "Clinic" },
                                                { "Patient Name",    res.patient_name },
                                                { "Clinic Location", res.direction_link },
                                                { "Clinic Location", res.area_name },
                                            }
                                        });
                                    }
                                    //anand sms
                                    if (CommonFunctions.DataOnLive() == true)
                                    {
                                        var cad1 = new ChcPhysioCliniAppoinmentDoctorReqDTO
                                        {
                                            phone_no = "8810295169",
                                            doctor_name = res.doctor_name,
                                            patient_name = res.patient_name,
                                            area_name = res.clinic_area_name,
                                            booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                            booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                            app_link = AppName.doctor_app_link_android,
                                            direction_link = res.direction_link,
                                        };
                                        await _qikberrychatService.Chc_Physio_Clinic_Appointments_Doctor(cad1);
                                    }
                                    else
                                    {
                                        var cad2 = new ChcPhysioCliniAppoinmentDoctorReqDTO
                                        {
                                            phone_no = "6385234932",
                                            doctor_name = res.doctor_name,
                                            patient_name = res.patient_name,
                                            area_name = res.clinic_area_name,
                                            booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                            booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                            app_link = AppName.doctor_app_link_android,
                                            direction_link = res.direction_link,
                                        };
                                        await _qikberrychatService.Chc_Physio_Clinic_Appointments_Doctor(cad2);
                                    }

                                }


                                #endregion
                            }
                            else if (obj.physiotheraphy_consult_type_id == 5) //online
                            {
                                #region Patient 
                                if (res.patient_phone_no != null && res.patient_phone_no != "")
                                {
                                    ChcOnlineAppointmentsPatientReqDTO phy_online = new ChcOnlineAppointmentsPatientReqDTO();
                                    phy_online.phone_no = res.patient_phone_no;
                                    phy_online.patient_name = res.patient_name;
                                    phy_online.specility_type = res.specialty_type;
                                    phy_online.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                    phy_online.booking_time = DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                    //phy_online.google_location = res.direction_link;

                                    await _qikberrychatService.Chc_Online_Appointments_Patient(phy_online);

                                    //if (res.patient_gu_id != null)
                                    //{
                                    //    notify.Title = "📅 Appointment Booked - See You Soon!";
                                    //    notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Online appointment is confirmed for {phy_online.booking_date} at {phy_online.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
                                    //    notify.appName = AppName.pharmacyApp;
                                    //    notify.Data = new Dictionary<string, string>
                                    //    {
                                    //        { "Booking Date", phy_online.booking_date },
                                    //        { "Booking Time", phy_online.booking_time },
                                    //        { "Specility Type", res.specialty_type },
                                    //        { "Mode", "Online" }
                                    //        //{ "Clinic Location", res.direction_link }
                                    //    };
                                    //    notify.DeviceToken = res.patient_gu_id.ToString();
                                    //    await _firebaseService.SendToDevice(notify);
                                    //}
                                }
                                #endregion

                                #region Clinic
                                //if (res.clinic_id == 5)
                                //{
                                //    var cac = new ChcPhysioClinicApoinmentReqDTO();
                                //    cac.clinic_id = res.clinic_id.Value;
                                //    cac.wp_number = res.clinic_phone_no;
                                //    cac.clinic_area_name = res.clinic_area_name;
                                //    cac.patient_name = res.patient_name;
                                //    cac.patient_number = res.patient_phone_no;
                                //    cac.doctor_name = res.doctor_name;
                                //    cac.specialty_type = res.specialty_type;
                                //    cac.consult_type = res.consult_type;
                                //    cac.booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                                //    cac.booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture));

                                //    await _qikberrychatService.Chc_Physio_Clinic_Appointments(cac);
                                //}
                                #endregion


                                #region Doctor


                                if (!string.IsNullOrEmpty(res.doctor_phone_no))
                                {
                                    var oad = new ChcPhysioCliniAppoinmentDoctorReqDTO
                                    {
                                        phone_no = res.doctor_phone_no,
                                        doctor_name = res.doctor_name,
                                        patient_name = res.patient_name,
                                        booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                        booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                        app_link = AppName.doctor_app_link_android,
                                    };

                                    await _qikberrychatService.Chc_Physio_Online_Appointments_Doctor(oad);

                                    if (res.doctor_gu_id != null)
                                    {
                                        await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                        {
                                            Title = "🩺 New Appointment",
                                            Body = $"🩺 Vanakkam, Doctor! New Online patient appointment: {oad.booking_date} at {oad.booking_time} 📅. Details available in your CHC Doctors App 📱",
                                            appName = AppName.doctorApp,
                                            DeviceToken = res.doctor_gu_id.ToString(),
                                            Data = new Dictionary<string, string>
                                            {
                                               { "Booking Date",    oad.booking_date?.ToString("dd-MM-yyyy") },
                                                { "Booking Time",    oad.booking_time?.ToString("hh:mm tt") },
                                                { "Specility Type",  res.specialty_type },
                                                { "Mode",            "Online" },
                                                { "Patient Name",    res.patient_name }
                                            }
                                        });
                                    }
                                    //anand sms
                                    if (CommonFunctions.DataOnLive() == true)
                                    {
                                        var cad1 = new ChcPhysioCliniAppoinmentDoctorReqDTO
                                        {
                                            phone_no = "8810295169",
                                            doctor_name = res.doctor_name,
                                            patient_name = res.patient_name,
                                            area_name = res.clinic_area_name,
                                            booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                            booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                            app_link = AppName.doctor_app_link_android,
                                            direction_link = res.direction_link,
                                        };
                                        await _qikberrychatService.Chc_Physio_Clinic_Appointments_Doctor(cad1);
                                    }
                                    else
                                    {
                                        var cad2 = new ChcPhysioCliniAppoinmentDoctorReqDTO
                                        {
                                            phone_no = "6385234932",
                                            doctor_name = res.doctor_name,
                                            patient_name = res.patient_name,
                                            area_name = res.clinic_area_name,
                                            booking_date = Convert.ToDateTime(res.booking_datetime?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)),
                                            booking_time = Convert.ToDateTime(DateTime.Today.Add(res.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)),
                                            app_link = AppName.doctor_app_link_android,
                                            direction_link = res.direction_link,
                                        };
                                        await _qikberrychatService.Chc_Physio_Clinic_Appointments_Doctor(cad2);
                                    }

                                }
                                #endregion
                            }
                        }
                        if (obj.transaction_id != null && obj.transaction_id != "")
                        {
                            #region Payment received message
                            if (res.patient_phone_no != null && res.patient_phone_no != "")
                            {
                                Chc_Payment_ConfirmReqDTO pc = new Chc_Payment_ConfirmReqDTO();
                                pc.phone_no = res.patient_phone_no;
                                pc.patient_name = res.patient_name;
                                pc.amount = obj.amount.ToString();
                                pc.payment_type = obj.payment_method;

                                await _qikberrychatService.Chc_Payment_Confirm(pc);
                            }
                            #endregion
                        }

                    }
                    catch (Exception ex)
                    {
                        CommonFunctions.ILoging(obj, ex.ToString());
                        ErrorMessage = ResponseMessage.Please_Try_Again;
                    }


                });
                return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.Booked : ResponseMessage.Failed);


            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Physiotherapy_Reminding_Schedular()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var req = new ReminderSchedulerResDTO();

                query = ReminderSchedulerResDTO.physiotherapy_bookings_select();

                var data = (await _dp.SelectQuery<ReminderSchedulerResDTO>(query, req, Ecom_db)).ToList();

                return await _reminderService.ProcessReminder(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ex.Message.ToString();
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> BookingDetailesMaster(BookingDetailesMasterReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = BookingDetailesMasterReqDTO.bookingDetailsMasterSelect(obj);
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, BookingDetailesMasterReqDTO>(query, obj, Ecom_db);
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

        public async Task<ResponseDTO> GetBookingDetailesMaster(long physiotheraphy_bookings_id)
        {

            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = BookingDetailesMasterReqDTO.GetbookingDetailsMasterSelect();
                var result = await _dp.SelectQuery<BookingDetailesMasterReqDTO>(query, new { physiotheraphy_bookings_id = physiotheraphy_bookings_id }, Ecom_db);
                return new ResponseDTO(result);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);

        }

        public async Task<ResponseDTO> UpdateBookingDetailesMaster(BookingDetailesMasterReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null)
                    return new ResponseDTO(false, "Invalid Request");

                if (string.IsNullOrEmpty(obj.booking_status))
                    return new ResponseDTO(false, "Booking status is required");

                if (obj.booking_status.ToLower() == "assigned")
                {
                    if (string.IsNullOrEmpty(obj.servicer_name))
                        return new ResponseDTO(false, "Assigned Servicer Name Must Declare");
                }
                query = BookingDetailesMasterReqDTO.UpdateBookingDetailesMaster();
                await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(true, ResponseMessage.Saved_Successfully);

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
