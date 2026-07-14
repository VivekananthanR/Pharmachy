using chc_pharma_API.Common;
using chc_pharma_API.Controllers.Common_manager;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using System.Globalization;

namespace chc_pharma_API.Service.Common_manager
{
    public class ReminderService : IReminderService
    {
        private readonly IQikberrychatService _iqberrychatService;
        private readonly IFirebaseNotificationService _firebaseService;

        public ReminderService(
            IQikberrychatService iqberrychatService,
            IFirebaseNotificationService firebaseService)
        {
            _iqberrychatService = iqberrychatService;
            _firebaseService = firebaseService;
        }

        public async Task<ResponseDTO> ProcessReminder(List<ReminderSchedulerResDTO> data)
        {
            try
            {
                if (data == null || !data.Any()) return new ResponseDTO(true, ResponseMessage.Results_NotFound);

                foreach (var item in data)
                {
                    if (item.minutes_remaining != 15 && item.minutes_remaining != 5)
                        continue;

                    switch (item.consult_type_id)
                    {
                        case 1:
                            await SendConsultationOnline(item);
                            break;

                        case 2:
                            await SendConsultationClinic(item);
                            break;

                        case 3:
                            await SendPhysioHome(item);
                            break;

                        case 4:
                            await SendPhysioClinic(item);
                            break;

                        case 5:
                            await SendPhysioOnline(item);
                            break;
                    }
                }

                return new ResponseDTO(true, "Success");
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                return new ResponseDTO(false, ResponseMessage.Please_Try_Again);
            }
        }

        private async Task SendConsultationOnline(ReminderSchedulerResDTO item)
        {
            DeviceNotificationRequest notify = new DeviceNotificationRequest();

            #region Patient

            if (!string.IsNullOrWhiteSpace(item.patient_phone_no))
            {
                ChcReminderClinicAppointmentPatientReqDTO oarp = new ChcReminderClinicAppointmentPatientReqDTO
                {
                    phone_no = item.patient_phone_no,
                    patient_name = item.patient_name,
                    booking_date = item.booking_datetime?.ToString("dd-MM-yyyy"),
                    booking_time = DateTime.Today.Add(item.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture)
                };

                await _iqberrychatService.Chc_Reminder_Online_Appointment_Patient(oarp);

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
            }
            #endregion

            #region Doctor

            if (!string.IsNullOrWhiteSpace(item.doctor_phone_no))
            {
                ChcReminderOnlineAppointmentDoctorReqDTO oard = new ChcReminderOnlineAppointmentDoctorReqDTO
                {
                    phone_no = item.doctor_phone_no,
                    doctor_name = item.doctor_name,
                    booking_date = item.booking_datetime?.ToString("dd-MM-yyyy"),
                    booking_time = DateTime.Today.Add(item.consultation_time.Value)
                        .ToString("hh:mm tt", CultureInfo.InvariantCulture),
                    app_link = AppName.doctor_app_link_android
                };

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

        private async Task SendConsultationClinic(ReminderSchedulerResDTO item)
        {

            DeviceNotificationRequest notify = new DeviceNotificationRequest();

            #region Patient

            if (item.patient_phone_no != null && item.patient_phone_no != "")
            {
                ChcReminderClinicAppointmentPatientReqDTO carp = new ChcReminderClinicAppointmentPatientReqDTO();
                carp.phone_no = item.patient_phone_no;
                carp.patient_name = item.patient_name;
                carp.booking_date = item.booking_datetime != null ? item.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                carp.booking_time = DateTime.Today.Add(item.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture);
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
                card.booking_time = DateTime.Today.Add(item.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture);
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

        private async Task SendPhysioHome(ReminderSchedulerResDTO item)
        {

            DeviceNotificationRequest notify = new DeviceNotificationRequest();

            #region patient

            if (item.patient_phone_no != null && item.patient_phone_no != "")
            {
                ChcHomeVisitAppointmentsPatientReqDTO oap = new ChcHomeVisitAppointmentsPatientReqDTO();
                oap.phone_no = item.patient_phone_no;
                oap.patient_name = item.patient_name;
                oap.booking_date = item.booking_datetime != null ? item.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                oap.booking_time = DateTime.Today.Add(item.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture);

                await _iqberrychatService.Chc_HomeVisit_Appointments_Patient(oap);

                if (item.patient_gu_id != null)
                {
                    notify.Title = "📅 Appointment Booked - See You Soon!";
                    notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Physiotherapy appointment is confirmed for {oap.booking_date} at {oap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
                    notify.appName = AppName.pharmacyApp;
                    notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Date", oap.booking_date },
                                                        { "Booking Time", oap.booking_time },
                                                        { "Mode", "Home" },
                                                    };
                    notify.DeviceToken = item.patient_gu_id.ToString();
                    await _firebaseService.SendToDevice(notify);
                }
            }
            #endregion

            #region Doctor

            if (!string.IsNullOrEmpty(item.doctor_phone_no))
            {
                var had = new ChcHomeVisitAppointmentsDoctorReqDTO
                {
                    phone_no = item.doctor_phone_no,
                    doctor_name = item.doctor_name,
                    patient_first_name = item.patient_name,
                    patient_last_name = "",
                    booking_date = item.booking_datetime?.ToString("dd-MM-yyyy"),
                    booking_time = DateTime.Today.Add(item.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                    app_link = AppName.doctor_app_link_android
                };
                await _iqberrychatService.Chc_HomeVisit_Appointments_Doctor(had);

                if (item.doctor_gu_id != null)
                {
                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                    {
                        Title = "🩺 New Appointment",
                        Body = $"🩺 Vanakkam, Doctor! New Home Visit appointment: {had.booking_date} at {had.booking_time} 📅. Details available in your CHC Doctors App 📱",
                        appName = AppName.doctorApp,
                        DeviceToken = item.doctor_gu_id.ToString(),
                        Data = new Dictionary<string, string>
                                            {
                                                { "Booking Date",    had.booking_date },
                                                { "Booking Time",    had.booking_time },
                                                { "Mode",            "Home" },
                                                { "Patient Name",    item.patient_name }

                                            }
                    });
                }
            }

            #endregion
        }

        private async Task SendPhysioClinic(ReminderSchedulerResDTO item)
        {
            DeviceNotificationRequest notify = new DeviceNotificationRequest();

            #region Patient
            if (item.patient_phone_no != null && item.patient_phone_no != "")
            {
                ChcOnlineAppointmentsPatientReqDTO cap = new ChcOnlineAppointmentsPatientReqDTO();
                cap.phone_no = item.patient_phone_no;
                cap.patient_name = item.patient_name;
                cap.booking_date = item.booking_datetime != null ? item.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                cap.booking_time = DateTime.Today.Add(item.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture);
                cap.google_location = item.direction_link;

                await _iqberrychatService.Chc_Clinic_Appointments_Patient(cap);

                if (item.patient_gu_id != null)
                {
                    notify.Title = "📅 Appointment Booked - See You Soon!";
                    notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Clinic appointment is confirmed for {cap.booking_date} at {cap.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
                    notify.appName = AppName.pharmacyApp;
                    notify.Data = new Dictionary<string, string>
                                                    {
                                                        { "Booking Date", cap.booking_date },
                                                        { "Booking Time", cap.booking_time },
                                                        { "Mode", "Clinic" },
                                                        { "Clinic Location", item.direction_link }
                                                    };
                    notify.DeviceToken = item.patient_gu_id.ToString();
                    await _firebaseService.SendToDevice(notify);
                }
            }
            #endregion

            #region Doctor 

            if (!string.IsNullOrEmpty(item.doctor_phone_no))
            {
                var cad = new ChcClinicAppointmentsDoctorReqDTO
                {
                    phone_no = item.doctor_phone_no,
                    doctor_name = item.doctor_name,
                    patient_first_name = item.patient_name,
                    patient_last_name = "",
                    booking_date = item.booking_datetime?.ToString("dd-MM--yyyy"),
                    booking_time = DateTime.Today.Add(item.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                    app_link = AppName.doctor_app_link_android,
                    direction_link = item.direction_link,
                };
                await _iqberrychatService.Chc_Clinic_Appointments_Doctor(cad);

                if (item.doctor_gu_id != null)
                {
                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                    {
                        Title = "🩺 New Appointment",
                        Body = $"🩺 Vanakkam, Doctor! New Clinic patient appointment: {cad.booking_date} at {cad.booking_time} 📅. Details available in your CHC Doctors App 📱",
                        appName = AppName.doctorApp,
                        DeviceToken = item.doctor_gu_id.ToString(),
                        Data = new Dictionary<string, string>
                                            {
                                                { "Booking Date",    cad.booking_date },
                                                { "Booking Time",    cad.booking_time },
                                                { "Mode",            "Clinic" },
                                                { "Patient Name",    item.patient_name },
                                                { "Clinic Location", item.direction_link },
                                            }
                    });
                }
            }


            #endregion


        }

        private async Task SendPhysioOnline(ReminderSchedulerResDTO item)
        {
            DeviceNotificationRequest notify = new DeviceNotificationRequest();

            #region Patient 
            if (item.patient_phone_no != null && item.patient_phone_no != "")
            {
                ChcOnlineAppointmentsPatientReqDTO phy_online = new ChcOnlineAppointmentsPatientReqDTO();
                phy_online.phone_no = item.patient_phone_no;
                phy_online.patient_name = item.patient_name;
                phy_online.booking_date = item.booking_datetime != null ? item.booking_datetime.Value.ToString("dd-MM-yyyy") : null;
                phy_online.booking_time = DateTime.Today.Add(item.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture);

                await _iqberrychatService.Chc_Online_Appointments_Patient(phy_online);

                if (item.patient_gu_id != null)
                {
                    notify.Title = "📅 Appointment Booked - See You Soon!";
                    notify.Body = $"📅 Vanakkam! Your CHC Pharmacy Online appointment is confirmed for {phy_online.booking_date} at {phy_online.booking_time} 🏥. All details are available in your CHC Pharmacy App! 📱✨";
                    notify.appName = AppName.pharmacyApp;
                    notify.Data = new Dictionary<string, string>
                                        {
                                            { "Booking Date", phy_online.booking_date },
                                            { "Booking Time", phy_online.booking_time },
                                            { "Mode", "Online" }
                                        };
                    notify.DeviceToken = item.patient_gu_id.ToString();
                    await _firebaseService.SendToDevice(notify);
                }
            }
            #endregion


            #region Doctor


            if (!string.IsNullOrEmpty(item.doctor_phone_no))
            {
                var oad = new ChcOnlineAppointmentsDoctorReqDTO
                {
                    phone_no = item.doctor_phone_no,
                    doctor_name = item.doctor_name,
                    booking_date = item.booking_datetime?.ToString("dd-MM-yyyy"),
                    booking_time = DateTime.Today.Add(item.consultation_time.Value).ToString("hh:mm tt", CultureInfo.InvariantCulture),
                    app_link = AppName.doctor_app_link_android,
                };

                await _iqberrychatService.Chc_Online_Appointments_Doctor(oad);

                if (item.doctor_gu_id != null)
                {
                    await _firebaseService.SendToDevice(new DeviceNotificationRequest
                    {
                        Title = "🩺 New Appointment",
                        Body = $"🩺 Vanakkam, Doctor! New Online patient appointment: {oad.booking_date} at {oad.booking_time} 📅. Details available in your CHC Doctors App 📱",
                        appName = AppName.doctorApp,
                        DeviceToken = item.doctor_gu_id.ToString(),
                        Data = new Dictionary<string, string>
                                            {
                                                { "Booking Date",    oad.booking_date },
                                                { "Booking Time",    oad.booking_time },
                                                { "Mode",            "Online" },
                                                { "Patient Name",    item.patient_name }
                                            }
                    });
                }
            }
            #endregion

        }
    }
}
