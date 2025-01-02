using chc_pharma_API.Common;
using Microsoft.AspNetCore.Components.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class ConsultationReqDTO
    {
    }

    public class AddDaysReqDTO
    {
        public int day_id { get; set; }
        public string day_type { get; set; }
        public bool is_active { get; set; }

        #region Query 
        internal static string tbl_days_insert(AddDaysReqDTO obj)
        {
            string query = $"INSERT INTO {Tbl.days} VALUES('{obj.day_type}',DEFAULT);";
            return query;
        }
        internal static string tbl_days_update(AddDaysReqDTO obj)
        {
            string query = $"UPDATE {Tbl.days} SET day_type='{obj.day_type}' WHERE day_id={obj.day_id};";
            return query;
        }

        internal static string tbl_days_select()
        {
            string query = $"SELECT day_id,day_type,is_active FROM {Tbl.days}";
            return query;
        }

        internal static string tbl_days_delete(AddDaysReqDTO obj)
        {
            int active = obj.is_active ? 1 : 0;
            string query = $"UPDATE {Tbl.days} SET is_active={active} WHERE day_id={obj.day_id};";
            return query;
        }

        #endregion
    }

    public class AddandUpdateTimeReqDTO
    {
        public long consultation_timings_id { get; set; }
        public TimeSpan consultation_time { get; set; }
        public bool is_active { get; set; }

        #region Query
        internal static string consultation_timings_insert(AddandUpdateTimeReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.consultation_timings} (consultation_time,is_active)
                            VALUES ('{obj.consultation_time}',DEFAULT);";
            return query;
        }

        internal static string consultation_timings_update(AddandUpdateTimeReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.consultation_timings} SET consultation_time='{obj.consultation_time}' 
                            WHERE consultation_timings_id={obj.consultation_timings_id};";
            return query;
        }
        internal static string consultation_timings_select()
        {
            string query = $@"SELECT consultation_timings_id,consultation_time,is_active FROM {Tbl.consultation_timings};";
            return query;
        }
        internal static string consultation_timings_delete(AddandUpdateTimeReqDTO obj)
        {
            int active = obj.is_active ? 1 : 0;
            string query = $@"UPDATE {Tbl.consultation_timings} SET is_active={active} WHERE consultation_timings_id={obj.consultation_timings_id};";
            return query;
        }
        #endregion
    }

    public class AddandUpdateConsultTypeReqDTO
    {
        public int consult_type_id { get; set; }
        public string constult_type { get; set; }
        public bool is_active { get; set; }

        internal static string consult_type_insert()
        {
            string query = $@"INSERT INTO {Tbl.consult_type} (constult_type)
                            VALUES(@Constult_type);";
            return query;
        }

        internal static string consult_type_update()
        {
            string query = $@"UPDATE {Tbl.consult_type}
                            SET constult_type= @Constult_type
                            WHERE consult_type_id= @Consult_type_id;";
            return query;
        }

        internal static string consult_type_select()
        {
            string query = $@"SELECT consult_type_id,constult_type,is_active 
                            FROM {Tbl.consult_type};";
            return query;
        }

        internal static string consult_type_delete()
        {
            string query = $@"UPDATE {Tbl.consult_type}
                            SET is_active= @Is_active
                            WHERE consult_type_id= @Consult_type_id;";
            return query;
        }

    }


    public class Book_appointmentReqDTO
    {
        public long appointment_id { get; set; }
        public long patient_id { get; set; }
        public long specialty_type_id { get; set; }
        public long doctors_id { get; set; }
        public string patient_remarks { get; set; }
        public string payment_remarks { get; set; }
        public long previous_appointment_id { get; set; }
        public DateTime? next_date { get; set; }
        public bool later_pay { get; set; }
        public float consult_fees { get; set; }
        public float fees { get; set; }
        public float payed_amount { get; set; }
        public int mode_id { get; set; }
        public long created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public long modified_by { get; set; }
        public DateTime modified_date { get; set; }
        public bool is_active { get; set; }
        public List<AppointmentDateReqDTO> appointmentDate {  get; set; }

        internal static string EMR_book_appointment_insert()
        {
            return $@"INSERT INTO {Tbl.EMR_book_appointment}
                    (patient_id, specialty_type_id, doctors_id, patient_remarks, payment_remarks, previous_appointment_id, next_date, later_pay, consult_fees, fees, payed_amount, mode_id, created_by)
                    VALUES(@patient_id, @specialty_type_id, @doctors_id, @patient_remarks, @payment_remarks, @previous_appointment_id, @next_date, @later_pay, @consult_fees, @fees, @payed_amount, @mode_id, @created_by);";
        }

        internal static string EMR_book_appointment_update()
        {
            return $@"UPDATE {Tbl.EMR_book_appointment}
SET specialty_type_id = @specialty_type_id, doctors_id = @doctors_id, patient_remarks =@patient_remarks, payment_remarks =@payment_remarks,
previous_appointment_id = @previous_appointment_id, next_date = @next_date, later_pay = @later_pay, consult_fees = @consult_fees, fees = @fees, payed_amount = @payed_amount,
mode_id = @mode_id, modified_by = @modified_by, modified_date = @modified_date
WHERE appointment_id = @appointment_id;";
        }

       
    }

    public class AppointmentDateReqDTO
    {
        public long id { get; set; }
        public long appointment_id { get; set; }
        public DateTime? appointment_date { get; set; }
        //public TimeOnly? appointment_time { get; set; }
        public TimeSpan? appointment_time { get; set; }

        // Helper Property for SQL
        //public TimeSpan? appointmentTimeSql => appointment_time.HasValue ? appointment_time.Value.ToTimeSpan() : null;
        public TimeSpan? appointmentTimeSql => appointment_time;

        public string appointment_status { get; set; }
        public string reason { get; set; }
        public long created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public bool is_active { get; set; }
        internal static string EMR_appointment_date_insert()
        {
            return $@"INSERT INTO {Tbl.EMR_appointment_date}
                    (appointment_id, appointment_date, appointment_time, appointment_status, reason, created_by)
                    VALUES (@appointment_id, @appointment_date, @appointmentTimeSql, @appointment_status, @reason, @created_by);";
        }
        internal static string EMR_appointment_date_select()
        {
            return $@"SELECT id, appointment_id, appointment_date, appointment_time , appointment_status, reason, created_by, created_datetime, is_active 
                    FROM {Tbl.EMR_appointment_date} 
                    WHERE appointment_id = @appointment_id
                    ORDER BY id DESC;";
        }
    }




}
