
using chc_pharma_API.DTO.ReqDTO;

namespace chc_pharma_API.DTO.ResDTO
{
    public class HomeResDTO
    {
    }

    public class EMR_AppointmentDetailsResDTO
    {
        public int appointment_id { get; set; }
        public int patient_id { get; set; }
        public int specialty_type_id { get; set; }
        public int doctors_id { get; set; }
        public string patient_remarks { get; set; }
        public string payment_remarks { get; set; }
        public int previous_appointment_id { get; set; }
        public DateTime next_date { get; set; }
        public bool later_pay { get; set; }
        public double consult_fees { get; set; }
        public double fees { get; set; }
        public double payed_amount { get; set; }
        public int mode_id { get; set; }
        public Guid gu_id { get; set; }
        public string patient_name { get; set; }
        public string profile_img { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public string gender { get; set; }
        public DateTime date_of_birth { get; set; }
        public int age { get; set; }
        public string address { get; set; }
        public int country_id { get; set; }
        public int state_id { get; set; }
        public int city_id { get; set; }
        public string pincode { get; set; }
        public bool is_active { get; set; }
        public List<AppointmentDateReqDTO> appointment_Date {  get; set; } 
    }

}
