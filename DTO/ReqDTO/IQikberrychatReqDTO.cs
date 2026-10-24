namespace chc_pharma_API.DTO.ReqDTO
{
    public class IQikberrychatReqDTO
    {
    }

    public class WelcomeMessageReqDTO
    {
        public string patient_name { get; set; }
        public string phone_no { get; set; }
    }

    public class ChcOtpForLoggingReqDTO
    {
        public int? otp { get; set; }
        public string phone_no { get; set; }
    }
    public class ChcPlaceOrderPatientReqDTO
    {
        public string? phone_no { get; set; }
        public string? wp_number { get; set; }
        public string patient_name { get; set; }
        public long order_id { get; set; }
        public DateTime? order_date { get; set; }
    }

    //public class ClinicOrderMessageReqDTO
    //{
    //    public string phone_no { get; set; }
    //    public string clinic_name { get; set; }
    //    public string area_name { get; set; }
    //    public long order_id { get; set; }
    //}


    public class ChcOrderConfirmationReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string order_id { get; set; }
        public string deliveryed_by { get; set; }
    }
    public class DeliveryBoyOrderReqDTO
    {
        public string phone_no { get; set; }
        public string delivery_boy_name { get; set; }
        public string patient_name { get; set; }
        public string patient_number { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string postal_code { get; set; }

        public long order_id { get; set; }
        public string clinic_location { get; set; }
    }

    public class ChcDispatchConfirmationReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string order_id { get; set; }
        public string otp { get; set; }
        public string deliveryed_by { get; set; }
    }



    public class ChcDeliveryConfirmationReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string order_id { get; set; }
        public string delivery_address { get; set; }
        public string google_review_link { get; set; }
    }



    public class ChcInvoiceForPatientReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string order_id { get; set; }
        public string invoice_link { get; set; }
        public string file_name { get; set; }
    }


    public class ChcOnlineAppointmentsPatientReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string specility_type { get; set; }
        public string package_name { get; set; }
        public string booking_date { get; set; }
        public string booking_time { get; set; }
        public string? google_location { get; set; }
    }

    public class ChcOnlineAppointmentsDoctorReqDTO
    {
        public string phone_no { get; set; }
        public string doctor_name { get; set; }
        public string booking_date { get; set; }
        public string booking_time { get; set; }
        public string? app_link { get; set; }
    }

    public class ChcClinicAppointmentsDoctorReqDTO
    {
        public string phone_no { get; set; }
        public string doctor_name { get; set; }
        public string patient_first_name { get; set; }
        public string patient_last_name { get; set; }
        public string booking_date { get; set; }
        public string booking_time { get; set; }
        public string? app_link { get; set; }
        public string direction_link { get; set; }
    }

    // Home Visit — Patient (address extra)
    public class ChcHomeVisitAppointmentsPatientReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string specility_type { get; set; }
        public string package_name { get; set; }
        public string booking_date { get; set; }
        public string booking_time { get; set; }
        public string? house_no_and_name { get; set; }
        public string? street_name { get; set; }
        public string? city { get; set; }
        public string? postal_code { get; set; }
        public string? landmark { get; set; }
    }

    // Home Visit — Doctor
    public class ChcHomeVisitAppointmentsDoctorReqDTO
    {
        public string phone_no { get; set; }
        public string doctor_name { get; set; }
        public string patient_first_name { get; set; }
        public string patient_last_name { get; set; }
        public string booking_date { get; set; }
        public string booking_time { get; set; }
        public string? app_link { get; set; }
        public string? house_no_and_name { get; set; }
        public string? street_name { get; set; }
        public string? city { get; set; }
        public string? postal_code { get; set; }
        public string? landmark { get; set; }
    }

    public class ChcPhysioHomeAppoinmentDoctorDTO
    {
        public string phone_no { get; set; }
        public string doctor_name { get; set; }
        public string patient_name { get; set; }
        public DateTime? booking_date { get; set; }
        public DateTime? booking_time { get; set; }
        public string? app_link { get; set; }
        public string? house_no_and_name { get; set; }
        public string? street_name { get; set; }
        public string? area_name { get; set; }
        public string? city { get; set; }
        public string? postal_code { get; set; }
    }

    public class ChcPhysioCliniAppoinmentDoctorReqDTO
    {
        public string phone_no { get; set; }
        public string doctor_name { get; set; }
        public string? doctor_number { get; set; }
        public string patient_name { get; set; }
        public DateTime? booking_date { get; set; }
        public DateTime? booking_time { get; set; }
        public string? app_link { get; set; }
        public string? area_name { get; set; }
        public string? direction_link { get; set; }

    }

    public class ChcPhysioClinicApoinmentReqDTO
    {
        public long clinic_id { get; set; }
        public string wp_number { get; set; }
        public string clinic_area_name { get; set; }
        public string patient_name { get; set; }
        public string patient_number { get; set; }
        public DateTime? booking_date { get; set; }
        public DateTime? booking_time { get; set; }
        public string doctor_name { get; set; }
        public string? specialty_type { get; set; }
        public string? consult_type { get; set; }
    }


    public class ChcReminderClinicAppointmentPatientReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string booking_date { get; set; }
        public string? booking_time { get; set; }
        public string direction_link { get; set; }
    }

    public class ChcReminderOnlineAppointmentDoctorReqDTO
    {
        public string phone_no { get; set; }
        public string doctor_name { get; set; }
        public string booking_date { get; set; }
        public string booking_time { get; set; }
        public string app_link { get; set; }
    }


    public class ChcReminderClinicAppointmentDoctorReqDTO
    {
        public string phone_no { get; set; }
        public string doctor_name { get; set; }
        public string booking_time { get; set; }
        public string direction_link { get; set; }
    }


    public class ChcAppointmentCanceledToPatientReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string speciality_type { get; set; }
        public string booking_date { get; set; }
        public string booking_time { get; set; }
    }


    public class ChcAppointmentCanceledToDoctorReqDTO
    {
        public string phone_no { get; set; }
        public string doctor_name { get; set; }
        public string patient_name { get; set; }
        public string constult_type { get; set; }
        public string booking_date { get; set; }
        public string booking_time { get; set; }
    }


    public class Chc_Coin_CreditReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string no_coins_credit { get; set; }
        public string order_id { get; set; }
        public string total_balance { get; set; }
    }
    public class Chc_Payment_ConfirmReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string amount { get; set; }
        public string payment_type { get; set; }
    }
    public class Chc_Coins_RedemptionReqDTO
    {
        public string phone_no { get; set; }
        public string patient_name { get; set; }
        public string redeemed_coins { get; set; }
        public string order_id { get; set; }
        public string total_balance { get; set; }
    }


    public class Chc_Prescrioption_ReqDTO
    {
        public string patient_name { get; set; }
        public string patient_number { get; set; }
        public DateTime? upload_datetime { get; set; }

        public string wb_number { get; set; }
    }

    public class Chc_Clinic_Lab_AppoinmentReqDTO
    {
        public string clinic_name { get; set; }
        public string wb_number { get; set; }
        public string patient_name { get; set; }
        public string patient_number { get; set; }
        public string? lab_test_name { get; set; }
        public DateTime? lab_test_date { get; set; }
        public DateTime? lab_test_time { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string postal_code { get; set; }

    }


    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Component
    {
        public string type { get; set; }
        public List<Parameter> parameters { get; set; }
    }

    public class Document
    {
        public string link { get; set; }
        public string filename { get; set; }
    }

    public class Image
    {
        public string link { get; set; }
    }

    public class Parameter
    {
        public string type { get; set; }
        public string? text { get; set; }
        public Image? image { get; set; }
        public Video? video { get; set; }
        public Document? document { get; set; }
    }

    public class WhatsappReqDTO
    {
        public string to_contact { get; set; }
        public string type { get; set; }
        public Template template { get; set; }
    }

    public class Template
    {
        public string name { get; set; }
        public string language { get; set; }
        public List<Component> components { get; set; }
    }

    public class Video
    {
        public string link { get; set; }
    }


    public class WhatsappBasicReqDTO
    {
        public string phone_no { get; set; }
        public string template_name { get; set; }
        public List<Parameter> bodyParameters { get; set; }
        public List<Parameter>? headerParameters { get; set; }
    }



    public class WhatsappResDTO
    {
        public bool status { get; set; }
        public string message { get; set; }
        public List<WhatsappMessageData> data { get; set; }

        public WhatsappResDTO() { }

        public WhatsappResDTO(bool Status, string Message = "")
        {
            status = Status;
            message = Message;
            data = new List<WhatsappMessageData>();
        }

        public WhatsappResDTO(List<WhatsappMessageData> Data)
        {
            status = true;
            message = "Success";
            data = Data;
        }
    }

    public class WhatsappMessageData
    {
        public string Id { get; set; }
        public string Channel { get; set; }
        public string From { get; set; }
        public string Recipient { get; set; }
        public double Credits { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
    }


    public class SMSReqDTO
    {
        public string to { get; set; }
        public string sender { get; set; } = "CHCPHY";
        public string service { get; set; } = "SI";
        public string template_id { get; set; }
        public string message { get; set; }
        public string? shorten_url { get; set; } = "0";
    }


    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Datum
    {
        public string message_id { get; set; }
        public string mobile { get; set; }
        public int length { get; set; }
        public int units { get; set; }
        public double charges { get; set; }
    }

    public class Error
    {
        public string to { get; set; }
    }

    public class SMSResDTO
    {
        public string message { get; set; }
        public Error? error { get; set; }
        public List<Datum> data { get; set; }

        public SMSResDTO() { }

        public SMSResDTO(string Message, Error Error)
        {
            error = Error;
            message = Message;
            data = new List<Datum>();
        }

        public SMSResDTO(List<Datum> Data)
        {
            data = Data;
        }
    }









}
