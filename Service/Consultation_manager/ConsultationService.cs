using AgoraIO.Rtc;
using chc_pharma_API.Common;
using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IToken;
using System.Globalization;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Consultation_manager
{
    public class ConsultationService : IConsultationService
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

        public ConsultationService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService, IPaymentService paymentService, IQikberrychatService iqberrychatService, ICallsService callsService, IFirebaseNotificationService firebaseService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            _paymentService = paymentService;
            _iqberrychatService = iqberrychatService;

            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _callsService = callsService;
            _firebaseService = firebaseService;
        }


        public async Task<ResponseDTO> AddDays(AddDaysReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.day_id == 0) query = AddDaysReqDTO.tbl_days_insert(obj);
                else query = AddDaysReqDTO.tbl_days_update(obj);

                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Saved_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> GetDaysList()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddDaysReqDTO.tbl_days_select();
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

        public async Task<ResponseDTO> RemoveDays(AddDaysReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddDaysReqDTO.tbl_days_delete(obj);
                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Updated_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddandUpdateTime(AddandUpdateTimeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.consultation_timings_id == 0) query = AddandUpdateTimeReqDTO.consultation_timings_insert(obj);
                else query = AddandUpdateTimeReqDTO.consultation_timings_update(obj);
                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Saved_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetTimeList()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                var data = await GetTimes();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<AddandUpdateTimeReqDTO>> GetTimes()
        {
            string query = AddandUpdateTimeReqDTO.consultation_timings_select();
            var data = (await _dp.SelectQuery<AddandUpdateTimeReqDTO>(query, connectionString: _config[App.Conn])).ToList();
            return data;
        }

        public async Task<ResponseDTO> RemoveTime(AddandUpdateTimeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddandUpdateTimeReqDTO.consultation_timings_delete(obj);
                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Updated_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddandUpdateConsultType(AddandUpdateConsultTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.consult_type_id == 0) query = AddandUpdateConsultTypeReqDTO.consult_type_insert();
                else query = AddandUpdateConsultTypeReqDTO.consult_type_update();

                var parameters = new
                {
                    Consult_type_id = obj.consult_type_id,
                    Constult_type = obj.constult_type
                };

                int c = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Saved_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetConsultType(string doctorType)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetConsultTypeArray(doctorType));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        //public async Task<List<AddandUpdateConsultTypeReqDTO>> GetConsultTypeArray()
        //{
        //    string query = AddandUpdateConsultTypeReqDTO.consult_type_select();
        //    var data = (await _dp.SelectQuery<AddandUpdateConsultTypeReqDTO>(query, connectionString: _config[App.Conn])).ToList();
        //    return data;
        //}
        public async Task<List<AddandUpdateConsultTypeReqDTO>> GetConsultTypeArray(string doctorType)
        {
            string query = AddandUpdateConsultTypeReqDTO.consult_type_select(doctorType);
            var data = (await _dp.SelectQuery<AddandUpdateConsultTypeReqDTO>(query, connectionString: _config[App.Conn])).ToList();
            return data;
        }

        public async Task<ResponseDTO> RemoveConsultType(AddandUpdateConsultTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddandUpdateConsultTypeReqDTO.consult_type_delete();

                var parameters = new
                {
                    Consult_type_id = obj.consult_type_id,
                    Is_active = (obj.is_active ? 1 : 0)
                };

                int c = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Remove_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> BookConsultation(ConsultationBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(obj.order_from))
                {
                    obj.order_from = "web";
                }
                int changed = 0;

                if (obj.clinic_id == null || obj.clinic_id == 0)
                    obj.clinic_id = null;

                bool isPhysiotherapy = !obj.is_consulation && (obj.consult_type_id == 3 || obj.consult_type_id == 4);

                if (isPhysiotherapy)
                {
                    if (obj.physiotheraphy_bookings_id == null || obj.physiotheraphy_bookings_id == 0)
                    {
                        query = ConsultationBookingReqDTO.physiotheraphy_bookings_insert();
                        obj.physiotheraphy_bookings_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                        changed = obj.physiotheraphy_bookings_id > 0 ? 1 : 0;
                    }
                    else
                    {
                        query = ConsultationBookingReqDTO.physiotheraphy_bookings_update();
                        changed = await _dp.Execute(query, obj, Ecom_db);
                    }
                }
                else
                {
                    if (obj.consultation_bookings_id == null || obj.consultation_bookings_id == 0)
                    {
                        query = ConsultationBookingReqDTO.consultation_bookings_insert();
                        obj.consultation_bookings_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                        changed = obj.consultation_bookings_id > 0 ? 1 : 0;
                    }
                    else
                    {
                        query = ConsultationBookingReqDTO.consultation_bookings_update();
                        changed = await _dp.Execute(query, obj, Ecom_db);
                    }
                }

                if (!string.IsNullOrEmpty(obj.transaction_id))
                {
                    var data = await _paymentService.GetPaymentDetailsFromRazorpay(obj.transaction_id);
                    obj.payment_method = data?.Method;

                    PaymentReqDTO paymentReqDTO = new PaymentReqDTO
                    {
                        consultation_bookings_id = obj.consultation_bookings_id,
                        physiotheraphy_bookings_id = obj.physiotheraphy_bookings_id,
                        doctors_id = obj.doctors_id,
                        patient_id = obj.patient_id,
                        payment_method = obj.payment_method,
                        payment_datetime = obj.payment_datetime,
                        payment_status = obj.booking_payment_status,
                        transaction_id = obj.transaction_id,
                        amount = obj.amount,
                    };

                    await _paymentService.UpdatePayment(paymentReqDTO);
                }

                var snapshot = new
                {
                    isPhysiotherapy,
                    obj.consult_type_id,
                    obj.consultation_bookings_id,
                    obj.physiotheraphy_bookings_id,
                    obj.transaction_id,
                    obj.payment_method,
                    obj.amount,
                };

                _ = Task.Run(async () =>
                {
                    try
                    {
                        AppointmentBookingResDTO res = null;

                        if (snapshot.isPhysiotherapy)
                        {
                            query = AppointmentBookingResDTO.physiotheraphy_appointmentBooking_trigger_message();
                            res = (await _dp.SelectQuery<AppointmentBookingResDTO>(query,
                                    new { physiotheraphy_bookings_id = snapshot.physiotheraphy_bookings_id }, Ecom_db))
                                    .FirstOrDefault();
                        }
                        else
                        {
                            query = AppointmentBookingResDTO.appointmentBooking_trigger_message();
                            res = (await _dp.SelectQuery<AppointmentBookingResDTO>(query,
                                    new { consultation_bookings_id = snapshot.consultation_bookings_id }, Ecom_db))
                                    .FirstOrDefault();
                        }

                        if (res == null) return;

                        await Task.Delay(1000);

                        if (snapshot.consult_type_id == 1)
                        {
                            #region Patient
                            if (!string.IsNullOrEmpty(res.phone_no))
                            {
                                var oap = new ChcOnlineAppointmentsPatientReqDTO
                                {
                                    phone_no = res.phone_no,
                                    patient_name = res.patient_name,
                                    specility_type = res.specialty_type,
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                };
                                await _iqberrychatService.Chc_Online_Appointments_Patient(oap);

                                if (res.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "📅 Appointment Booked - See You Soon!",
                                        Body = $"📅 Vanakkam! Your CHC Pharmacy Online appointment is confirmed for {oap.booking_date} at {oap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = res.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                {
                                    { "Booking Date",   oap.booking_date },
                                    { "Booking Time",   oap.booking_time },
                                    { "Specility Type", res.specialty_type },
                                    { "Mode",           "Online" },
                                },
                                    });
                                }
                            }
                            #endregion

                            #region Doctor
                            if (!string.IsNullOrEmpty(res.doctor_phone_no))
                            {
                                var oad = new ChcOnlineAppointmentsDoctorReqDTO
                                {
                                    phone_no = res.doctor_phone_no,
                                    doctor_name = res.doctor_name,
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    app_link = AppName.doctor_app_link_android,
                                };
                                await _iqberrychatService.Chc_Online_Appointments_Doctor(oad);

                                if (res.doc_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "🩺 New Appointment",
                                        Body = $"🩺 Vanakkam, Doctor! New Online patient appointment: {oad.booking_date} at {oad.booking_time} 📅. Details available in your CHC Doctors App 📱",
                                        appName = AppName.doctorApp,
                                        DeviceToken = res.doc_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                {
                                    { "Booking Date",   oad.booking_date },
                                    { "Booking Time",   oad.booking_time },
                                    { "Specility Type", res.specialty_type },
                                    { "Mode",           "Online" },
                                    { "Patient Name",   res.patient_name },
                                },
                                    });
                                }
                            }
                            #endregion
                        }
                        else if (snapshot.consult_type_id == 2)
                        {
                            #region Patient
                            if (!string.IsNullOrEmpty(res.phone_no))
                            {
                                var cap = new ChcOnlineAppointmentsPatientReqDTO
                                {
                                    phone_no = res.phone_no,
                                    patient_name = res.patient_name,
                                    specility_type = res.specialty_type,
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    google_location = res.direction_link,
                                };
                                await _iqberrychatService.Chc_Clinic_Appointments_Patient(cap);

                                if (res.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "📅 Appointment Booked - See You Soon!",
                                        Body = $"📅 Vanakkam! Your CHC Pharmacy Clinic appointment is confirmed for {cap.booking_date} at {cap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = res.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                {
                                    { "Booking Date",    cap.booking_date },
                                    { "Booking Time",    cap.booking_time },
                                    { "Specility Type",  res.specialty_type },
                                    { "Mode",            "Clinic" },
                                    { "Clinic Location", res.direction_link },
                                },
                                    });
                                }
                            }
                            #endregion

                            #region Doctor
                            if (!string.IsNullOrEmpty(res.doctor_phone_no))
                            {
                                var cad = new ChcClinicAppointmentsDoctorReqDTO
                                {
                                    phone_no = res.doctor_phone_no,
                                    doctor_name = res.doctor_name,
                                    patient_first_name = res.patient_name,
                                    patient_last_name = "",
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    app_link = AppName.doctor_app_link_android,
                                    direction_link = res.direction_link,
                                };
                                await _iqberrychatService.Chc_Clinic_Appointments_Doctor(cad);

                                if (res.doc_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "🩺 New Appointment",
                                        Body = $"🩺 Vanakkam, Doctor! New Clinic patient appointment: {cad.booking_date} at {cad.booking_time} 📅. Details available in your CHC Doctors App 📱",
                                        appName = AppName.doctorApp,
                                        DeviceToken = res.doc_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                {
                                    { "Booking Date",    cad.booking_date },
                                    { "Booking Time",    cad.booking_time },
                                    { "Specility Type",  res.specialty_type },
                                    { "Mode",            "Clinic" },
                                    { "Patient Name",    res.patient_name },
                                    { "Clinic Location", res.direction_link },
                                },
                                    });
                                }
                            }
                            #endregion
                        }
                        else if (snapshot.consult_type_id == 3)
                        {
                            #region Patient
                            if (!string.IsNullOrEmpty(res.phone_no))
                            {
                                var php = new ChcHomeVisitAppointmentsPatientReqDTO
                                {
                                    phone_no = res.phone_no,
                                    patient_name = res.patient_name,
                                    specility_type = res.specialty_type,
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    house_no_and_name = res.house_no_and_name,
                                    street_name = res.street_name,
                                    city = res.city,
                                    postal_code = res.postal_code,
                                };
                                await _iqberrychatService.Chc_HomeVisit_Appointments_Patient(php);

                                if (res.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "🏠 Physiotherapy Home Visit Booked!",
                                        Body = $"🏠 Vanakkam! Your CHC Physiotherapy Home Visit is confirmed for {php.booking_date} at {php.booking_time}. All details are available in your CHC Pharmacy App! 📱✨",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = res.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                {
                                    { "Booking Date",   php.booking_date },
                                    { "Booking Time",   php.booking_time },
                                    { "Specility Type", res.specialty_type },
                                    { "Mode",           "Physiotherapy Home" },
                                    { "Address",        $"{res.house_no_and_name}, {res.city} - {res.postal_code}" },
                                },
                                    });
                                }
                            }
                            #endregion

                            #region Doctor
                            if (!string.IsNullOrEmpty(res.doctor_phone_no))
                            {
                                var phd = new ChcHomeVisitAppointmentsDoctorReqDTO
                                {
                                    phone_no = res.doctor_phone_no,
                                    doctor_name = res.doctor_name,
                                    patient_first_name = res.patient_name,
                                    patient_last_name = "",
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    app_link = AppName.doctor_app_link_android,
                                    house_no_and_name = res.house_no_and_name,
                                    street_name = res.street_name,
                                    city = res.city,
                                    postal_code = res.postal_code,
                                };
                                await _iqberrychatService.Chc_HomeVisit_Appointments_Doctor(phd);

                                if (res.doc_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "🏠 New Physiotherapy Home Visit",
                                        Body = $"🏠 Vanakkam, Doctor! New Home Visit: {phd.booking_date} at {phd.booking_time} 📅. Patient Address: {res.house_no_and_name}, {res.city}. Details in CHC Doctors App 📱",
                                        appName = AppName.doctorApp,
                                        DeviceToken = res.doc_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                {
                                    { "Booking Date",   phd.booking_date },
                                    { "Booking Time",   phd.booking_time },
                                    { "Specility Type", res.specialty_type },
                                    { "Mode",           "Physiotherapy Home" },
                                    { "Patient Name",   res.patient_name },
                                    { "Address",        $"{res.house_no_and_name}, {res.city} - {res.postal_code}" },
                                },
                                    });
                                }
                            }
                            #endregion
                        }
                        else if (snapshot.consult_type_id == 4)
                        {
                            #region Patient
                            if (!string.IsNullOrEmpty(res.phone_no))
                            {
                                var pcp = new ChcOnlineAppointmentsPatientReqDTO
                                {
                                    phone_no = res.phone_no,
                                    patient_name = res.patient_name,
                                    specility_type = res.specialty_type,
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    google_location = res.direction_link,
                                };
                                await _iqberrychatService.Chc_Clinic_Appointments_Patient(pcp);

                                if (res.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "📅 Physiotherapy Appointment Booked!",
                                        Body = $"📅 Vanakkam! Your CHC Physiotherapy Clinic appointment is confirmed for {pcp.booking_date} at {pcp.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = res.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                {
                                    { "Booking Date",    pcp.booking_date },
                                    { "Booking Time",    pcp.booking_time },
                                    { "Specility Type",  res.specialty_type },
                                    { "Mode",            "Physiotherapy Clinic" },
                                    { "Clinic Location", res.direction_link },
                                },
                                    });
                                }
                            }
                            #endregion

                            #region Doctor
                            if (!string.IsNullOrEmpty(res.doctor_phone_no))
                            {
                                var pcd = new ChcClinicAppointmentsDoctorReqDTO
                                {
                                    phone_no = res.doctor_phone_no,
                                    doctor_name = res.doctor_name,
                                    patient_first_name = res.patient_name,
                                    patient_last_name = "",
                                    booking_date = res.booking_datetime?.ToString("dd-MM-yyyy"),
                                    booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    app_link = AppName.doctor_app_link_android,
                                    direction_link = res.direction_link,
                                };
                                await _iqberrychatService.Chc_Clinic_Appointments_Doctor(pcd);

                                if (res.doc_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "🩺 New Physiotherapy Appointment",
                                        Body = $"🩺 Vanakkam, Doctor! New Physiotherapy Clinic patient appointment: {pcd.booking_date} at {pcd.booking_time} 📅. Details available in your CHC Doctors App 📱",
                                        appName = AppName.doctorApp,
                                        DeviceToken = res.doc_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                {
                                    { "Booking Date",    pcd.booking_date },
                                    { "Booking Time",    pcd.booking_time },
                                    { "Specility Type",  res.specialty_type },
                                    { "Mode",            "Physiotherapy Clinic" },
                                    { "Patient Name",    res.patient_name },
                                    { "Clinic Location", res.direction_link },
                                },
                                    });
                                }
                            }
                            #endregion
                        }

                        if (!string.IsNullOrEmpty(snapshot.transaction_id) && !string.IsNullOrEmpty(res.phone_no))
                        {
                            await _iqberrychatService.Chc_Payment_Confirm(new Chc_Payment_ConfirmReqDTO
                            {
                                phone_no = res.phone_no,
                                patient_name = res.patient_name,
                                amount = snapshot.amount.ToString(),
                                payment_type = snapshot.payment_method,
                            });
                        }
                    }
                    catch (Exception bgEx)
                    {
                        CommonFunctions.ILoging(null, $"[BookConsultation BG] {bgEx}");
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

        //public async Task<ResponseDTO> BookConsultation(ConsultationBookingReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {
        //        DeviceNotificationRequest notify = new DeviceNotificationRequest();
        //        int changed = 0;

        //        if (obj.consultation_bookings_id == 0)
        //        {
        //            query = ConsultationBookingReqDTO.consultation_bookings_insert();
        //            obj.consultation_bookings_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
        //            changed = obj.consultation_bookings_id > 0 ? 1 : 0;
        //        }
        //        else
        //        {
        //            query = ConsultationBookingReqDTO.consultation_bookings_update();
        //            changed = await _dp.Execute(query, obj, Ecom_db);
        //        }

        //        if (obj.transaction_id != null && obj.transaction_id != "")
        //        {
        //            var data = await _paymentService.GetPaymentDetailsFromRazorpay(obj.transaction_id);
        //            obj.payment_method = data?.Method;

        //            PaymentReqDTO paymentReqDTO = new PaymentReqDTO();
        //            paymentReqDTO.consultation_bookings_id = obj.consultation_bookings_id;
        //            paymentReqDTO.doctors_id = obj.doctors_id;
        //            paymentReqDTO.patient_id = obj.patient_id;
        //            paymentReqDTO.payment_method = obj.payment_method;
        //            paymentReqDTO.payment_datetime = obj.payment_datetime;
        //            paymentReqDTO.payment_status = obj.payment_status;
        //            paymentReqDTO.transaction_id = obj.transaction_id;
        //            paymentReqDTO.amount = obj.amount;

        //            await _paymentService.UpdatePayment(paymentReqDTO);
        //        }   


        //        var t = Task.Run(async delegate
        //        {
        //            query = AppointmentBookingResDTO.appointmentBooking_trigger_message();
        //            var res = (await _dp.SelectQuery<AppointmentBookingResDTO>(query, new { consultation_bookings_id = obj.consultation_bookings_id }, Ecom_db)).FirstOrDefault();
        //            if (res != null)
        //            {   
        //                await Task.Delay(1000); 

        //                if (obj.consult_type_id == 1) //Online
        //                {
        //                    #region Patient

        //                    if (res.phone_no != null && res.phone_no != "")
        //                    {
        //                        ChcOnlineAppointmentsPatientReqDTO oap = new ChcOnlineAppointmentsPatientReqDTO();
        //                        oap.phone_no = res.phone_no;
        //                        oap.patient_name = res.patient_name;
        //                        oap.specility_type = res.specialty_type;
        //                        oap.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
        //                        oap.booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
        //                        await _iqberrychatService.Chc_Online_Appointments_Patient(oap);

        //                        if (res.patient_gu_id != null)
        //                        {
        //                            notify.Title = "📅 Appointment Booked - See You Soon!";
        //                            notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Online appointment is confirmed for {oap.booking_date} at {oap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
        //                            notify.appName = AppName.pharmacyApp;
        //                            notify.Data = new Dictionary<string, string>
        //                                            {
        //                                                { "Booking Date", oap.booking_date },
        //                                                { "Booking Time", oap.booking_time },
        //                                                { "Specility Type", res.specialty_type }
        //                                            };
        //                            notify.DeviceToken = res.patient_gu_id.ToString();
        //                            await _firebaseService.SendToDevice(notify);
        //                        }
        //                    }


        //                    #endregion

        //                    #region Doctor
        //                    if (res.doctor_phone_no != null && res.doctor_phone_no != "")
        //                    {

        //                        ChcOnlineAppointmentsDoctorReqDTO oad = new ChcOnlineAppointmentsDoctorReqDTO();

        //                        oad.phone_no = res.doctor_phone_no;
        //                        oad.doctor_name = res.doctor_name;
        //                        oad.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
        //                        oad.booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
        //                        oad.app_link = AppName.doctor_app_link_android;

        //                        await _iqberrychatService.Chc_Online_Appointments_Doctor(oad);

        //                        if (res.doc_gu_id != null)
        //                        {
        //                            notify.Title = "🩺 New Appointment";
        //                            notify.Body = $"🩺 Vanakkam, Doctor! New Online patient appointment: {oad.booking_date} at {oad.booking_time} 📅. Details available in your CHC Doctors App 📱";
        //                            notify.appName = AppName.doctorApp;
        //                            notify.Data = new Dictionary<string, string>
        //                                            {
        //                                                { "Booking Date", oad.booking_date },
        //                                                { "Booking Time", oad.booking_time },
        //                                                { "Specility Type", res.specialty_type },
        //                                                { "Mode", "Online" },
        //                                                { "Patient Name", res.patient_name }
        //                                            };
        //                            notify.DeviceToken = res.doc_gu_id.ToString();
        //                            await _firebaseService.SendToDevice(notify);
        //                        }

        //                    }

        //                    #endregion


        //                    #region Push Notification



        //                    #endregion

        //                }
        //                else //clinic
        //                {
        //                    #region Patient
        //                    if (res.phone_no != null && res.phone_no != "")
        //                    {
        //                        ChcOnlineAppointmentsPatientReqDTO cap = new ChcOnlineAppointmentsPatientReqDTO();
        //                        cap.phone_no = res.phone_no;
        //                        cap.patient_name = res.patient_name;
        //                        cap.specility_type = res.specialty_type;
        //                        cap.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
        //                        cap.booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
        //                        cap.google_location = res.direction_link;

        //                        await _iqberrychatService.Chc_Clinic_Appointments_Patient(cap);

        //                        if (res.patient_gu_id != null)
        //                        {
        //                            notify.Title = "📅 Appointment Booked - See You Soon!";
        //                            notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Clinic appointment is confirmed for {cap.booking_date} at {cap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
        //                            notify.appName = AppName.pharmacyApp;
        //                            notify.Data = new Dictionary<string, string>
        //                                            {
        //                                                { "Booking Date", cap.booking_date },
        //                                                { "Booking Time", cap.booking_time },
        //                                                { "Specility Type", res.specialty_type },
        //                                                { "Mode", "Clinic" },
        //                                                { "Clinic Location", res.direction_link }
        //                                            };
        //                            notify.DeviceToken = res.patient_gu_id.ToString();
        //                            await _firebaseService.SendToDevice(notify);
        //                        }
        //                    }
        //                    #endregion

        //                    #region Doctor
        //                    if (res.doctor_phone_no != null && res.doctor_phone_no != "")
        //                    {
        //                        ChcClinicAppointmentsDoctorReqDTO cad = new ChcClinicAppointmentsDoctorReqDTO();
        //                        cad.phone_no = res.doctor_phone_no;
        //                        cad.doctor_name = res.doctor_name;
        //                        cad.patient_first_name = res.patient_name;
        //                        cad.patient_last_name = "";
        //                        cad.booking_date = res.booking_datetime != null ? res.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
        //                        cad.booking_time = DateTime.Today.Add(res.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
        //                        cad.app_link = AppName.doctor_app_link_android;
        //                        cad.direction_link = res.direction_link;

        //                        await _iqberrychatService.Chc_Clinic_Appointments_Doctor(cad);

        //                        if (res.doc_gu_id != null)
        //                        {
        //                            notify.Title = "🩺 New Appointment";
        //                            notify.Body = $"🩺 Vanakkam, Doctor! New Clinic patient appointment: {cad.booking_date} at {cad.booking_time} 📅. Details available in your CHC Doctors App 📱";
        //                            notify.appName = AppName.doctorApp;
        //                            notify.Data = new Dictionary<string, string>
        //                                            {
        //                                                { "Booking Date", cad.booking_date },
        //                                                { "Booking Time", cad.booking_time },
        //                                                { "Specility Type", res.specialty_type },
        //                                                { "Mode", "Clinic" },
        //                                                { "Patient Name", res.patient_name },
        //                                                { "Clinic Location", res.direction_link }
        //                                            };
        //                            notify.DeviceToken = res.doc_gu_id.ToString();
        //                            await _firebaseService.SendToDevice(notify);
        //                        }
        //                    }
        //                    #endregion

        //                }

        //                if (obj.transaction_id != null && obj.transaction_id != "")
        //                {
        //                    #region Payment received message
        //                    if (res.phone_no != null && res.phone_no != "")
        //                    {
        //                        Chc_Payment_ConfirmReqDTO pc = new Chc_Payment_ConfirmReqDTO();
        //                        pc.phone_no = res.phone_no;
        //                        pc.patient_name = res.patient_name;
        //                        pc.amount = obj.amount.ToString();
        //                        pc.payment_type = obj.payment_method;

        //                        await _iqberrychatService.Chc_Payment_Confirm(pc);
        //                    }
        //                    #endregion
        //                }
        //            }

        //        });


        //        return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.Booked : ResponseMessage.Failed);

        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }

        //    return new ResponseDTO(false, ErrorMessage);
        //}



        public async Task<ResponseDTO> GetAgoraToken(string channelName, string callerType)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetTokenResDTO.consultation_bookings_Select();
                var data = (await _dp.SelectQuery<GetTokenResDTO>(query, new { gu_id = channelName }, Ecom_db)).FirstOrDefault();
                if (data != null)
                {
                    var date = data.booking_datetime.ToString("yyyy-MM-dd");
                    var time = data.consultation_time.ToString();

                    if (!time.Contains("."))
                    {
                        time += ".000";
                    }

                    DateTime parsedDate = DateTime.ParseExact($"{date} {time}", "yyyy-MM-dd HH:mm:ss.fff", System.Globalization.CultureInfo.InvariantCulture);

                    const int BOOKING_VALIDITY_MINUTES = 29;

                    long booking_time = ((DateTimeOffset)parsedDate.ToUniversalTime()).ToUnixTimeSeconds();
                    uint current_time = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                    uint expiration_timestamp = (uint)booking_time + (BOOKING_VALIDITY_MINUTES * 60);

                    //if (expiration_timestamp < current_time)
                    //{
                    //    return new ResponseDTO(
                    //        false,
                    //        data.booking_status == "completed"
                    //            ? "Your slot time has expired."
                    //            : "Your slot time has expired. Please reschedule or re-book."
                    //    );
                    //}
                    //else if (booking_time > current_time)
                    //{
                    //    double minutesRemaining = (booking_time - current_time) / 60.0;
                    //    return new ResponseDTO(false, $"Please wait {Math.Ceiling(minutesRemaining)} minutes.");
                    //}


                    string token = GenerateRtcToken(channelName, expiration_timestamp);

                    if (data.patient_gu_id == null)
                    {
                        return new ResponseDTO(false, "Patient not found");
                    }
                    else if (data.doctor_gu_id == null)
                    {
                        return new ResponseDTO(false, "Doctor not found");
                    }

                    InitiateCallReqDTO request = new InitiateCallReqDTO();
                    if (callerType == "patient")
                    {
                        request.CallerId = data.patient_gu_id.ToString();
                        request.ReceiverId = data.doctor_gu_id.ToString();
                        request.appName = "doctorApp";
                        request.caller_Name = data.patient_name;
                    }
                    else
                    {
                        request.CallerId = data.doctor_gu_id.ToString();
                        request.ReceiverId = data.patient_gu_id.ToString();
                        request.appName = "pharmacyApp";
                        request.caller_Name = data.doctor_name;
                    }
                    request.ChannelName = channelName;
                    request.CallerType = callerType;
                    request.token = token;
                    request.consultation_bookings_id = data.consultation_bookings_id;

                    ResponseDTO newobj = await _callsService.InitiateCall(request);


                    return new ResponseDTO(new { token = token, call_id = newobj.Message });
                }
                else
                {
                    return new ResponseDTO(false, "Invalid Channel Name");
                }
            }
            catch (Exception ex)
            {
                // Handle errors
                CommonFunctions.ILoging(channelName, ex.ToString());
                return new ResponseDTO(false, "Error generating token: " + ex.Message);
            }
        }


        private string GenerateRtcToken(string channelName, uint expiration_timestamp)
        {
            uint privilegeTs = expiration_timestamp;

            RtcTokenBuilder obj = new RtcTokenBuilder();
            return obj.BuildToken(
                _appId,          // Your Agora App ID
                _appCertificate, // Your Agora App Certificate
                channelName,    // The channel name
                true,           // Publisher flag (true if the user can publish streams)
                privilegeTs      // Privilege expiration time
            );
        }


        public async Task<ResponseDTO> BookConsultationList(ConsultationBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await BookConsultationArray(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        //public async Task<List<ConsultationBookingReqDTO>> BookConsultationArray(ConsultationBookingReqDTO obj)
        //{
        //    string query = obj.is_consulation ? ConsultationBookingReqDTO.consultation_bookings_select() : ConsultationBookingReqDTO.physiotheraphy_bookings_select();

        //    var data = (await _dp.SelectQuery<ConsultationBookingReqDTO>(query, obj, Ecom_db)).ToList();
        //    return data;
        //}


        public async Task<List<ConsultationBookingReqDTO>> BookConsultationArray(ConsultationBookingReqDTO obj)
        {
            string query = obj.is_consulation ? ConsultationBookingReqDTO.consultation_bookings_select() : ConsultationBookingReqDTO.physiotheraphy_bookings_select();

            object parameters = obj.is_consulation
                ? new
                {
                    consultation_bookings_id = obj.consultation_bookings_id,
                    doctors_id = obj.doctors_id,
                    patient_id = obj.patient_id,
                    booking_status = obj.booking_status
                }
                : (object)new
                {
                    physiotheraphy_bookings_id = obj.physiotheraphy_bookings_id,
                    doctors_id = obj.doctors_id,
                    patient_id = obj.patient_id,
                    booking_status = obj.booking_status
                };

            var data = (await _dp.SelectQuery<ConsultationBookingReqDTO>(query, parameters, Ecom_db)).ToList();
            return data;
        }
        public async Task<ResponseDTO> BookConsultationObj(ConsultationBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO((await BookConsultationArray(obj)).FirstOrDefault());
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> UploadPrescriptions(PatientPrescriptionReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {


                if (obj.patient_prescription_id == 0)
                {
                    query = PatientPrescriptionReqDTO.patient_prescription_insert();
                    obj.patient_prescription_id = await _dp.Execute(query, obj, Ecom_db);
                }
                else
                {
                    query = PatientPrescriptionReqDTO.patient_prescription_update();
                    await _dp.Execute(query, obj, Ecom_db);
                }

                if (obj.patient_prescription_id != 0)
                {
                    if (obj.fileList == null || obj.fileList.Count() == 0)
                    {
                        return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);
                    }

                    foreach (var item in obj.fileList)
                    {
                        item.patient_prescription_id = obj.patient_prescription_id;
                        query = PrescriptionImgReqDTO.prescription_img_insert();
                        item.prescription_img_id = await _dp.Execute(query, obj, Ecom_db);

                        if (Validation.FileValidation(item.file) != null)
                        {
                            return new ResponseDTO(false, Validation.FileValidation(item.file));
                        }

                        var extension = Path.GetExtension(item.file.FileName).ToLowerInvariant();
                        var newFileName = obj.patient_prescription_id + "_" + item.prescription_img_id + extension;
                        var folderPath = CommonFunctions.FolderPath("file\\Prescription");
                        item.presciption_file = await CommonFunctions.InsertImage(item.file, folderPath, newFileName);

                        if (item.presciption_file == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                        query = PrescriptionImgReqDTO.file_update();
                        await _dp.Execute(query, item, Ecom_db);
                        return new ResponseDTO(true, ResponseMessage.File_Uploaded);
                    }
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

        public async Task<ResponseDTO> UploadPrescription(PatientPrescription obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (Validation.FileValidation(obj.file) != null)
                {
                    return new ResponseDTO(false, Validation.FileValidation(obj.file));
                }

                if (obj.patient_id != 0)
                {
                    query = $@"select b.address_id 
                                from {Tbl.patients} as a
                                LEFT JOIN {Tbl.address} as b
                                ON a.patient_id = b.patient_id
                                where a.patient_id = @patient_id
                                and b.is_primary = 1;";

                    obj.address_id = (await _dp.SelectQuery<long>(query, new { patient_id = obj.patient_id }, Ecom_db)).FirstOrDefault();

                }

                if (obj.patient_prescription_id == 0)
                {
                    query = PatientPrescription.patient_prescription_insert();
                    obj.patient_prescription_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                }
                //else
                //{
                //    query = PatientPrescription.patient_prescription_update();
                //    await _dp.Execute(query, obj, Ecom_db);
                //}

                if (obj.patient_prescription_id != 0)
                {
                    query = PrescriptionImgReqDTO.prescription_img_insert();
                    obj.prescription_img_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                    if (Validation.FileValidation(obj.file) != null)
                    {
                        return new ResponseDTO(false, Validation.FileValidation(obj.file));
                    }

                    var extension = Path.GetExtension(obj.file.FileName).ToLowerInvariant();
                    var newFileName = obj.patient_prescription_id + "_" + obj.prescription_img_id + extension;
                    var folderPath = CommonFunctions.FolderPath("file\\Prescription");


                    var path = await CommonFunctions.InsertImage(obj.file, folderPath, newFileName);
                    obj.presciption_file = path.Replace(Directory.GetCurrentDirectory() + "\\", "");

                    if (obj.presciption_file == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                    query = PrescriptionImgReqDTO.file_update();
                    await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(true, ResponseMessage.File_Uploaded);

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

        public async Task<ResponseDTO> UploadPreviousPrescription(PatientPrescription obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.patient_id != 0)
                {
                    query = $@"select b.address_id 
                                from {Tbl.patients} as a
                                LEFT JOIN {Tbl.address} as b
                                ON a.patient_id = b.patient_id
                                where a.patient_id = @patient_id
                                and b.is_primary = 1;";

                    obj.address_id = (await _dp.SelectQuery<long>(query, new { patient_id = obj.patient_id }, Ecom_db)).FirstOrDefault();

                }


                if (obj.patient_prescription_id == 0)
                {
                    query = PatientPrescription.patient_prescription_insert();
                    obj.patient_prescription_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                }
                //else
                //{
                //    query = PatientPrescription.patient_prescription_update();
                //    await _dp.Execute(query, obj, Ecom_db);
                //}

                if (obj.patient_prescription_id != 0)
                {

                    query = PrescriptionImgReqDTO.prescription_img_insert();
                    int changed = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                    return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.File_Uploaded : ResponseMessage.Failed);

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

        public async Task<ResponseDTO> UploadPrescriptionsList(PatientPrescriptionReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = PatientPrescriptionReqDTO.patient_prescription_select();
                var data = (await _dp.SelectQuery<PatientPrescriptionReqDTO>(query, obj, Ecom_db));
                if (data != null && data.Count() > 0)
                {
                    foreach (var item in data)
                    {
                        var parameter = new
                        {
                            patient_prescription_id = item.patient_prescription_id,
                            prescription_img_id = 0
                        };
                        query = PrescriptionImgReqDTO.prescription_img_select();
                        item.fileList = (await _dp.SelectQuery<PrescriptionImgReqDTO>(query, parameter, Ecom_db)).ToList();
                    }
                }
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> UploadPrescriptionsListMaster(UploadPrescriptionsListMasterReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = UploadPrescriptionsListMasterReqDTO.patient_prescription_select();
                var (totalCount, data) = await _dp.SelectQueryWithCount<long, UploadPrescriptionsListMasterResDTO>(query, obj, Ecom_db);
                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };


                if (response.items != null)
                {

                    foreach (var item in response.items)
                    {

                        query = UploadPrescriptionsListMasterReqDTO.prescription_products_select();
                        item.prescription_ProductsResDTOs = (await _dp.SelectQuery<Prescription_productsResDTO>(query, new { prescription_order_id = item.prescription_order_id }, Ecom_db)).ToList();
                    }

                }
                return new ResponseDTO(response);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetPrescriptionsDetails(long patient_prescription_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                query = GetPrescriptionsDetailsResDTO.patient_prescription_select();
                var data = (await _dp.SelectQuery<GetPrescriptionsDetailsResDTO>(query, new { patient_prescription_id = patient_prescription_id }, Ecom_db)).FirstOrDefault();
                if (data != null && data.prescription_order_id != null)
                {
                    query = UploadPrescriptionsListMasterReqDTO.prescription_products_select();
                    data.prescription_ProductsResDTOs = (await _dp.SelectQuery<Prescription_productsResDTO>(query, new { prescription_order_id = data.prescription_order_id }, Ecom_db)).ToList();
                }
                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(patient_prescription_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> UpdatePrescriptionListMaster(UpdatePrescriptionListMasterReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null || obj.patient_prescription_id == null || obj.patient_prescription_id <= 0)
                    return new ResponseDTO(false, "Invalid patient_prescription_id");

                query = UpdatePrescriptionListMasterReqDTO.prescription_status_update();
                await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetProductListForPrescription(string filter)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = $@"
            SELECT TOP 40 
                ProductId, 
                ProductCode, 
                ProductName, 
                SalesPrice, 
                MRP, 
                SaleUnit, 
                PurchaseUnit, 
                ManufacturerName
            FROM tbl_product
            WHERE 
                ProductCode LIKE @likeAnywhere OR
                ProductName LIKE @likeAnywhere OR
                ManufacturerName LIKE @likeAnywhere
            ORDER BY
                CASE 
                    WHEN ProductCode LIKE @likeStart THEN 1
                    WHEN ProductName LIKE @likeStart THEN 2
                    WHEN ManufacturerName LIKE @likeStart THEN 3
                    WHEN ProductCode LIKE @likeEnd THEN 4
                    WHEN ProductName LIKE @likeEnd THEN 5
                    WHEN ManufacturerName LIKE @likeEnd THEN 6
                    ELSE 7
                END;";

                var parameters = new
                {
                    likeStart = filter + "%",
                    likeEnd = "%" + filter,
                    likeAnywhere = "%" + filter + "%"
                };

                var data = (await _dp.SelectQuery<dynamic>(query, parameters, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(filter, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> CancelConsultation(CancelConsultationReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.cancelled_by != "pharmacy" && string.IsNullOrEmpty(obj.reason))
                    return new ResponseDTO(false, "Please Enter Reason");

                bool isPhysio = !obj.Is_consulation;

                query = isPhysio ? CancelConsultationReqDTO.physio_bookings_update() : CancelConsultationReqDTO.consultation_bookings_update();

                var updated = await _dp.Execute(query, obj, Ecom_db);

                if (updated > 0)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            query = isPhysio ? CancelConsultationReqDTO.physio_bookings_select() : CancelConsultationReqDTO.consultation_bookings_select();

                            var data = (await _dp.SelectQuery<CancelConsultationResDTO>(query, obj, Ecom_db)).FirstOrDefault();

                            if (data == null) return;

                            string bookingDate = data.booking_datetime?.ToString("dd-MM-yyyy");

                            string bookingTime = DateTime.Today.Add(data.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);

                            string modeOrSession = isPhysio ? data.specialty_type : data.constult_type;

                            long bookingId = obj.BookingId;

                            if (obj.cancelled_by == "patient")
                            {
                                var cACTP = new ChcAppointmentCanceledToPatientReqDTO
                                {
                                    phone_no = data.patient_phone_no,
                                    patient_name = data.patient_name,
                                    speciality_type = data.specialty_type,
                                    booking_date = bookingDate,
                                    booking_time = bookingTime
                                };
                                await _iqberrychatService.Chc_Appointment_Canceled_To_Patient(cACTP);

                                // Push → Patient
                                if (data.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "📅❌ Appointment Cancelled",
                                        Body = $"📅❌ Vanakkam! Your {modeOrSession} appointment no #{bookingId} for {bookingDate} at {bookingTime} has been cancelled. Need to reschedule? Call us at 74-3003-3003 📞",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = data.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                        {
                                            { "Booking Date",    bookingDate },
                                            { "Booking Time",    bookingTime },
                                            { "Speciality Type", data.specialty_type },
                                            { "Mode",            modeOrSession }
                                        }
                                    });
                                }
                            }

                            else if (obj.cancelled_by == "doctor")
                            {
                                // Push → Patient (inform that doctor cancelled)
                                if (data.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "📅❌ Appointment Cancelled",
                                        Body = $"📅❌ Vanakkam! Your {modeOrSession} appointment no #{bookingId} for {bookingDate} at {bookingTime} has been cancelled by Doctor. Need to reschedule? Call us at 74-3003-3003 📞",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = data.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                        {
                                            { "Booking Date",    bookingDate },
                                            { "Booking Time",    bookingTime },
                                            { "Speciality Type", data.specialty_type },
                                            { "Mode",            modeOrSession }
                                        }
                                    });
                                }

                                // WhatsApp → Doctor
                                var cACTD = new ChcAppointmentCanceledToDoctorReqDTO
                                {
                                    phone_no = data.doctor_phone_no,
                                    doctor_name = data.doctor_name,
                                    patient_name = data.patient_name,
                                    constult_type = modeOrSession,
                                    booking_date = bookingDate,
                                    booking_time = bookingTime
                                };
                                await _iqberrychatService.Chc_Appointment_Canceled_To_Doctor(cACTD);

                                // Push → Doctor
                                if (data.doc_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "📅❌ Appointment Cancelled",
                                        Body = $"📅❌ Vanakkam Doctor! Your appointment no #{bookingId} ({modeOrSession}) on {bookingDate} at {bookingTime} has been cancelled. Updated schedule available in your app. 📱",
                                        appName = AppName.doctorApp,
                                        DeviceToken = data.doc_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                        {
                                            { "Booking Date",    bookingDate },
                                            { "Booking Time",    bookingTime },
                                            { "Speciality Type", data.specialty_type },
                                            { "Patient Name",    data.patient_name }
                                        }
                                    });
                                }
                            }

                            else if (obj.cancelled_by == "pharmacy")
                            {
                                // Push → Patient
                                if (data.patient_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "📅❌ Appointment Cancelled",
                                        Body = $"📅❌ Vanakkam! Your {modeOrSession} appointment no #{bookingId} for {bookingDate} at {bookingTime} has been cancelled by Pharmacy. Need to reschedule? Call us at 74-3003-3003 📞",
                                        appName = AppName.pharmacyApp,
                                        DeviceToken = data.patient_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                        {
                                            { "Booking Date",    bookingDate },
                                            { "Booking Time",    bookingTime },
                                            { "Speciality Type", data.specialty_type },
                                            { "Mode",            modeOrSession }
                                        }
                                    });
                                }

                                // Push → Doctor
                                if (data.doc_gu_id != null)
                                {
                                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                                    {
                                        Title = "📅❌ Appointment Cancelled",
                                        Body = $"📅❌ Vanakkam Doctor! Patient appointment no #{bookingId} ({modeOrSession}) on {bookingDate} at {bookingTime} has been cancelled by Pharmacy. 📱",
                                        appName = AppName.doctorApp,
                                        DeviceToken = data.doc_gu_id.ToString(),
                                        Data = new Dictionary<string, string>
                                        {
                                            { "Booking Date",    bookingDate },
                                            { "Booking Time",    bookingTime },
                                            { "Speciality Type", data.specialty_type },
                                            { "Patient Name",    data.patient_name }
                                        }
                                    });
                                }
                            }
                        }
                        catch (Exception innerEx)
                        {
                            CommonFunctions.ILoging(obj.BookingId, innerEx.ToString());
                        }
                    });
                }

                return new ResponseDTO(updated > 0, updated > 0 ? "Appointment Canceled" : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj.BookingId, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        //public async Task<ResponseDTO> CancelConsultation(CancelConsultationReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {
        //        DeviceNotificationRequest notify = new DeviceNotificationRequest();
        //        if (obj.reason == null || obj.reason == "")
        //        {
        //            return new ResponseDTO(false, "Please Enter Reason");
        //        }

        //        query = CancelConsultationReqDTO.consultation_bookings_update();

        //        var updated = await _dp.Execute(query, obj, Ecom_db);
        //        if (updated > 0)
        //        {
        //            var t = Task.Run(async delegate
        //            {
        //                query = CancelConsultationReqDTO.consultation_bookings_select();
        //                var data = (await _dp.SelectQuery<CancelConsultationResDTO>(query, obj, Ecom_db)).FirstOrDefault();

        //                if (obj.cancelled_by == "patient")
        //                {
        //                    ChcAppointmentCanceledToPatientReqDTO cACTP = new ChcAppointmentCanceledToPatientReqDTO();
        //                    cACTP.phone_no = data.patient_phone_no;
        //                    cACTP.patient_name = data.patient_name;
        //                    cACTP.speciality_type = data.specialty_type;
        //                    cACTP.booking_date = data.booking_datetime != null ? data.booking_datetime.Value.ToString("dd-MM-yyyy") : null; ;
        //                    cACTP.booking_time = DateTime.Today.Add(data.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);

        //                    await _iqberrychatService.Chc_Appointment_Canceled_To_Patient(cACTP);

        //                    if (data.patient_gu_id != null)
        //                    {
        //                        notify.Title = "📅❌ Appointment Cancelled";
        //                        notify.Body = $"📅❌ Vanakkam! Your {data.constult_type} appointment no #{obj.consultation_bookings_id} for {cACTP.booking_date} at {cACTP.booking_time} has been cancelled. Need to reschedule? Call us at 74-3003-3003 📞";
        //                        notify.appName = AppName.pharmacyApp;
        //                        notify.Data = new Dictionary<string, string>
        //                                            {
        //                                                { "Booking Date", cACTP.booking_date },
        //                                                { "Booking Time", cACTP.booking_time },
        //                                                { "Specility Type", data.specialty_type },
        //                                                { "Mode", data.constult_type }
        //                                            };
        //                        notify.DeviceToken = data.patient_gu_id.ToString();
        //                        await _firebaseService.SendToDevice(notify);
        //                    }

        //                }
        //                else
        //                {
        //                    ChcAppointmentCanceledToDoctorReqDTO cACTD = new ChcAppointmentCanceledToDoctorReqDTO();
        //                    cACTD.phone_no = data.doctor_phone_no;
        //                    cACTD.doctor_name = data.doctor_name;
        //                    cACTD.patient_name = data.patient_phone_no;
        //                    cACTD.constult_type = data.constult_type;
        //                    cACTD.booking_date = data.booking_datetime != null ? data.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
        //                    cACTD.booking_time = DateTime.Today.Add(data.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);

        //                    await _iqberrychatService.Chc_Appointment_Canceled_To_Doctor(cACTD);

        //                    if (data.doc_gu_id != null)
        //                    {
        //                        notify.Title = " 📅❌ Appointment Cancelled";
        //                        notify.Body = $"📅❌ Vanakkam, Doctor! Patient appointment no #{obj.consultation_bookings_id} {cACTD.constult_type} on {cACTD.booking_date} at {cACTD.booking_time} has been cancelled. Updated schedule available in your app. 📱";
        //                        notify.appName = AppName.doctorApp;
        //                        notify.Data = new Dictionary<string, string>
        //                                            {
        //                                                { "Booking Date", cACTD.booking_date },
        //                                                { "Booking Time", cACTD.booking_time },
        //                                                { "Specility Type", data.specialty_type },
        //                                                { "Mode", cACTD.constult_type },
        //                                                { "Patient Name", data.patient_name }
        //                                            };
        //                        notify.DeviceToken = data.doc_gu_id.ToString();
        //                        await _firebaseService.SendToDevice(notify);
        //                    }

        //                }
        //            });
        //        }
        //        return new ResponseDTO(updated > 0, updated > 0 ? "Appointment Canceled" : ResponseMessage.Failed);

        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj.consultation_bookings_id, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }

        //    return new ResponseDTO(false, ErrorMessage);
        //}

        //public async Task<ResponseDTO> RescheduleConsultationByPatient(ConsultationBookingReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {
        //        query = ConsultationBookingReqDTO.Reschedule_consultation_bookings_update();
        //        var updated = await _dp.Execute(query, obj, Ecom_db);
        //        return new ResponseDTO(updated > 0, updated > 0 ? "Your Appointment is Rescheduled" : ResponseMessage.Failed);

        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }

        //    return new ResponseDTO(false, ErrorMessage);
        //}
        public async Task<ResponseDTO> RescheduleConsultationByPatient(ConsultationBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                query = obj.is_consulation ? ConsultationBookingReqDTO.Reschedule_consultation_bookings_update() : ConsultationBookingReqDTO.Reschedule_physiotheraphy_bookings_update();

                var updated = await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(updated > 0,
                    updated > 0 ? "Your Appointment is Rescheduled" : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                return new ResponseDTO(false, ResponseMessage.Please_Try_Again);
            }
        }

        public async Task<ResponseDTO> GetDoctorAvailableTimeingList(GetDoctorAvailableTimeingListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query;

            try
            {
                obj.booking_datetime ??= DateTime.Now;

                bool isPhysiotherapy = obj.consult_type_id == 3 || obj.consult_type_id == 4;

                List<dynamic> data;

                if (isPhysiotherapy)
                {
                    query = GetDoctorAvailableTimeingListReqDTO.physiotherapy_days_select();
                    obj.physiotherapy_available_id =
                        (await _dp.SelectQuery<long?>(query, obj, Ecom_db)).FirstOrDefault();

                    obj.physiotherapy_available_id =
                        obj.physiotherapy_available_id > 0 ? obj.physiotherapy_available_id : null;

                    query = GetDoctorAvailableTimeingListReqDTO.physiotherapy_timings_select();
                    data = (await _dp.SelectQuery<dynamic>(query, obj, Ecom_db)).ToList();
                }
                else
                {
                    query = GetDoctorAvailableTimeingListReqDTO.days_select();
                    obj.available_id =
                        (await _dp.SelectQuery<long?>(query, obj, Ecom_db)).FirstOrDefault();

                    obj.available_id =
                        obj.available_id > 0 ? obj.available_id : null;

                    query = GetDoctorAvailableTimeingListReqDTO.consultation_timings_select();
                    data = (await _dp.SelectQuery<dynamic>(query, obj, Ecom_db)).ToList();
                }

                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }
        //public async Task<ResponseDTO> GetDoctorAvailableTimeingList(GetDoctorAvailableTimeingListReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {
        //        if (obj.consult_type_id == 1) obj.clinic_id = null;
        //        query = GetDoctorAvailableTimeingListReqDTO.days_select();
        //        obj.available_id = (await _dp.SelectQuery<long?>(query, obj, Ecom_db)).FirstOrDefault();

        //        obj.available_id = obj.available_id == 0 ? null : obj.available_id;
        //        query = GetDoctorAvailableTimeingListReqDTO.consultation_timings_select();
        //        var data = (await _dp.SelectQuery<dynamic>(query, obj, Ecom_db)).ToList();
        //        return new ResponseDTO(data);

        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }

        //    return new ResponseDTO(false, ErrorMessage);
        //}

        public async Task<ResponseDTO> End_Call_Consultation(End_Call_ConsultationReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.booking_status == "completed")
                {
                    obj.completed_datetime = DateTime.Now;
                    obj.cancelled_reason = null;
                }
                else if (obj.booking_status == "cancelled" || obj.booking_status == "not visitied")
                {
                    obj.cancel_datetime = DateTime.Now;
                    if (obj.booking_status == "cancelled")
                    {
                        obj.cancelled_by = "doctor";
                        if (obj.cancelled_reason == null || obj.cancelled_reason.Trim() == "")
                        {
                            return new ResponseDTO(false, "Enter the Cancelled Reason");
                        }

                    }
                }

                query = End_Call_ConsultationReqDTO.consultation_bookings_update();
                await _dp.Execute(query, obj, Ecom_db);

                if (obj.notes != null && obj.notes.Trim() != "")
                {
                    query = End_Call_ConsultationReqDTO.consultation_notes_select();
                    obj.consultation_notes_id = (await _dp.SelectQuery<long?>(query, obj, Ecom_db)).FirstOrDefault();

                    if (obj.consultation_notes_id == null || obj.consultation_notes_id == 0)
                    {
                        query = End_Call_ConsultationReqDTO.consultation_notes_insert();
                        obj.consultation_notes_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    }
                    else
                    {
                        query = End_Call_ConsultationReqDTO.consultation_notes_update();
                        await _dp.Execute(query, obj, Ecom_db);
                    }
                }

                return new ResponseDTO(true, "Consultation Ended Successfully");
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> Get_15Mins_Upcomming_AppointmentList(Get_15Mins_Upcomming_AppointmentListResDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = Get_15Mins_Upcomming_AppointmentListResDTO.consultation_bookings_select();
                var data = (await _dp.SelectQuery<Get_15Mins_Upcomming_AppointmentListResDTO>(query, obj, Ecom_db)).ToList();
                if (obj.consult_type_id != null)
                {
                    return new ResponseDTO(data.FirstOrDefault());
                }
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }





        #region ERM

        public async Task<ResponseDTO> ERMBookAppointment(Book_appointmentReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.total_amount != (obj.consult_fees + obj.fees + obj.injection_fee + obj.only_antibiotic_or_single_IV_fee + obj.iv_injection_fee + obj.blood_pressure_fee + obj.blood_sugar_fee + obj.dr_home_consultation_fee + obj.diet_consultation_fee + obj.dressing_fee + obj.ecg_fee + obj.nebuliser_fee + obj.pathology_fee + obj.physiotheraphy_consultation_fee + obj.sutures_charges_fee))
                {
                    return new ResponseDTO(false, "Total amount is not matching");
                }

                if ((obj.total_amount - obj.payed_amount) != obj.balance_amount)
                {
                    return new ResponseDTO(false, "Balance amount is not matching");
                }

                if (obj.appointment_id == 0) query = Book_appointmentReqDTO.EMR_book_appointment_insert();
                else query = Book_appointmentReqDTO.EMR_book_appointment_update();
                int c = 0;
                if (obj.appointment_id == 0)
                {
                    c = await _dp.ExecuteAndGetId(query, obj, EMR_db);
                }
                else c = await _dp.Execute(query, obj, EMR_db);

                if (c > 0)
                {
                    if (obj.appointment_id == 0 && obj.appointmentDate.Count > 0)
                    {
                        if (obj.appointmentDate[0].appointment_date != null)
                        {
                            obj.appointmentDate[0].appointment_id = c;
                            obj.appointment_id = c;
                            await ReschedualAppointment(obj.appointmentDate[0]);


                            if (obj.payed_amount == obj.total_amount)
                            {
                                await _dp.Execute(Book_appointmentReqDTO.EMR_appointment_date_UpdatePayementStatus(), obj, EMR_db);
                            }
                        }
                    }

                    return new ResponseDTO(true, ResponseMessage.Booked);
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

        public async Task<ResponseDTO> Consultation_Reminding_Schedular()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                Get_15Mins_Upcomming_AppointmentListResDTO reqobj = new Get_15Mins_Upcomming_AppointmentListResDTO();
                DeviceNotificationRequest notify = new DeviceNotificationRequest();

                query = Consultation_Reminding_SchedularResDTO.consultation_bookings_select();
                var data = (await _dp.SelectQuery<Consultation_Reminding_SchedularResDTO>(query, reqobj, Ecom_db)).ToList();
                if (data != null && data.Count() > 0)
                {
                    foreach (var item in data)
                    {
                        if (item.minutes_remaining == 15 || item.minutes_remaining == 5)
                        {
                            if (item.constult_type == "Online")
                            {
                                #region Patient
                                if (item.patient_phone_no != null && item.patient_phone_no != "")
                                {
                                    ChcReminderClinicAppointmentPatientReqDTO oarp = new ChcReminderClinicAppointmentPatientReqDTO();
                                    oarp.phone_no = item.patient_phone_no;
                                    oarp.patient_name = item.patient_name;
                                    oarp.booking_date = item.booking_datetime != null ? item.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                    oarp.booking_time = DateTime.Today.Add(item.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                    await _iqberrychatService.Chc_Reminder_Online_Appointment_Patient(oarp);

                                    #region Push Notification

                                    if (item.patient_gu_id != null)
                                    {
                                        notify.Title = "💻 Online Appointment Reminder";
                                        notify.Body = $"💻 Vanakkam! Reminder: Your online appointment is today at {oarp.booking_time} with CHC Pharmacy Clinic 🏥. Please check your app for the consultation link and details. 📱";
                                        notify.appName = AppName.pharmacyApp;
                                        notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Date", oarp.booking_date },
                                                        { "Booking Time", oarp.booking_time }
                                                    };
                                        notify.DeviceToken = item.patient_gu_id.ToString();
                                        await _firebaseService.SendToDevice(notify);
                                    }
                                    #endregion
                                }
                                #endregion

                                #region Doctor
                                if (item.doctor_phone_no != null && item.doctor_phone_no != "")
                                {
                                    ChcReminderOnlineAppointmentDoctorReqDTO oard = new ChcReminderOnlineAppointmentDoctorReqDTO();

                                    oard.phone_no = item.doctor_phone_no;
                                    oard.doctor_name = item.doctor_name;
                                    oard.booking_date = item.booking_datetime != null ? item.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                    oard.booking_time = DateTime.Today.Add(item.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                    oard.app_link = AppName.doctor_app_link_android;
                                    await _iqberrychatService.Chc_Reminder_Online_Appointment_Doctor(oard);

                                    if (item.doctor_gu_id != null)
                                    {
                                        notify.Title = "💻 Online Appointment Reminder";
                                        notify.Body = $"💻 Vanakkam, Doctor! Online consultation today at {oard.booking_time} 🌐. Ready to connect? Check your CHC Doctors App! 📱";
                                        notify.appName = AppName.doctorApp;
                                        notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Date", oard.booking_date },
                                                        { "Booking Time", oard.booking_time },
                                                        { "Mode", "Online" },
                                                        { "Patient Name", item.patient_name }
                                                    };
                                        notify.DeviceToken = item.doctor_gu_id.ToString();
                                        await _firebaseService.SendToDevice(notify);
                                    }
                                }
                                #endregion
                            }
                            else
                            {
                                #region Patient
                                if (item.patient_phone_no != null && item.patient_phone_no != "")
                                {
                                    ChcReminderClinicAppointmentPatientReqDTO carp = new ChcReminderClinicAppointmentPatientReqDTO();
                                    carp.phone_no = item.patient_phone_no;
                                    carp.patient_name = item.patient_name;
                                    carp.booking_date = item.booking_datetime != null ? item.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                                    carp.booking_time = DateTime.Today.Add(item.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                    carp.direction_link = item.direction_link;
                                    await _iqberrychatService.Chc_Reminder_Clinic_Appointment_Patient(carp);

                                    if (item.patient_gu_id != null)
                                    {
                                        notify.Title = "⏰ Clinic Appointment Reminder";
                                        notify.Body = $"⏰ Vanakkam! Reminder: Your Clinic appointment is today at {carp.booking_time} with CHC Pharmacy Clinic 🏥. Please check your app. 📱";
                                        notify.appName = AppName.pharmacyApp;
                                        notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Date", carp.booking_date },
                                                        { "Booking Time", carp.booking_time },
                                                        { "Mode", "Clinic" },
                                                        { "Clinic Location", item.direction_link }
                                                    };
                                        notify.DeviceToken = item.patient_gu_id.ToString();
                                        await _firebaseService.SendToDevice(notify);
                                    }
                                }
                                #endregion

                                #region Doctor
                                if (item.doctor_phone_no != null && item.doctor_phone_no != "")
                                {
                                    ChcReminderClinicAppointmentDoctorReqDTO card = new ChcReminderClinicAppointmentDoctorReqDTO();

                                    card.phone_no = item.doctor_phone_no;
                                    card.doctor_name = item.doctor_name;
                                    card.booking_time = DateTime.Today.Add(item.consultation_time).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                                    card.direction_link = AppName.doctor_app_link_android;
                                    await _iqberrychatService.Chc_Reminder_Clinic_Appointment_Doctor(card);

                                    if (item.doctor_gu_id != null)
                                    {
                                        notify.Title = "⏰ Clinic Appointment Reminder";
                                        notify.Body = $"⏰⏰ Vanakkam, Doctor! Reminder: Patient appointment today at {card.booking_time} at CHC Pharmacy Clinic 🏥. Please check the app for details. 📱";
                                        notify.appName = AppName.doctorApp;
                                        notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Time", card.booking_time },
                                                        { "Mode", "Clinic" },
                                                        { "Patient Name", item.patient_name },
                                                        { "Clinic Location", item.direction_link }
                                                    };
                                        notify.DeviceToken = item.doctor_gu_id.ToString();
                                        await _firebaseService.SendToDevice(notify);
                                    }
                                }
                                #endregion


                            }
                        }

                        //if(item.minutes_remaining == 0 && item.status == "Now")
                        //{

                        //}

                        //if(item.minutes_remaining < -1 )
                        //{
                        //    var passed = 1;
                        //}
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

        public async Task<ResponseDTO> ERMReschedulAppointment(AppointmentDateReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (await ReschedualAppointment(obj) > 0)
                {
                    return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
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

        public async Task<int> ReschedualAppointment(AppointmentDateReqDTO obj)
        {
            string query = AppointmentDateReqDTO.EMR_appointment_date_insert();
            return await _dp.Execute(query, obj, EMR_db);
        }



        #endregion
    }
}
