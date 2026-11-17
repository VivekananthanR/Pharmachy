using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IDapper;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace chc_pharma_API.Service.Common_manager
{
    public class QikberrychatService : IQikberrychatService
    {

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;

        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        private readonly IHttpClientFactory _httpClientFactory;

        public QikberrychatService(IDapperSqlService dp, IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _dp = dp;
            _config = config;

            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ResponseDTO> Chc_Welcom_Message(WelcomeMessageReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "welcome_msg";
                whatsappBasicReqDTO.bodyParameters = parameters;


                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion

                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173838812988016"; //CHC Welcome msg
                sMSReqDTO.message = "Vanakkam and welcome to CHC Pharmacy! Enjoy authentic medicine, essentials, free home delivery, CHC Coins on purchases and more!";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Otp_For_Logging(ChcOtpForLoggingReqDTO obj)
        {
            try
            {

                #region Whatsapp API calling

                List<Parameter> bodyparameters = new List<Parameter>();
                bodyparameters.Add(new Parameter { type = "text", text = obj.otp.ToString() });


                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "otp_for_logging"; ;
                whatsappBasicReqDTO.bodyParameters = bodyparameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173838787487103"; //CHC Welcome msg
                sMSReqDTO.message = $"Vanakkam! The OTP is {obj.otp} for logging in to your CHC Pharmacy account. Do NOT share it with anyone.";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Chc_Place_Order_To_Patient(ChcPlaceOrderPatientReqDTO obj)
        {
            try
            {
                #region Whatsapp API Calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.order_id.ToString() });
                parameters.Add(new Parameter { type = "text", text = "+91 74-3003-3003" });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "order_placed_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion

                #region SMS API Calling
                //SMSReqDTO sMSReqDTO = new SMSReqDTO();
                //sMSReqDTO.to = "+91" + obj.phone_no;
                //sMSReqDTO.template_id = "";
                //sMSReqDTO.message = $"Vanakkam {obj.patient_name}! Your order #{obj.order_id} has been placed successfully with CHC Pharmacy. Call 74-3003-3003 for assistance.";

                //await SMSMessageCallAPI(sMSReqDTO);
                #endregion
                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Chc_Place_Order_To_Clinic(ChcPlaceOrderPatientReqDTO obj)
        {
            try
            {
                #region Whatsapp API Calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = "#" + obj.order_id });
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.order_date?.ToString("dd-MM-yyyy HH:mm tt", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.phone_no });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.wp_number;
                whatsappBasicReqDTO.template_name = "branch_new_order_received_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion
                #region SMS API Calling
                //SMSReqDTO sMSReqDTO = new SMSReqDTO();
                //sMSReqDTO.to = "+91" + obj.phone_no;
                //sMSReqDTO.template_id = "";
                //sMSReqDTO.message = $"Vanakkam {obj.clinic_name}! Your order #{obj.order_id} has been placed successfully with CHC Pharmacy. Call 74-3003-3003 for assistance.";

                //await SMSMessageCallAPI(sMSReqDTO);

                #endregion
                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Chc_Order_Confirmation(ChcOrderConfirmationReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = "#" + obj.order_id });
                parameters.Add(new Parameter { type = "text", text = obj.deliveryed_by.ToUpper() });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "order_confirmation";
                whatsappBasicReqDTO.bodyParameters = parameters;


                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173838828906238"; //CHC Welcome msg
                sMSReqDTO.message = $"Vanakkam! Your order number #{obj.order_id} from CHC Pharmacy is confirmed and will be delivered by {obj.deliveryed_by}. Call 74-3003-3003 for assistance.";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> DeliveryBoy_Order_Assigned(DeliveryBoyOrderReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                string address = string.Join(" ", new[]
                {
                    obj.house_no_and_name,
                    obj.street_name,
                    obj.area_name,
                    obj.city,
                    obj.postal_code
                }.Where(x => !string.IsNullOrWhiteSpace(x)));

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "Text", text = obj.delivery_boy_name.ToUpper() });
                parameters.Add(new Parameter { type = "Text", text = obj.order_id.ToString() });
                parameters.Add(new Parameter { type = "Text", text = obj.clinic_location.ToUpper() });
                parameters.Add(new Parameter { type = "Text", text = obj.patient_name.ToUpper() });

                parameters.Add(new Parameter { type = "Text", text = address });
                parameters.Add(new Parameter { type = "Text", text = obj.patient_number.ToUpper() });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "delivery_partner_order_assigned_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion

                #region SMS API Calling

                //SMSReqDTO sMSReqDTO = new SMSReqDTO();
                //sMSReqDTO.to = "+91" + obj.phone_no;
                //sMSReqDTO.template_id = "";
                //sMSReqDTO.message = $"Vanakkam {obj.delivery_boy_name},A new medicine order (Order ID: {obj.order_id}) has been assigned to you.Patient: {obj.patient_name}.Pickup Clinic: {obj.clinic_name}, {obj.clinic_location}.Please collect and deliver the order.";

                //await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Dispatch_Confirmation(ChcDispatchConfirmationReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = "#" + obj.order_id });
                parameters.Add(new Parameter { type = "text", text = obj.deliveryed_by.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = "#" + obj.otp });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "dispatch_confirm";
                whatsappBasicReqDTO.bodyParameters = parameters;


                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107174625680023723";
                sMSReqDTO.message = $"Vanakkam! Your order number #{obj.order_id} from CHC Pharmacy has been dispatched and will be delivered by {obj.deliveryed_by.ToUpper()} and Your Delivery Authentication Code (DAC) #{obj.otp}.See you soon!";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Delivery_Confirmation(ChcDeliveryConfirmationReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = "#" + obj.order_id });
                parameters.Add(new Parameter { type = "text", text = obj.delivery_address });
                parameters.Add(new Parameter { type = "text", text = obj.google_review_link });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "order_delivery_confirm";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion


                #region SMS API Calling

                if (obj.delivery_address.Length > 29)
                {
                    obj.delivery_address = obj.delivery_address.Substring(0, 25) + "...";
                }

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107174670440119201"; //CHC Welcome msg
                sMSReqDTO.message = $"Vanakkam! Your order number #{obj.order_id} from CHC Pharmacy is delivered (to {obj.delivery_address}). Please rate and review us: {obj.google_review_link}";
                sMSReqDTO.shorten_url = "1";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Customer_Product_Readiness(ChcDeliveryConfirmationReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = "" + obj.order_id });
                parameters.Add(new Parameter { type = "text", text = obj.google_review_link });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "customer_notification_product_readiness";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                //if(obj.delivery_address.Length > 29)
                //{
                //    obj.delivery_address = obj.delivery_address.Substring(0, 25)+"...";
                //}

                //SMSReqDTO sMSReqDTO = new SMSReqDTO();
                //sMSReqDTO.to = "+91" + obj.phone_no;
                //sMSReqDTO.template_id = "1107174670440119201"; //CHC Welcome msg
                //sMSReqDTO.message = $"Vanakkam! Your order number #{obj.order_id} from CHC Pharmacy is delivered (to {obj.delivery_address}). Please rate and review us: {obj.google_review_link}";
                //sMSReqDTO.shorten_url = "1";

                //await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Invoice_For_Patient(ChcInvoiceForPatientReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> headerparameters = new List<Parameter>();
                headerparameters.Add(new Parameter { type = "document", document = new Document { link = obj.invoice_link, filename = obj.file_name } });


                List<Parameter> bodyparameters = new List<Parameter>();
                bodyparameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                bodyparameters.Add(new Parameter { type = "text", text = "#" + obj.order_id });


                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "bill_for_walk_in_patient";
                whatsappBasicReqDTO.headerParameters = headerparameters;
                whatsappBasicReqDTO.bodyParameters = bodyparameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion



                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Online_Appointments_Patient(ChcOnlineAppointmentsPatientReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> bodyparameters = new List<Parameter>();
                bodyparameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                bodyparameters.Add(new Parameter { type = "text", text = obj.specility_type.ToUpper() });
                bodyparameters.Add(new Parameter { type = "text", text = obj.booking_date });
                bodyparameters.Add(new Parameter { type = "text", text = obj.booking_time });


                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "online_appointments";
                whatsappBasicReqDTO.bodyParameters = bodyparameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion

                #region SMS API Calling

                //SMSReqDTO sMSReqDTO = new SMSReqDTO();
                //sMSReqDTO.to = "+91" + obj.phone_no;
                //sMSReqDTO.template_id = "1107173838925980338"; //CHC Welcome msg
                //sMSReqDTO.message = $"Vanakkam! Your appointment at CHC Pharmacy Clinic is confirmed for {obj.booking_date} at {obj.booking_time}. Directions: {obj.google_location}";

                //await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }



        public async Task<ResponseDTO> Chc_Clinic_Appointments_Patient(ChcOnlineAppointmentsPatientReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.specility_type.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time });
                parameters.Add(new Parameter { type = "text", text = obj.google_location });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "clinic_appointment_patient";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173838925980338"; //CHC Welcome msg
                sMSReqDTO.message = $"Vanakkam! Your appointment at CHC Pharmacy Clinic is confirmed for {obj.booking_date} at {obj.booking_time}. Directions: {obj.google_location}";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Online_Appointments_Doctor(ChcOnlineAppointmentsDoctorReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time });
                parameters.Add(new Parameter { type = "text", text = obj.app_link });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "online_appointment_doctor";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173839226570831"; //CHC Welcome msg
                sMSReqDTO.message = $"Vanakkam! You have a new online appointment for {obj.booking_date} at {obj.booking_time}. Manage your appointments in the CHC Pharmacy Doctors App.";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Clinic_Appointments_Doctor(ChcClinicAppointmentsDoctorReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_first_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_last_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time });
                parameters.Add(new Parameter { type = "text", text = obj.app_link });
                parameters.Add(new Parameter { type = "text", text = obj.direction_link });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "clinic_appointment_doctor";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173839215515235";
                sMSReqDTO.message = $"Vanakkam! You have a new appointment at CHC Pharmacy Clinic for {obj.booking_date} at {obj.booking_time}. Manage appointment in the CHC Pharmacy Doctors App.";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Chc_Clinic_Appointments(ChcPhysioClinicApoinmentReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling
                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.consult_type.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.clinic_area_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_number.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.specialty_type.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time?.ToString("hh:mm tt", CultureInfo.InvariantCulture) });


                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.wp_number;
                whatsappBasicReqDTO.template_name = "doctor_appointment_booking_v3";
                whatsappBasicReqDTO.bodyParameters = parameters;
                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Chc_HomeVisit_Appointments_Patient(ChcHomeVisitAppointmentsPatientReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> bodyparameters = new List<Parameter>();
                bodyparameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                bodyparameters.Add(new Parameter { type = "text", text = obj.specility_type.ToUpper() });
                bodyparameters.Add(new Parameter { type = "text", text = obj.booking_date });
                bodyparameters.Add(new Parameter { type = "text", text = obj.booking_time });
                bodyparameters.Add(new Parameter { type = "text", text = obj.house_no_and_name });
                bodyparameters.Add(new Parameter { type = "text", text = obj.city });
                bodyparameters.Add(new Parameter { type = "text", text = obj.postal_code });
                bodyparameters.Add(new Parameter { type = "text", text = obj.landmark });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "homevisit_appointments_patient";
                whatsappBasicReqDTO.bodyParameters = bodyparameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion

                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "";
                sMSReqDTO.message = $"";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion


                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_HomeVisit_Appointments_Doctor(ChcHomeVisitAppointmentsDoctorReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> bodyparameters = new List<Parameter>();
                bodyparameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                bodyparameters.Add(new Parameter { type = "text", text = obj.patient_first_name.ToUpper() });
                bodyparameters.Add(new Parameter { type = "text", text = obj.booking_date });
                bodyparameters.Add(new Parameter { type = "text", text = obj.booking_time });
                bodyparameters.Add(new Parameter { type = "text", text = obj.house_no_and_name });
                bodyparameters.Add(new Parameter { type = "text", text = obj.city });
                bodyparameters.Add(new Parameter { type = "text", text = obj.postal_code });
                bodyparameters.Add(new Parameter { type = "text", text = obj.landmark });
                bodyparameters.Add(new Parameter { type = "text", text = obj.app_link });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "homevisit_appointments_doctor";
                whatsappBasicReqDTO.bodyParameters = bodyparameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion

                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "";
                sMSReqDTO.message = $"";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Physio_Home_Appoinment_Doctor(ChcPhysioHomeAppoinmentDoctorDTO obj)
        {

            try
            {
                string address = string.Join(" ", new[]
                {
                    obj.house_no_and_name,
                    obj.street_name,
                    obj.area_name,
                    obj.city,
                    obj.postal_code
                }.Where(x => !string.IsNullOrWhiteSpace(x)));
                #region Whatsapp API calling
                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = address });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time?.ToString("hh:mm tt", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.app_link });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "physiotherapy_home_appointment_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion
                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Physio_Clinic_Appointments_Doctor(ChcPhysioCliniAppoinmentDoctorReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling
                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time?.ToString("hh:mm tt", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.app_link });
                //parameters.Add(new Parameter { type = "text", text = obj.area_name });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "physiotherapy_clinic_appointment_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;
                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion
                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Chc_Physio_Clinic_Appointments(ChcPhysioClinicApoinmentReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling
                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.consult_type.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.clinic_area_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_number.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.specialty_type.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time?.ToString("hh:mm tt", CultureInfo.InvariantCulture) });


                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.wp_number;
                whatsappBasicReqDTO.template_name = "physiotherapy_appointment_booking_v3";
                whatsappBasicReqDTO.bodyParameters = parameters;
                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Physio_Online_Appointments_Doctor(ChcPhysioCliniAppoinmentDoctorReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling
                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time?.ToString("hh:mm tt", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.app_link });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "physiotherapy_online_appointment_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;
                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion
                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Chc_Physio_Home_Appoinment_Patient(ChcPhysioCliniAppoinmentDoctorReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling
                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.doctor_number });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time?.ToString("hh:mm tt", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = "+91" + "74-3004-3004" });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "home_physiotherapy_assignment_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;
                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion
                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);

        }

        public async Task<ResponseDTO> Chc_Reminder_Clinic_Appointment_Patient(ChcReminderClinicAppointmentPatientReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time });
                parameters.Add(new Parameter { type = "text", text = obj.direction_link });


                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "reminder_clinic_appointment_patient";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion


                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Reminder_Online_Appointment_Patient(ChcReminderClinicAppointmentPatientReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "reminder_online_appointment_patient";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173839373504051";
                sMSReqDTO.message = $"Vanakkam! You have an online appointment today with our {obj.booking_date} at {obj.booking_time}. Please be available for the call at the scheduled time. See you soon! - CHC Pharmacy";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        //public async Task<ResponseDTO> Chc_Reminder_HomeVisit_Appointment_Patient(ChcReminderHomeVisitAppointmentPatientReqDTO obj)
        //{
        //    try
        //    {
        //        #region Whatsapp API calling
        //        List<Parameter> parameters = new List<Parameter>();
        //        parameters.Add(new Parameter { type = "text", text = obj.patient_name });
        //        parameters.Add(new Parameter { type = "text", text = obj.booking_date });
        //        parameters.Add(new Parameter { type = "text", text = obj.booking_time });
        //        WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
        //        whatsappBasicReqDTO.phone_no = obj.phone_no;
        //        whatsappBasicReqDTO.template_name = "reminder_homevisit_appointment_patient";
        //        whatsappBasicReqDTO.bodyParameters = parameters;
        //        await WhatsappMessageCallAPI(whatsappBasicReqDTO);
        //        #endregion

        //        #region SMS API Calling
        //        SMSReqDTO sMSReqDTO = new SMSReqDTO();
        //        sMSReqDTO.to = "+91" + obj.phone_no;
        //        sMSReqDTO.template_id = "1107173839384569647";
        //        sMSReqDTO.message = $"Vanakkam! You have a home visit appointment today with our doctor on {obj.booking_date} at {obj.booking_time}. Please be available for the visit at the scheduled time. See you soon! - CHC Pharmacy";

        //        await SMSMessageCallAPI(sMSReqDTO);
        //        #endregion
        //        return new ResponseDTO(true, ResponseMessage.Success);
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }
        //    return new ResponseDTO(false, ErrorMessage);
        //}

        public async Task<ResponseDTO> Chc_Reminder_Online_Appointment_Doctor(ChcReminderOnlineAppointmentDoctorReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time });
                parameters.Add(new Parameter { type = "text", text = obj.app_link });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "online_appointment_reminder_doctor";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173866794188978";
                sMSReqDTO.message = $"Vanakkam, doctor, you have an online appointment today {obj.booking_date} at {obj.booking_time}. Please see details in the CHC Pharmacy Doctors App.";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Reminder_Clinic_Appointment_Doctor(ChcReminderClinicAppointmentDoctorReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time });
                parameters.Add(new Parameter { type = "text", text = obj.direction_link });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "clinic_appointment_reminder_doctor";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173866765099831";
                sMSReqDTO.message = $"Vanakkam, doctor, you have an appointment today at CHC Pharmacy Clinic at {obj.booking_time}. Please see details in the CHC Pharmacy Doctors App.";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        //public async Task<ResponseDTO> Chc_Reminder_HomeVisit_Appointment_Doctor(ChcReminderHomeVisitAppointmentDoctorReqDTO obj)
        //{
        //    try
        //    {
        //        #region Whatsapp API calling

        //        List<Parameter> parameters = new List<Parameter>();
        //        parameters.Add(new Parameter { type = "text", text = obj.doctor_name });
        //        parameters.Add(new Parameter { type = "text", text = obj.booking_time });
        //        parameters.Add(new Parameter { type = "text", text = obj.app_link });
        //        WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
        //        whatsappBasicReqDTO.phone_no = obj.phone_no;
        //        whatsappBasicReqDTO.template_name = "homevisit_appointment_reminder_doctor";
        //        whatsappBasicReqDTO.bodyParameters = parameters;

        //        await WhatsappMessageCallAPI(whatsappBasicReqDTO);

        //        #endregion

        //        #region SMS API Calling

        //        SMSReqDTO sMSReqDTO = new SMSReqDTO();
        //        sMSReqDTO.to = "+91" + obj.phone_no;
        //        sMSReqDTO.template_id = "";
        //        sMSReqDTO.message = $"Vanakkam, doctor, you have a home visit appointment scheduled for today at {obj.booking_time}. Please see details in the CHC Pharmacy Doctors App.";

        //        await SMSMessageCallAPI(sMSReqDTO);

        //        #endregion

        //        return new ResponseDTO(true, ResponseMessage.Success);

        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }
        //    return new ResponseDTO(false, ErrorMessage);
        //}

        public async Task<ResponseDTO> Chc_Appointment_Canceled_To_Patient(ChcAppointmentCanceledToPatientReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.speciality_type.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "appointment_cancel_patient";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion


                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Appointment_Canceled_To_Doctor(ChcAppointmentCanceledToDoctorReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.doctor_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.constult_type.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.booking_date });
                parameters.Add(new Parameter { type = "text", text = obj.booking_time });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "appointment_cancel_dr";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173866818942681";
                sMSReqDTO.message = $"Vanakkam, doctor, your patient has cancelled the {obj.constult_type.ToUpper()} appointment scheduled for {obj.booking_date} at {obj.booking_time}. Please see the app for details. - CHC Pharmacy.";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Coin_Credit(Chc_Coin_CreditReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.no_coins_credit });
                parameters.Add(new Parameter { type = "text", text = "#" + obj.order_id });
                parameters.Add(new Parameter { type = "text", text = obj.total_balance });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "chc_coin_credit";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173866839237175";
                sMSReqDTO.message = $"Vanakkam! Your CHC Pharmacy account has been credited with {obj.no_coins_credit} CHC Coins for your purchase (order no. #{obj.order_id}). Your new balance is {obj.total_balance}.";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Payment_Confirm(Chc_Payment_ConfirmReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.amount });
                parameters.Add(new Parameter { type = "text", text = obj.payment_type.ToUpper() });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "payment_confirm";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Coins_Redemption(Chc_Coins_RedemptionReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.redeemed_coins });
                parameters.Add(new Parameter { type = "text", text = "#" + obj.order_id });
                parameters.Add(new Parameter { type = "text", text = obj.total_balance });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.phone_no;
                whatsappBasicReqDTO.template_name = "chc_coins_redemption";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion


                #region SMS API Calling

                SMSReqDTO sMSReqDTO = new SMSReqDTO();
                sMSReqDTO.to = "+91" + obj.phone_no;
                sMSReqDTO.template_id = "1107173866848825751";
                sMSReqDTO.message = $"Vanakkam! You have redeemed {obj.redeemed_coins} CHC Coins on your purchase (order number #{obj.order_id}). Your new balance is {obj.total_balance}.";

                await SMSMessageCallAPI(sMSReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> CHC_Prescription_Upload_To_Clinic(Chc_Prescrioption_ReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_number });
                parameters.Add(new Parameter { type = "text", text = obj.upload_datetime?.ToString("dd-MM-yyyy hh:mm tt", CultureInfo.InvariantCulture) });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();

                whatsappBasicReqDTO.phone_no = obj.wb_number;
                whatsappBasicReqDTO.template_name = "clinic_new_prescription_alert_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Lab_Test_Appoinment_To_Clinic(Chc_Clinic_Lab_AppoinmentReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.clinic_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_number });
                parameters.Add(new Parameter { type = "text", text = obj.lab_test_name });
                parameters.Add(new Parameter { type = "text", text = obj.lab_test_date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.lab_test_time?.ToString("hh:mm tt", CultureInfo.InvariantCulture) });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.wb_number;
                whatsappBasicReqDTO.template_name = "clinic_lab_test_appointment_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Chc_Lab_Test_Appoinment_To_Home(Chc_Clinic_Lab_AppoinmentReqDTO obj)
        {
            try
            {
                string address = string.Join(" ", new[]
                {
                    obj.house_no_and_name,
                    obj.street_name,
                    obj.area_name,
                    obj.city,
                    obj.postal_code
                }.Where(s => !string.IsNullOrEmpty(s)));

                #region Whatsapp API calling

                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.patient_number });
                parameters.Add(new Parameter { type = "text", text = obj.lab_test_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.lab_test_date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.lab_test_time?.ToString("hh:mm tt", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = address });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.wb_number;
                whatsappBasicReqDTO.template_name = "home_lab_test_appointment_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);

                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> Chc_Lab_Test_Appoinment_To_Patient(Chc_Clinic_Lab_AppoinmentReqDTO obj)
        {
            try
            {
                #region Whatsapp API calling
                List<Parameter> parameters = new List<Parameter>();
                parameters.Add(new Parameter { type = "text", text = obj.patient_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.lab_test_name.ToUpper() });
                parameters.Add(new Parameter { type = "text", text = obj.lab_test_date?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) });
                parameters.Add(new Parameter { type = "text", text = obj.lab_test_time?.ToString("hh:mm tt", CultureInfo.InvariantCulture) });

                WhatsappBasicReqDTO whatsappBasicReqDTO = new WhatsappBasicReqDTO();
                whatsappBasicReqDTO.phone_no = obj.patient_number;
                whatsappBasicReqDTO.template_name = "new_lab_test_appointment_booking_v1";
                whatsappBasicReqDTO.bodyParameters = parameters;

                await WhatsappMessageCallAPI(whatsappBasicReqDTO);
                #endregion

                return new ResponseDTO(true, ResponseMessage.Success);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        #region Whatsapp API Method
        public async Task<WhatsappResDTO> WhatsappMessageCallAPI(WhatsappBasicReqDTO obj)
        {
            string query = string.Empty;
            try
            {
                List<Component> components = new List<Component>();

                if (obj.headerParameters != null && obj.headerParameters.Count() > 0)
                {
                    components.Add(new Component { type = "header", parameters = obj.headerParameters });
                }
                if (obj.bodyParameters != null && obj.bodyParameters.Count() > 0)
                {
                    components.Add(new Component { type = "body", parameters = obj.bodyParameters });

                }

                Template template = new Template();
                template.name = obj.template_name;
                template.language = "en";
                template.components = components;

                WhatsappReqDTO whatsappReqDTO = new WhatsappReqDTO();

                whatsappReqDTO.to_contact = "+91" + obj.phone_no;
                whatsappReqDTO.type = "template";
                whatsappReqDTO.template = template;




                var client = _httpClientFactory.CreateClient();

                var jsonRequestBody = JsonSerializer.Serialize(whatsappReqDTO);


                var content = new StringContent(jsonRequestBody, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Add("QIKCHAT-API-KEY", _config["Qikberrychat:QIKCHAT-API-KEY"]);


                var apiUrl = "https://api.qikchat.in/v1/messages";
                var response = await client.PostAsync(apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();

                    var tokenResponse = JsonSerializer.Deserialize<WhatsappResDTO>(responseBody);

                    if (tokenResponse != null && tokenResponse.status && tokenResponse.data != null)
                    {
                        return new WhatsappResDTO(tokenResponse.data);
                    }

                    return new WhatsappResDTO(false, ResponseMessage.Failed);
                }
                else
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    return new WhatsappResDTO(false, "API call failed: " + errorResponse);
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new WhatsappResDTO(false, ErrorMessage);
        }
        #endregion

        #region SMS API Method
        public async Task<SMSResDTO> SMSMessageCallAPI(SMSReqDTO obj)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var jsonRequestBody = JsonSerializer.Serialize(obj);
                var content = new StringContent(jsonRequestBody, Encoding.UTF8, "application/json");

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _config["Qikberrychat:Bearer-Token"]);

                var apiUrl = "https://rest.qikberry.ai/v1/sms/messages";
                var response = await client.PostAsync(apiUrl, content);
                var responseBody = await response.Content.ReadAsStringAsync();


                if (response.IsSuccessStatusCode)
                {
                    var tokenResponse = JsonSerializer.Deserialize<SMSResDTO>(responseBody);

                    if (tokenResponse != null && tokenResponse.error == null)
                    {
                        return tokenResponse; // ✅ Successfully parsed response
                    }
                    return new SMSResDTO("false", new Error { to = "Unexpected API response" });
                }
                else
                {
                    return new SMSResDTO("false", new Error { to = "API call failed: " + responseBody });
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                return new SMSResDTO("false", new Error { to = ResponseMessage.Please_Try_Again });
            }
        }



        #endregion




    }
}
