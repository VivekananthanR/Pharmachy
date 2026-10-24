using chc_pharma_API.Common;
using System.ComponentModel.DataAnnotations;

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

        //internal static string consult_type_select()
        //{
        //    string query = $@"SELECT consult_type_id,constult_type,is_active 
        //                    FROM {Tbl.consult_type};";
        //    return query;
        //}

        internal static string consult_type_select(string doctorType)
        {
            string ids = doctorType.ToLower() == "doctor" ? "1,2" : "3,4";

            string query = $@"SELECT consult_type_id, constult_type, is_active 
                    FROM {Tbl.consult_type}
                    WHERE consult_type_id IN ({ids});";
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

    public class ConsultTypeReqDTO
    {
        public string DoctorType { get; set; } // "doctor" or "physiotherapy"
    }


    public class Book_appointmentReqDTO
    {
        public long appointment_id { get; set; }
        public long? clinic_id { get; set; }
        public long patient_id { get; set; }
        public long specialty_type_id { get; set; }
        public long doctors_id { get; set; }
        public string patient_remarks { get; set; }
        public string payment_remarks { get; set; }
        public long previous_appointment_id { get; set; }
        public DateTime? next_date { get; set; }
        public bool later_pay { get; set; }
        public float? consult_fees { get; set; }


        public float? injection_fee { get; set; }
        public float? only_antibiotic_or_single_IV_fee { get; set; }
        public float? iv_injection_fee { get; set; }
        public float? blood_pressure_fee { get; set; }
        public float? blood_sugar_fee { get; set; }
        public float? dr_home_consultation_fee { get; set; }
        public float? diet_consultation_fee { get; set; }
        public float? dressing_fee { get; set; }
        public float? ecg_fee { get; set; }
        public float? nebuliser_fee { get; set; }
        public float? pathology_fee { get; set; }
        public string? physiotheraphy_consultation_id { get; set; }
        public float? physiotheraphy_consultation_fee { get; set; }
        public string? sutures_charges_id { get; set; }
        public float? sutures_charges_fee { get; set; }
        public float? total_amount { get; set; }
        public float? balance_amount { get; set; }
        public DateTime? appointment_date { get; set; }
        public TimeSpan? appointment_time { get; set; }

        public float? fees { get; set; }
        public float payed_amount { get; set; }
        public int mode_id { get; set; }
        public long created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public long modified_by { get; set; }
        public DateTime modified_date { get; set; }
        public bool is_active { get; set; }
        public List<AppointmentDateReqDTO> appointmentDate { get; set; }

        //        internal static string EMR_book_appointment_insert()
        //        {
        //            return $@"INSERT INTO {Tbl.EMR_book_appointment}
        //                    (patient_id, specialty_type_id, doctors_id, patient_remarks, payment_remarks, previous_appointment_id, next_date, later_pay, consult_fees, fees, payed_amount, mode_id, created_by)
        //                    VALUES(@patient_id, @specialty_type_id, @doctors_id, @patient_remarks, @payment_remarks, @previous_appointment_id, @next_date, @later_pay, @consult_fees, @fees, @payed_amount, @mode_id, @created_by);";
        //        }

        //        internal static string EMR_book_appointment_update()
        //        {
        //            return $@"UPDATE {Tbl.EMR_book_appointment}
        //SET specialty_type_id = @specialty_type_id, doctors_id = @doctors_id, patient_remarks =@patient_remarks, payment_remarks =@payment_remarks,
        //previous_appointment_id = @previous_appointment_id, next_date = @next_date, later_pay = @later_pay, consult_fees = @consult_fees, fees = @fees, payed_amount = @payed_amount,
        //mode_id = @mode_id, modified_by = @modified_by, modified_date = @modified_date
        //WHERE appointment_id = @appointment_id;";
        //        }
        internal static string EMR_book_appointment_insert()
        {
            return $@"INSERT INTO {Tbl.EMR_book_appointment}
                    (patient_id, specialty_type_id, doctors_id, patient_remarks, payment_remarks, previous_appointment_id, next_date, later_pay, consult_fees,
                    injection_fee, only_antibiotic_or_single_IV_fee, iv_injection_fee, blood_pressure_fee, blood_sugar_fee, dr_home_consultation_fee, 
                    diet_consultation_fee, dressing_fee, ecg_fee, nebuliser_fee, pathology_fee, physiotheraphy_consultation_id, physiotheraphy_consultation_fee, 
                    sutures_charges_id, sutures_charges_fee, total_amount, balance_amount, appointment_date, appointment_time,
                    fees, payed_amount, mode_id, created_by, clinic_id)
                    VALUES(@patient_id, @specialty_type_id, @doctors_id, @patient_remarks, @payment_remarks, @previous_appointment_id, @next_date, @later_pay, @consult_fees,
                    @injection_fee, @only_antibiotic_or_single_IV_fee, @iv_injection_fee, @blood_pressure_fee, @blood_sugar_fee, @dr_home_consultation_fee, 
                    @diet_consultation_fee, @dressing_fee, @ecg_fee, @nebuliser_fee, @pathology_fee, @physiotheraphy_consultation_id, @physiotheraphy_consultation_fee, 
                    @sutures_charges_id, @sutures_charges_fee, @total_amount, @balance_amount, @appointment_date, @appointment_time,
                    @fees, @payed_amount, @mode_id, @created_by, @clinic_id);";
        }

        internal static string EMR_book_appointment_update()
        {
            return $@"UPDATE {Tbl.EMR_book_appointment}
                    SET specialty_type_id = @specialty_type_id, doctors_id = @doctors_id, patient_remarks =@patient_remarks, payment_remarks =@payment_remarks,
                    previous_appointment_id = @previous_appointment_id, next_date = @next_date, later_pay = @later_pay, consult_fees = @consult_fees,
                    injection_fee = @injection_fee, only_antibiotic_or_single_IV_fee = @only_antibiotic_or_single_IV_fee, iv_injection_fee = @iv_injection_fee,
                    blood_pressure_fee = @blood_pressure_fee, blood_sugar_fee = @blood_sugar_fee, dr_home_consultation_fee = @dr_home_consultation_fee, 
                    diet_consultation_fee = @diet_consultation_fee, dressing_fee = @dressing_fee, ecg_fee = @ecg_fee, nebuliser_fee = @nebuliser_fee,
                    pathology_fee = @pathology_fee, physiotheraphy_consultation_id = @physiotheraphy_consultation_id, physiotheraphy_consultation_fee = @physiotheraphy_consultation_fee, 
                    sutures_charges_id = @sutures_charges_id, sutures_charges_fee = @sutures_charges_fee, total_amount = @total_amount,
                    balance_amount = @balance_amount, appointment_date = @appointment_date, appointment_time = @appointment_time,
                    fees = @fees, payed_amount = @payed_amount,
                    mode_id = @mode_id, modified_by = @modified_by, modified_date = @modified_date, clinic_id = @clinic_id
                    WHERE appointment_id = @appointment_id;";
        }


        internal static string EMR_appointment_date_UpdatePayementStatus()
        {
            return $@"UPDATE {Tbl.EMR_appointment_date}
                    SET appointment_status='Completed'
                    WHERE appointment_id= @appointment_id;";
        }

    }
    public class AppointmentDateReqDTO
    {
        public long id { get; set; }
        public long appointment_id { get; set; }
        public DateTime? appointment_date { get; set; }
        public TimeSpan? appointment_time { get; set; }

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

    //public class ConsultationBookingReqDTO
    //{
    //    public long? consultation_bookings_id { get; set; }
    //    public Guid gu_id { get; set; }
    //    public long doctors_id { get; set; }
    //    public string? doctor_name { get; set; }
    //    public string img_name { get; set; }
    //    public long patient_id { get; set; }
    //    public int consult_type_id { get; set; }
    //    public long consultation_timings_id { get; set; }
    //    public TimeSpan? consultation_time { get; set; }
    //    public DateTime? booking_datetime { get; set; }
    //    public DateTime? completed_datetime { get; set; }
    //    public DateTime? cancel_datetime { get; set; }
    //    public string booking_status { get; set; }
    //    public string? payment_status { get; set; }
    //    public double amount { get; set; }
    //    public DateTime? created_datetime { get; set; }
    //    public bool is_active { get; set; }
    //    public string? payment_method { get; set; }
    //    public DateTime? payment_datetime { get; set; }
    //    public string? transaction_id { get; set; }
    //    public long? clinic_id { get; set; }

    //    #region Query

    //    internal static string consultation_bookings_insert()
    //    {
    //        return $@"INSERT INTO {Tbl.consultation_bookings}
    //                (doctors_id, patient_id, consult_type_id, consultation_timings_id,
    //                booking_datetime, booking_status, payment_status, amount, clinic_id)
    //                VALUES(@doctors_id, @patient_id, @consult_type_id, @consultation_timings_id, 
    //                @booking_datetime, @booking_status, @payment_status, @amount, @clinic_id);";
    //    }

    //    internal static string consultation_bookings_update()
    //    {
    //        return $@"UPDATE {Tbl.consultation_bookings}
    //                SET doctors_id = @doctors_id, patient_id = @patient_id, consult_type_id = @consult_type_id,
    //                consultation_timings_id = @consultation_timings_id,	booking_datetime = @booking_datetime,
    //                completed_datetime = @completed_datetime, cancel_datetime = @cancel_datetime, booking_status = @booking_status,	
    //                payment_status = @payment_status, amount = @amount, clinic_id = @clinic_id
    //                WHERE consultation_bookings_id = @consultation_bookings_id;";
    //    }

    //    internal static string consultation_bookings_select()
    //    {
    //        return $@"SELECT a.consultation_bookings_id,
    //                    a.gu_id,
    //                    a.doctors_id,
    //		c.doctor_name,
    //                    c.img_name,
    //                    a.patient_id,
    //                    a.consult_type_id,
    //                    a.consultation_timings_id,
    //		d.consultation_time,
    //                    a.booking_datetime,
    //                    a.completed_datetime,
    //                    a.cancel_datetime,
    //                    a.booking_status,
    //                    a.payment_status,
    //                    a.amount,
    //		b.payment_method,
    //		b.payment_datetime,
    //		b.payment_status,
    //		b.transaction_id,
    //                    a.created_datetime,
    //                    a.clinic_id,
    //                    a.is_active 
    //                    FROM {Tbl.consultation_bookings} AS a
    //		LEFT JOIN {Tbl.payment_details}  AS b						
    //		ON a.consultation_bookings_id = b.consultation_bookings_id
    //		LEFT JOIN {Tbl.doctors} AS c
    //		ON a.doctors_id = c.doctors_id
    //		LEFT JOIN {Tbl.consultation_timings} as d
    //		ON a.consultation_timings_id = d.consultation_timings_id
    //                    WHERE (@consultation_bookings_id = 0 OR a.consultation_bookings_id = @consultation_bookings_id)
    //                    AND (@doctors_id = 0 OR a.doctors_id = @doctors_id)
    //                    AND (@patient_id = 0 OR a.patient_id = @patient_id)
    //                    AND (@booking_status IS NULL OR a.booking_status = @booking_status)
    //                    ORDER BY a.consultation_bookings_id DESC;";
    //    }


    //    internal static string Reschedule_consultation_bookings_update()
    //    {
    //        return $@"UPDATE {Tbl.consultation_bookings}
    //                SET booking_datetime = @booking_datetime, consultation_timings_id = @consultation_timings_id
    //                WHERE consultation_bookings_id = @consultation_bookings_id";
    //    }



    //    #endregion
    //}

    public class ConsultationBookingDetailsResDTO
    {
        public long consultation_bookings_id { get; set; }
        public long patient_id { get; set; }
        public long consult_type_id { get; set; }
        public long clinic_id { get; set; }
        public string patient_name { get; set; }
        public string constult_type { get; set; }
        public string area_name { get; set; }
        public string booking_status { get; set; }
        public string payment_status { get; set; }
        public string doctor_name { get; set; }
        public long doctors_id { get; set; }

    }

    public class ConsultationBookingDetailsReqDTO
    {
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offSet => (pageNumber - 1) * pageSize;
        public string shortColumn { get; set; }
        public string orderBy { get; set; }
        public long? consultation_bookings_id { get; set; }
        public string? patient_name { get; set; }
        public int? consult_type_id { get; set; }
        public long? clinic_id { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public string? booking_status { get; set; }
        public string? payment_status { get; set; }




        #region Query 
        internal static string consultation_bookings_details_select(ConsultationBookingDetailsReqDTO obj)
        {
            string condition = $@" a.is_active = 1 and  (@consultation_bookings_id = 0 or @consultation_bookings_id is null or a.consultation_bookings_id = @consultation_bookings_id) and 
                                   (@patient_name is null or p.patient_name ='' or p.patient_name like '%' + @patient_name + '%') and 
                                    (@consult_type_id =0 or c.consult_type_id = @consult_type_id or c.consult_type_id is null) and
                                   (@clinic_id = 0 or cl.clinic_id = @clinic_id or cl.clinic_id is null) and 
                                    (@booking_status = 'all' or @booking_status is null or a.booking_status = @booking_status) and 
                                    (@payment_status = 'all' or @payment_status is null or a.payment_status = @payment_status) and 
                                    (@from_date is null or @to_date is null or 
                                      (booking_datetime between cast(@from_date as DATETIME) and DATEADD(second, -1, DateAdd(Day, 1, cast(@to_date as datetime)) ) ) )";

            return $@" select count(1) as totalRecord
                        from {Tbl.consultation_bookings} as a
                        left join {Tbl.patients} as p
                        on p.patient_id = a.patient_id
                        left join {Tbl.consult_type} as c
                        on c.consult_type_id = a.consult_type_id
                        left join {Tbl.clinic_master} as cl
                        on cl.clinic_id  = a.clinic_id

                        left join {Tbl.doctors} as d
                        on d.doctors_id = a.doctors_id

                        where {condition};

                        select a.consultation_bookings_id,a.gu_id,a.doctors_id,a.patient_id,a.consult_type_id,a.consultation_timings_id,a.booking_datetime,a.completed_datetime,a.cancel_datetime,a.booking_status,
                        a.payment_status,a.amount,a.created_datetime,a.is_active,a.clinic_id,a.cancelled_by,a.reason,a.order_from,d.doctor_name,
                        p.patient_name,c.constult_type,cl.area_name
                        from {Tbl.consultation_bookings} as a
                        left join {Tbl.patients} as p
                        on p.patient_id = a.patient_id
                        left join {Tbl.consult_type} as c
                        on c.consult_type_id = a.consult_type_id
                        left join {Tbl.clinic_master} as cl
                        on cl.clinic_id  = a.clinic_id

                        left join {Tbl.doctors} as d
                        on d.doctors_id = a.doctors_id

                        where {condition}
                        order by a.{obj.shortColumn} {obj.orderBy}
                        offset @offSet rows fetch next @pageSize rows only";

        }

        internal static string consultation_bookings_details_select_by_id()
        {
            return $@" select a.consultation_bookings_id,a.gu_id,a.doctors_id,a.patient_id,a.consult_type_id,a.consultation_timings_id,a.booking_datetime,a.completed_datetime,a.cancel_datetime,a.booking_status,
                        a.payment_status,a.amount,a.created_datetime,a.is_active,a.clinic_id,a.cancelled_by,a.reason,a.order_from,
                        p.patient_name,c.constult_type,cl.area_name,d.doctor_name
                        from {Tbl.consultation_bookings} as a
                        left join {Tbl.patients} as p
                        on p.patient_id = a.patient_id
                        left join {Tbl.consult_type} as c
                        on c.consult_type_id = a.consult_type_id
                        left join {Tbl.clinic_master} as cl
                        on cl.clinic_id  = a.clinic_id
                        left join {Tbl.doctors} as d
                        on d.doctors_id = a.doctors_id
                        where a.is_active = 1 and (@consultation_bookings_id = 0 or @consultation_bookings_id is null or a.consultation_bookings_id = @consultation_bookings_id)";
        }
        #endregion

    }
    public class ConsultationBookingReqDTO
    {
        public long? consultation_bookings_id { get; set; }
        public long? physiotheraphy_bookings_id { get; set; }

        public bool is_consulation { get; set; }

        public Guid gu_id { get; set; }
        public long doctors_id { get; set; }
        public string? doctor_name { get; set; }
        public string? img_name { get; set; }
        public long patient_id { get; set; }
        public int consult_type_id { get; set; }
        public long physiotherapy_specialty_type_id { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public DateTime? booking_datetime { get; set; }
        public DateTime? completed_datetime { get; set; }
        public DateTime? cancel_datetime { get; set; }
        public string booking_status { get; set; }
        public string? order_from { get; set; }
        public double amount { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool is_active { get; set; }

        public long? clinic_id { get; set; }
        public long? address_id { get; set; }

        public string? booking_payment_status { get; set; }
        public string? payment_method { get; set; }
        public DateTime? payment_datetime { get; set; }
        public string? payment_detail_status { get; set; }
        public string? transaction_id { get; set; }

        public string? house_no_and_name { get; set; }
        public string? street_name { get; set; }
        public string? area_name { get; set; }
        public string? city { get; set; }
        public string? postal_code { get; set; }
        public double? latitude { get; set; }
        public double? longitude { get; set; }

        #region Consultation Queries

        internal static string consultation_bookings_insert()
        {
            return $@"INSERT INTO {Tbl.consultation_bookings}
            (doctors_id, patient_id, consult_type_id, consultation_timings_id,
            booking_datetime, booking_status, payment_status, amount, clinic_id,order_from)
            VALUES(@doctors_id, @patient_id, @consult_type_id, @consultation_timings_id,
            @booking_datetime, @booking_status, @booking_payment_status, @amount, @clinic_id,@order_from);";
        }

        internal static string consultation_bookings_update()
        {
            return $@"UPDATE {Tbl.consultation_bookings}
            SET doctors_id = @doctors_id, patient_id = @patient_id, consult_type_id = @consult_type_id,
            consultation_timings_id = @consultation_timings_id, booking_datetime = @booking_datetime,
            completed_datetime = @completed_datetime, cancel_datetime = @cancel_datetime,
            booking_status = @booking_status, payment_status = @booking_payment_status,
            amount = @amount, clinic_id = @clinic_id
            WHERE consultation_bookings_id = @consultation_bookings_id;";
        }

        internal static string consultation_bookings_select()
        {
            return $@"
            SELECT
                a.consultation_bookings_id,
                a.gu_id,
                a.doctors_id,
                c.doctor_name,
                c.img_name,
                a.patient_id,
                a.consult_type_id,
                a.consultation_timings_id,
                d.consultation_time,
                a.booking_datetime,
                a.completed_datetime,
                a.cancel_datetime,
                a.booking_status,
                a.order_from,

                a.payment_status AS booking_payment_status,
                b.payment_method,
                b.payment_datetime,
                b.payment_status AS payment_detail_status,
                b.transaction_id,

                a.amount,
                a.created_datetime,
                a.clinic_id,
                a.is_active
            FROM {Tbl.consultation_bookings} a
            LEFT JOIN {Tbl.payment_details} b
                ON a.consultation_bookings_id = b.consultation_bookings_id
            LEFT JOIN {Tbl.doctors} c
                ON a.doctors_id = c.doctors_id
            LEFT JOIN {Tbl.consultation_timings} d
                ON a.consultation_timings_id = d.consultation_timings_id
            WHERE (@consultation_bookings_id = 0 OR a.consultation_bookings_id = @consultation_bookings_id)
              AND (@doctors_id = 0 OR a.doctors_id = @doctors_id)
              AND (@patient_id = 0 OR a.patient_id = @patient_id)
            AND (@booking_status IS NULL OR @booking_status = '' OR a.booking_status = @booking_status)
            ORDER BY a.consultation_bookings_id DESC;";
        }

        internal static string Reschedule_consultation_bookings_update()
        {
            return $@"UPDATE {Tbl.consultation_bookings}
            SET booking_datetime = @booking_datetime,
            consultation_timings_id = @consultation_timings_id
            WHERE consultation_bookings_id = @consultation_bookings_id";
        }

        #endregion

        #region Physiotherapy Queries

        internal static string physiotheraphy_bookings_insert()
        {
            return $@"INSERT INTO {Tbl.physiotheraphy_booking}
        (doctors_id, patient_id, consult_type_id, consultation_timings_id,
        booking_datetime, booking_status, payment_status, amount, clinic_id,
        address_id,order_from)
        VALUES
        (@doctors_id, @patient_id, @consult_type_id, @consultation_timings_id,
        @booking_datetime, @booking_status, @booking_payment_status, @amount, @clinic_id,
        @address_id,@order_from);";
        }

        internal static string physiotheraphy_bookings_update()
        {
            return $@"UPDATE {Tbl.physiotheraphy_booking}
            SET doctors_id = @doctors_id, patient_id = @patient_id, consult_type_id = @consult_type_id,
            consultation_timings_id = @consultation_timings_id, booking_datetime = @booking_datetime,
            completed_datetime = @completed_datetime, cancel_datetime = @cancel_datetime,
            booking_status = @booking_status, payment_status = @booking_payment_status,
            amount = @amount, clinic_id = @clinic_id, address_id = @address_id
            WHERE physiotheraphy_bookings_id = @physiotheraphy_bookings_id;";
        }

        internal static string physiotheraphy_bookings_select()
        {
            return $@"
            SELECT
                a.physiotheraphy_bookings_id,
                a.gu_id,
                a.doctors_id,
                c.doctor_name,
                c.img_name,
                a.patient_id,
                a.consult_type_id,
                a.consultation_timings_id,
                a.physiotherapy_specialty_type_id,
                d.consultation_time,
                a.booking_datetime,
                a.completed_datetime,
                a.cancel_datetime,
                a.booking_status,
                a.order_from,

                a.payment_status AS booking_payment_status,
                b.payment_method,
                b.payment_datetime,
                b.payment_status AS payment_detail_status,
                b.transaction_id,

                a.amount,
                a.created_datetime,
                a.clinic_id,
                a.address_id,

                h.house_no_and_name AS house_no_and_name,
                h.street_name       AS street_name,
                h.area_name,
                h.city,
                h.postal_code       AS postal_code,
                h.location_latitude  AS latitude,
                h.location_longitude AS longitude,

                a.is_active
            FROM {Tbl.physiotheraphy_booking} a
            LEFT JOIN {Tbl.payment_details} b
                ON a.physiotheraphy_bookings_id = b.physiotheraphy_bookings_id
            LEFT JOIN {Tbl.doctors} c
                ON a.doctors_id = c.doctors_id
            LEFT JOIN {Tbl.consultation_timings} d
                ON a.consultation_timings_id = d.consultation_timings_id
            LEFT JOIN {Tbl.address} h
                ON a.address_id = h.address_id
            WHERE (@physiotheraphy_bookings_id = 0 OR a.physiotheraphy_bookings_id = @physiotheraphy_bookings_id)
              AND (@doctors_id = 0 OR a.doctors_id = @doctors_id)
              AND (@patient_id = 0 OR a.patient_id = @patient_id)
            AND (@booking_status IS NULL OR @booking_status = '' OR a.booking_status = @booking_status)
            ORDER BY a.physiotheraphy_bookings_id DESC;";
        }

        internal static string Reschedule_physiotheraphy_bookings_update()
        {
            return $@"UPDATE {Tbl.physiotheraphy_booking}
            SET booking_datetime = @booking_datetime,
            consultation_timings_id = @consultation_timings_id
            WHERE physiotheraphy_bookings_id = @physiotheraphy_bookings_id";
        }

        #endregion
    }
    public class AppointmentBookingResDTO
    {
        public long patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public long? doctors_id { get; set; }
        public string doctor_name { get; set; }
        public string doctor_phone_no { get; set; }
        public long? specialty_type_id { get; set; }
        public string specialty_type { get; set; }
        public DateTime? booking_datetime { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan consultation_time { get; set; }
        public string direction_link { get; set; }
        public Guid? patient_gu_id { get; set; }
        public Guid? doc_gu_id { get; set; }

        public long? clinic_id { get; set; }
        public string clinic_name { get; set; }
        public string clinic_phone_no { get; set; }
        public string clinic_area_name { get; set; }
        public long consultation_bookings_id { get; set; }
        public long consult_type_id { get; set; }
        public string consult_type { get; set; }


        public string? house_no_and_name { get; set; }
        public string? street_name { get; set; }
        public string? area_name { get; set; }
        public string? city { get; set; }
        public string? postal_code { get; set; }
        public double? latitude { get; set; }
        public double? longitude { get; set; }

        // Consultation Trigger Query
        internal static string appointmentBooking_trigger_message()
        {
            return $@"SELECT 
            a.consultation_bookings_id,
            h.consult_type_id,
            h.constult_type,
            a.patient_id,
            b.patient_name,
            b.phone_no,
            a.doctors_id,
            c.doctor_name,
            c.phone_no AS doctor_phone_no,
            ds.specialty_type_id,
            d.specialty_type,
            a.booking_datetime,
            a.consultation_timings_id,
            g.consultation_time,
            f.clinic_name,
            f.wp_number AS clinic_phone_no,
            f.direction_link,
            f.area_name as clinic_area_name,
            f.clinic_id,
            f.direction_link,
            b.gu_id AS patient_gu_id,
            c.gu_id AS doc_gu_id
            FROM {Tbl.consultation_bookings} AS a
            LEFT JOIN {Tbl.patients} AS b ON a.patient_id = b.patient_id
            LEFT JOIN {Tbl.doctors} AS c ON a.doctors_id = c.doctors_id
            LEFT JOIN {Tbl.doctor_specialty_trans} AS ds ON ds.doctors_id = c.doctors_id
            LEFT JOIN {Tbl.doctors_specialty_type} AS d ON ds.specialty_type_id = d.specialty_type_id
            LEFT JOIN {Tbl.clinic_doctor} AS e ON c.doctors_id = e.doctors_id
            LEFT JOIN {Tbl.clinic_master} AS f ON e.clinic_id = f.clinic_id
            LEFT JOIN {Tbl.consultation_timings} AS g ON a.consultation_timings_id = g.consultation_timings_id
            LEFT JOIN {Tbl.consult_type} AS h ON a.consult_type_id = h.consult_type_id
            WHERE a.consultation_bookings_id = @consultation_bookings_id;";
        }

        // Physiotherapy Trigger Query
        internal static string physiotheraphy_appointmentBooking_trigger_message()
        {
            return $@"SELECT 
        a.physiotheraphy_bookings_id,
        ct.consult_type_id,
        ct.constult_type,
        a.patient_id,
        b.patient_name,
        b.phone_no,
        a.doctors_id,
        c.doctor_name,
        c.phone_no AS doctor_phone_no,
        e.physiotherapy_specialty_type_id AS specialty_type_id,
        p.physiotherapy_specialty_type AS specialty_type,
        a.booking_datetime,
        a.consultation_timings_id,
        g.consultation_time,
        f.direction_link,
        b.gu_id AS patient_gu_id,
        c.gu_id AS doc_gu_id,
        h.house_no_and_name  AS house_no_and_name,
        h.street_name        AS street_name,
        h.area_name,
        h.city,
        h.postal_code        AS postal_code,
        h.location_latitude  AS latitude,
        h.location_longitude AS longitude
        FROM {Tbl.physiotheraphy_booking} AS a
        LEFT JOIN {Tbl.patients} AS b
        ON a.patient_id = b.patient_id
        LEFT JOIN {Tbl.doctors} AS c
        ON a.doctors_id = c.doctors_id
        LEFT JOIN {Tbl.doctor_physiotheraphy_trans} AS e
        ON a.doctors_id = e.doctors_id
        LEFT JOIN {Tbl.physiotherapy_specialty_type_mast} AS p
        ON e.physiotherapy_specialty_type_id = p.physiotherapy_specialty_type_id
        LEFT JOIN {Tbl.clinic_doctor} AS cd
        ON c.doctors_id = cd.doctors_id
        LEFT JOIN {Tbl.clinic_master} AS f
        ON cd.clinic_id = f.clinic_id
        LEFT JOIN {Tbl.consultation_timings} AS g
        ON a.consultation_timings_id = g.consultation_timings_id
        LEFT JOIN {Tbl.address} AS h
        ON a.address_id = h.address_id
left JOIN {Tbl.consult_type} AS ct
        ON a.consult_type_id = ct.consult_type_id
        WHERE a.physiotheraphy_bookings_id = @physiotheraphy_bookings_id;";
        }
    }

    public class PatientPrescriptionReqDTO
    {
        public long patient_prescription_id { get; set; }
        public long clinic_id { get; set; }
        public Guid gu_id { get; set; }
        public long patient_id { get; set; }
        public string notes { get; set; }
        public bool is_consultation_booking { get; set; }
        public long consultation_bookings_id { get; set; }
        public string status { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool is_active { get; set; }
        public List<PrescriptionImgReqDTO> fileList { get; set; }

        #region Query

        internal static string patient_prescription_insert()
        {
            return $@"INSERT INTO {Tbl.patient_prescription}
                    (patient_id, notes, is_consultation_booking, consultation_bookings_id, status, clinic_id, address_id)
                    VALUES(@patient_id, @notes, @is_consultation_booking, @consultation_bookings_id, @status, @clinic_id, @address_id);";
        }

        internal static string patient_prescription_update()
        {
            return $@"UPDATE {Tbl.patient_prescription}
                    SET patient_id = @patient_id, notes = @notes, is_consultation_booking = @is_consultation_booking, clinic_id = @clinic_id, address_id = @address_id,
                    consultation_bookings_id = @consultation_bookings_id, status = @status
                    WHERE patient_prescription_id = @patient_prescription_id;";
        }

        internal static string patient_prescription_select()
        {
            return $@"SELECT patient_prescription_id,clinic_id,
                    gu_id,
                    patient_id,
                    notes,
                    is_consultation_booking,
                    consultation_bookings_id,
                    address_id,
                    status,
                    created_datetime,
                    is_active 
                    FROM {Tbl.patient_prescription}
                    WHERE (@patient_prescription_id = 0 OR patient_prescription_id = @patient_prescription_id)
                    AND (@patient_id = 0 OR patient_id = @patient_id)
                    AND (@consultation_bookings_id = 0 OR consultation_bookings_id = @consultation_bookings_id)";
        }

        #endregion
    }

    public class UploadPrescriptionsListMasterReqDTO
    {
        public long? clinic_id { get; set; }
        public string status { get; set; }
        public string phone_no { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;

        #region Query

        internal static string patient_prescription_select()
        {

            string tables = $@" {Tbl.patient_prescription} AS a
                    LEFT JOIN {Tbl.prescription_img} AS b
                    ON a.patient_prescription_id = b.patient_prescription_id
                    LEFT JOIN {Tbl.patients} AS c
                    ON A.patient_id = c.patient_id
                    LEFT JOIN {Tbl.prescription_order} AS d
                    ON a.patient_prescription_id =  d.patient_prescription_id and d.is_active = 1
                    LEFT JOIN {Tbl.clinic_master} AS E
                    ON A.clinic_id = E.clinic_id";

            string condition = $@"(@clinic_id IS NULL OR @clinic_id = 0 OR a.clinic_id = @clinic_id)
                    AND (@status is null OR a.status = @status)
                    AND (a.is_active = 1 AND b.is_active = 1 AND c.is_active = 1)
                    AND (@phone_no IS NULL OR c.phone_no like '%'+@phone_no+'%')
                    AND (a.is_consultation_booking = 0 or a.is_consultation_booking is null)
                    and  (@from_date IS NULL OR @to_date IS NULL OR
                    (a.created_datetime BETWEEN CAST(@from_date AS DATETIME)  AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME))) ))";

            return $@"SELECT COUNT(1)  as totalRecord 
               FROM {tables}
                    where {condition} ;
                SELECT
                    a.patient_prescription_id, a.gu_id, a.patient_id, a.notes, a.status, a.clinic_id,  a.created_datetime,
                    b.prescription_img_id, b.presciption_file, b.file_name,
                    c.patient_name, c.phone_no,
                    d.prescription_order_id,d.clinic_id, d.mrp, E.area_name
                    FROM {tables}
                    where {condition}
                    ORDER BY a.patient_prescription_id DESC
                    OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }


        internal static string prescription_products_select()
        {
            return $@"SELECT 
                    prescription_products_id, ProductCode, quantity, dosage_session_id, amount, total_price, created_datetime
                    FROM {Tbl.prescription_products} 
                    WHERE prescription_order_id = 1
                    AND is_active = 1;";
        }

        #endregion

    }

    public class GetPrescriptionsDetailsResDTO
    {
        public long? patient_prescription_id { get; set; }
        public long? patient_id { get; set; }
        public string? ws_bill_no { get; set; }
        public string status { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? canceled_datetime { get; set; }
        public DateTime? updated_datetime { get; set; }
        public long? clinic_id { get; set; }
        public string notes { get; set; }
        public string canceled_reason { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public long? address_id { get; set; }
        public string address_name { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public int? state_id { get; set; }
        public string postal_code { get; set; }
        public long prescription_img_id { get; set; }
        public string presciption_file { get; set; }
        public string file_name { get; set; }
        public long? prescription_order_id { get; set; }
        public double? mrp { get; set; }
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }
        public string clinic_location_latitude { get; set; }
        public string clinic_location_longitude { get; set; }
        public List<Prescription_productsResDTO> prescription_ProductsResDTOs { get; set; }


        #region Query
        internal static string patient_prescription_select()
        {
            return $@"SELECT a.patient_prescription_id, a.patient_id, a.status, a.created_datetime, a.clinic_id, a.notes, a.ws_bill_no, a.canceled_reason, a.canceled_datetime,a.updated_datetime,
                    b.patient_name, b.phone_no, b.email_id,
                    c.address_id, c.address_name, c.house_no_and_name, c.street_name, c.area_name, c.city, c.state_id, c.postal_code, c.location_latitude, c.location_longitude,
                    d.prescription_img_id, d.presciption_file, d.file_name,
                    e.prescription_order_id, e.clinic_id, e.mrp, e.created_datetime,
                    f.location_latitude AS clinic_location_latitude, f.location_longitude AS clinic_location_longitude
                    FROM {Tbl.patient_prescription} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id and b.is_active  = 1
                    LEFT JOIN {Tbl.address} AS c
                    ON a.address_id = c.address_id and c.is_active = 1
                    LEFT JOIN {Tbl.prescription_img} AS d
                    ON a.patient_prescription_id = d.patient_prescription_id and d.is_active = 1
                    LEFT JOIN {Tbl.prescription_order} AS e
                    ON a.patient_prescription_id = e.patient_prescription_id and e.is_active = 1
                    LEFT JOIN {Tbl.clinic_master} AS f
                    ON a.clinic_id = f.clinic_id
                    WHERE a.patient_prescription_id = @patient_prescription_id
                    and a.is_active = 1";
        }

        #endregion



    }

    public class UpdatePrescriptionListMasterReqDTO
    {
        public long? patient_prescription_id { get; set; }
        public string status { get; set; }
        public string? ws_bill_no { get; set; }
        public string? canceled_reason { get; set; }
        public long? canceled_by { get; set; }

        #region Query
        internal static string prescription_status_update()
        {
            return $@"UPDATE {Tbl.patient_prescription} SET
            status = @status,
            ws_bill_no = @ws_bill_no,

            canceled_reason =
            CASE
                WHEN @status = 'cancelled'
                THEN @canceled_reason
                ELSE canceled_reason
            END,

            canceled_datetime =
            CASE
                WHEN @status = 'cancelled'
                THEN GETDATE()
                ELSE canceled_datetime
            END,

            canceled_by =
            CASE
                WHEN @status = 'cancelled'
                THEN @canceled_by
                ELSE canceled_by
            END,

            updated_datetime = GETDATE()

            WHERE patient_prescription_id = @patient_prescription_id
            AND is_active = 1";
        }
        #endregion
    }
    public class UploadPrescriptionsListMasterResDTO
    {
        public long? patient_prescription_id { get; set; }
        public Guid? gu_id { get; set; }
        public long? patient_id { get; set; }
        public string notes { get; set; }
        public string status { get; set; }
        public long? clinic_id { get; set; }
        public string? area_name { get; set; }
        public long? prescription_img_id { get; set; }
        public string presciption_file { get; set; }
        public string file_name { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? prescription_order_id { get; set; }
        public double? mrp { get; set; }
        public List<Prescription_productsResDTO> prescription_ProductsResDTOs { get; set; }
    }


    public class Prescription_productsResDTO
    {
        public long? prescription_products_id { get; set; }
        public long? ProductCode { get; set; }
        public int? quantity { get; set; }
        public int? dosage_session_id { get; set; }
        public double? amount { get; set; }
        public double? total_price { get; set; }
        public DateTime created_datetime { get; set; }
    }

    public class PatientPrescription : PrescriptionImgReqDTO
    {
        public Guid gu_id { get; set; }
        public long clinic_id { get; set; }
        public long? address_id { get; set; }
        public long patient_id { get; set; }
        public string notes { get; set; }
        public bool is_consultation_booking { get; set; }
        public long? consultation_bookings_id { get; set; }
        public string status { get; set; }


        #region Query

        internal static string patient_prescription_insert()
        {
            return $@"INSERT INTO {Tbl.patient_prescription}
                    (patient_id, notes, is_consultation_booking, consultation_bookings_id, status,clinic_id,address_id)
                    VALUES(@patient_id, @notes, @is_consultation_booking, @consultation_bookings_id, @status, @clinic_id, @address_id);";
        }

        internal static string patient_prescription_update()
        {
            return $@"UPDATE {Tbl.patient_prescription}
                    SET patient_id = @patient_id, notes = @notes, is_consultation_booking = @is_consultation_booking,
                    consultation_bookings_id = @consultation_bookings_id, status = @status
                    WHERE patient_prescription_id = @patient_prescription_id;";
        }

        internal static string patient_prescription_select()
        {
            return $@"SELECT patient_prescription_id,
                    gu_id,
                    patient_id,
                    notes,
                    is_consultation_booking,
                    consultation_bookings_id,
                    status,
                    created_datetime,
                    is_active 
                    FROM {Tbl.patient_prescription}
                    WHERE (@patient_prescription_id = 0 OR patient_prescription_id = @patient_prescription_id)
                    AND (@patient_id = 0 OR patient_id = @patient_id)
                    AND (@consultation_bookings_id = 0 OR consultation_bookings_id = @consultation_bookings_id)";
        }

        #endregion
    }


    public class SmsSendPatientPrescription
    {
        public string wp_number { get; set; }

        public string patient_name { get; set; }
        public string patient_phone_number { get; set; }
        public DateTime? patient_created_datetime { get; set; }


        internal static string send_sms_patient_prescription()
        {
            return $@"
                    SELECT
                        cm.wp_number,
                        p.patient_name,
                        p.phone_no AS patient_phone_number,
                        p.created_datetime AS patient_created_datetime
                    FROM {Tbl.patient_prescription} pp
                    LEFT JOIN {Tbl.clinic_master} cm
                        ON pp.clinic_id = cm.clinic_id
                    LEFT JOIN {Tbl.patients} p
                        ON p.patient_id = pp.patient_id
                    WHERE pp.patient_prescription_id = @patient_prescription_id;";
        }
    }
    public class PrescriptionImgReqDTO
    {
        public long prescription_img_id { get; set; }
        public long patient_prescription_id { get; set; }
        public string presciption_file { get; set; }
        public IFormFile? file { get; set; }
        public string file_name { get; set; }
        public int priority { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }

        #region Query

        internal static string prescription_img_insert()
        {
            return $@"INSERT INTO {Tbl.prescription_img}
                    (patient_prescription_id, presciption_file, file_name, priority)
                    VALUES(@patient_prescription_id, @presciption_file, @file_name, @priority);";
        }

        internal static string prescription_img_update()
        {
            return $@"UPDATE {Tbl.prescription_img}
                    SET patient_prescription_id = @patient_prescription_id, presciption_file = @presciption_file,
                    file_name = @file_name, priority = @priority, deleted_datetime = @deleted_datetime
                    WHERE prescription_img_id = @prescription_img_id;";
        }

        internal static string file_update()
        {
            return $@"UPDATE {Tbl.prescription_img}
                    SET presciption_file = @presciption_file
                    WHERE prescription_img_id = @prescription_img_id;";
        }

        internal static string prescription_img_select()
        {
            return $@"SELECT prescription_img_id,
                    patient_prescription_id,
                    presciption_file,
                    file_name,
                    priority,
                    created_datetime,
                    deleted_datetime,
                    is_active
                    FROM {Tbl.prescription_img}
                    WHERE (@prescription_img_id = 0 OR prescription_img_id = @prescription_img_id)
                    AND (@patient_prescription_id = 0 OR patient_prescription_id = @patient_prescription_id);";
        }

        #endregion
    }

    public class GetTokenResDTO
    {

        public long consultation_bookings_id { get; set; }
        public long? patient_id { get; set; }
        public int? consult_type_id { get; set; }
        public DateTime booking_datetime { get; set; }
        public string booking_status { get; set; }
        public TimeSpan consultation_time { get; set; }
        public Guid? patient_gu_id { get; set; }
        public string patient_name { get; set; }
        public long? doctors_id { get; set; }
        public Guid? doctor_gu_id { get; set; }
        public string doctor_name { get; set; }



        #region Query

        internal static string consultation_bookings_Select()
        {
            return $@"SELECT a.consultation_bookings_id, a.patient_id,c.gu_id as patient_gu_id, c.patient_name,  a.doctors_id, d.gu_id as doctor_gu_id, d.doctor_name, a.consult_type_id, a.booking_datetime, a.booking_status, b.consultation_time 
                    FROM {Tbl.consultation_bookings} as a
                    LEFT join {Tbl.consultation_timings} as b
                    on a.consultation_timings_id = b.consultation_timings_id
                    LEFT JOIN {Tbl.patients} AS c
                    ON a.patient_id = c.patient_id AND c.is_active = 1
                    LEFT JOIN {Tbl.doctors} AS d
                    ON a.doctors_id = d.doctors_id AND d.is_active = 1
                        WHERE a.gu_id = @gu_id 
                        AND a.is_active = 1;";
        }

        #endregion

    }
    public class CancelConsultationReqDTO
    {
        public long? consultation_bookings_id { get; set; }
        public long? physiotheraphy_bookings_id { get; set; }
        public string cancelled_by { get; set; }
        public string reason { get; set; }
        public bool Is_consulation { get; set; }
        public long BookingId => Is_consulation ? consultation_bookings_id ?? 0 : physiotheraphy_bookings_id ?? 0;

        #region Consultation Queries

        internal static string consultation_bookings_select()
        {
            return $@"SELECT 
                    a.booking_datetime,
                    b.patient_name, b.phone_no  AS patient_phone_no, b.gu_id AS patient_gu_id,
                    c.doctor_name,  c.phone_no  AS doctor_phone_no,  c.gu_id AS doc_gu_id,
                    d.specialty_type,
                    e.constult_type,
                    f.consultation_time
                FROM {Tbl.consultation_bookings} AS a
                LEFT JOIN {Tbl.patients} AS b  
                ON a.patient_id = b.patient_id
                LEFT JOIN {Tbl.doctors} AS c   
                ON a.doctors_id = c.doctors_id
                LEFT JOIN tbl_doctor_specialty_trans   AS dst
                ON c.doctors_id              = dst.doctors_id
                LEFT JOIN {Tbl.doctors_specialty_type} AS d  
                ON dst.specialty_type_id     = d.specialty_type_id
                LEFT JOIN {Tbl.consult_type}           AS e   
                ON a.consult_type_id         = e.consult_type_id
                LEFT JOIN {Tbl.consultation_timings}   AS f  
                ON a.consultation_timings_id = f.consultation_timings_id
                WHERE a.consultation_bookings_id = @consultation_bookings_id";
        }

        internal static string consultation_bookings_update()
        {
            return $@"UPDATE {Tbl.consultation_bookings}
                  SET cancel_datetime = GETDATE(),
                      booking_status  = 'cancelled',
                      cancelled_by    = @cancelled_by,
                      reason          = @reason
                  WHERE consultation_bookings_id = @consultation_bookings_id";
        }

        #endregion

        #region Physiotherapy Queries

        internal static string physio_bookings_select()
        {
            return $@"SELECT 
                    a.booking_datetime,
                    b.patient_name, b.phone_no  AS patient_phone_no, b.gu_id AS patient_gu_id,
                    c.doctor_name,  c.phone_no  AS doctor_phone_no,  c.gu_id AS doc_gu_id,
                    pst.specialty_type,
                    e.constult_type,
                    f.consultation_time
                FROM tbl_physiotheraphy_booking AS a
                LEFT JOIN tbl_patients AS b  
                ON a.patient_id = b.patient_id
                LEFT JOIN tbl_doctors AS c  
                ON a.doctors_id = c.doctors_id
                LEFT JOIN tbl_doctor_physiotheraphy_transAS dpt 
                ON a.doctors_id = dpt.doctors_id
                LEFT JOIN tbl_physiotherapy_specialty_type_mast AS pst 
                ON dpt.physiotherapy_specialty_type_id = pst.physiotherapy_specialty_type_id
                LEFT JOIN tbl_consult_type AS e   
                ON a.consult_type_id   = e.consult_type_id
                LEFT JOIN tbl_consultation_timings AS f  
                ON a.consultation_timings_id  = f.consultation_timings_id
                WHERE a.physiotheraphy_bookings_id = @physiotheraphy_bookings_id";
        }

        internal static string physio_bookings_update()
        {
            return $@"UPDATE tbl_physiotheraphy_booking
                  SET cancel_datetime = GETDATE(),
                      booking_status  = 'cancelled',
                      cancelled_by    = @cancelled_by,
                      reason          = @reason
                  WHERE physiotheraphy_bookings_id = @physiotheraphy_bookings_id";
        }

        #endregion
    }
    //public class CancelConsultationReqDTO
    //{
    //    public long consultation_bookings_id { get; set; }
    //    public string cancelled_by { get; set; }
    //    public string reason { get; set; }

    //    #region Query

    //    internal static string consultation_bookings_select()
    //    {
    //        return $@"SELECT a.booking_datetime,
    //                b.patient_name, b.phone_no as patient_phone_no, b.gu_id as patient_gu_id,
    //                c.doctor_name, c.phone_no as doctor_phone_no, c.gu_id as doc_gu_id,
    //                d.specialty_type, e.constult_type, f.consultation_time
    //                FROM {Tbl.consultation_bookings} AS a
    //                LEFT JOIN {Tbl.patients} AS b
    //                ON a.patient_id = b.patient_id
    //                LEFT JOIN {Tbl.doctors} AS c
    //                ON a.doctors_id = c.doctors_id
    //                LEFT JOIN {Tbl.doctors_specialty_type} AS d
    //                ON c.specialty_type_id = d.specialty_type_id
    //                LEFT JOIN {Tbl.consult_type} AS e
    //                ON a.consult_type_id = e.consult_type_id
    //                LEFT JOIN {Tbl.consultation_timings} AS f
    //                ON a.consultation_timings_id = f.consultation_timings_id
    //                WHERE consultation_bookings_id = @consultation_bookings_id";
    //    }

    //    internal static string consultation_bookings_update()
    //    {
    //        return $@"UPDATE {Tbl.consultation_bookings}
    //                        SET cancel_datetime = GETDATE(), booking_status ='cancelled', cancelled_by = @cancelled_by, reason = @reason
    //                        WHERE consultation_bookings_id = @consultation_bookings_id;";
    //    }



    //    #endregion
    //}

    public class CancelConsultationResDTO
    {
        public DateTime? booking_datetime { get; set; }
        public string patient_name { get; set; }
        public string patient_phone_no { get; set; }
        public string doctor_name { get; set; }
        public string doctor_phone_no { get; set; }
        public string specialty_type { get; set; }
        public string constult_type { get; set; }
        public TimeSpan consultation_time { get; set; }
        public Guid? patient_gu_id { get; set; }
        public Guid? doc_gu_id { get; set; }
    }
    public class GetDoctorAvailableTimeingListReqDTO
    {
        public DateTime? booking_datetime { get; set; }
        public string day_type { get; set; }
        public long doctors_id { get; set; }

        public long? clinic_id { get; set; }


        public string? area_name { get; set; }
        public string? main_city { get; set; }

        [Required]
        public int consult_type_id { get; set; }

        public long? available_id { get; set; }
        public long? physiotherapy_available_id { get; set; }

        #region Query

        internal static string days_select()
        {
            return $@"
                    SELECT TOP 1 b.available_id
                    FROM {Tbl.days} a
                    LEFT JOIN {Tbl.doctor_available} b
                      ON a.day_id = b.day_id
                     AND b.consult_type_id = @consult_type_id
                     AND b.doctors_id = @doctors_id
                     AND b.is_active = 1
                    WHERE a.day_type = @day_type
                    ORDER BY b.available_id DESC;";
        }

        internal static string physiotherapy_days_select()
        {
            return $@"
                    SELECT TOP 1 b.physiotherapy_available_id
                    FROM {Tbl.days} a
                    LEFT JOIN {Tbl.physiotheraphy_available} b
                      ON a.day_id = b.day_id
                     AND b.consult_type_id = @consult_type_id
                     AND b.doctors_id = @doctors_id
                     AND b.is_active = 1
                    WHERE a.day_type = @day_type
                    ORDER BY b.physiotherapy_available_id DESC;";
        }

        internal static string consultation_timings_select()
        {
            return $@"
                    ;WITH Clinics AS (
                        -- clinics only when available_id exists
                        SELECT DISTINCT
                            cm.clinic_id,
                            cm.clinic_name,
                            cm.area_name,
                            cm.city
                        FROM {Tbl.doctor_day_time} ddt
                        INNER JOIN {Tbl.clinic_master} cm
                            ON cm.clinic_id = ddt.clinic_id
                           AND cm.is_active = 1
                        WHERE ddt.is_active = 1
                          AND ddt.available_id = @available_id
                          AND (@clinic_id IS NULL OR cm.clinic_id = @clinic_id)
                          AND (@area_name IS NULL OR @area_name = '' OR cm.area_name LIKE '%' + @area_name + '%')
                          AND (@main_city IS NULL OR @main_city = '' OR cm.city LIKE '%' + @main_city + '%')
                    ),
                    ClinicsOrOneNull AS (
                        -- if Clinics empty, create one NULL row so timings still return
                        SELECT * FROM Clinics
                        UNION ALL
                        SELECT NULL, NULL, NULL, NULL
                        WHERE NOT EXISTS (SELECT 1 FROM Clinics)
                    )
                    SELECT
                        a.consultation_timings_id,
                        a.consultation_time,

                        cl.clinic_id,
                        cl.clinic_name,
                        cl.area_name,
                        cl.city,

                        CASE
                            WHEN (
                                @available_id IS NOT NULL
                                AND b.day_time_id IS NOT NULL
                                AND (c.booking_datetime IS NULL OR c.cancel_datetime IS NOT NULL)
                            )
                            THEN 'Available'
                            ELSE 'Not Available'
                        END AS is_available
                    FROM {Tbl.consultation_timings} a
                    CROSS JOIN ClinicsOrOneNull cl
                    LEFT JOIN {Tbl.doctor_day_time} b
                        ON b.consultation_timings_id = a.consultation_timings_id
                       AND b.is_active = 1
                       AND b.available_id = @available_id
                       AND (cl.clinic_id IS NULL OR b.clinic_id = cl.clinic_id)
                    LEFT JOIN {Tbl.consultation_bookings} c
                        ON c.consultation_timings_id = a.consultation_timings_id
                       AND c.booking_status = 'booking'
                       AND (@available_id IS NOT NULL)
                       AND (cl.clinic_id IS NULL OR c.clinic_id = cl.clinic_id)
                       AND CAST(c.booking_datetime AS DATE) = CAST(@booking_datetime AS DATE)
                    WHERE a.is_active = 1
                      AND a.priority_for_doctor_consulting IS NOT NULL
                    ORDER BY a.priority_for_doctor_consulting, cl.clinic_name;";
        }
        internal static string physiotherapy_timings_select()
        {
            return $@"
                    ;WITH Clinics AS (
                        SELECT DISTINCT
                            cm.clinic_id,
                            cm.clinic_name,
                            cm.area_name,
                            cm.city
                        FROM {Tbl.physiotherapy_day_time} pdt
                        INNER JOIN {Tbl.clinic_master} cm
                            ON cm.clinic_id = pdt.clinic_id
                           AND cm.is_active = 1
                        WHERE pdt.is_active = 1
                          AND pdt.physiotherapy_available_id = @physiotherapy_available_id
                          AND (@clinic_id IS NULL OR cm.clinic_id = @clinic_id)
                          AND (@area_name IS NULL OR @area_name = '' OR cm.area_name LIKE '%' + @area_name + '%')
                          AND (@main_city IS NULL OR @main_city = '' OR cm.city LIKE '%' + @main_city + '%')
                    ),
                    ClinicsOrOneNull AS (
                        SELECT * FROM Clinics
                        UNION ALL
                        SELECT NULL, NULL, NULL, NULL
                        WHERE NOT EXISTS (SELECT 1 FROM Clinics)
                    )
                    SELECT
                        a.consultation_timings_id,
                        a.consultation_time,

                        cl.clinic_id,
                        cl.clinic_name,
                        cl.area_name,
                        cl.city,

                        CASE
                            WHEN (
                                @physiotherapy_available_id IS NOT NULL
                                AND b.physiotherapy_day_time_id IS NOT NULL
                                AND (c.booking_datetime IS NULL OR c.cancel_datetime IS NOT NULL)
                            )
                            THEN 'Available'
                            ELSE 'Not Available'
                        END AS is_available
                    FROM {Tbl.consultation_timings} a
                    CROSS JOIN ClinicsOrOneNull cl
                    LEFT JOIN {Tbl.physiotherapy_day_time} b
                        ON b.consultation_timings_id = a.consultation_timings_id
                       AND b.is_active = 1
                       AND b.physiotherapy_available_id = @physiotherapy_available_id
                       AND (cl.clinic_id IS NULL OR b.clinic_id = cl.clinic_id)
                    LEFT JOIN {Tbl.physiotheraphy_booking} c
                        ON c.consultation_timings_id = a.consultation_timings_id
                       AND c.booking_status = 'booking'
                       AND (@physiotherapy_available_id IS NOT NULL)
                       AND (cl.clinic_id IS NULL OR c.clinic_id = cl.clinic_id)
                       AND CAST(c.booking_datetime AS DATE) = CAST(@booking_datetime AS DATE)
                    WHERE a.is_active = 1
                      AND a.priority_for_doctor_consulting IS NOT NULL
                    ORDER BY a.priority_for_doctor_consulting, cl.clinic_name;";
        }
        #endregion
    }
    //public class GetDoctorAvailableTimeingListReqDTO
    //{
    //    public DateTime? booking_datetime { get; set; }
    //    public string day_type { get; set; }
    //    public long doctors_id { get; set; }
    //    public long? clinic_id { get; set; }
    //    public int consult_type_id { get; set; }
    //    public long? available_id { get; set; }

    //    #region Query
    //    internal static string days_select()
    //    {
    //        return $@"SELECT b.available_id
    //                FROM {Tbl.days} AS a
    //                LEFT JOIN {Tbl.doctor_available} AS b
    //                ON a.day_id = b.day_id AND (b.consult_type_id = @consult_type_id AND b.doctors_id = @doctors_id AND b.is_active = 1)
    //                WHERE a.day_type = @day_type";
    //    }

    //    internal static string consultation_timings_select()
    //    {
    //        return $@"select 
    //                a.consultation_timings_id,
    //                a.consultation_time,
    //                CASE
    //                    WHEN (day_time_id IS NOT NULL AND (c.booking_datetime is null or(c.booking_datetime is not null and c.cancel_datetime is not null)) ) THEN 'Available'    
    //                    ELSE 'Not Available'
    //                END AS is_available
    //                from {Tbl.consultation_timings} as a
    //                left join {Tbl.doctor_day_time} as b
    //                on a.consultation_timings_id = b.consultation_timings_id and (b.is_active = 1 and (@clinic_id IS NULL OR b.clinic_id = @clinic_id) and b.available_id = @available_id)  
    //                LEFT JOIN {Tbl.consultation_bookings} AS c
    //                ON b.consultation_timings_id = c.consultation_timings_id AND ( booking_status = 'booking' AND CAST(c.booking_datetime AS DATE) = CAST(@booking_datetime AS DATE))
    //                where a.is_active = 1 and a.priority_for_doctor_consulting is not null
    //                order by priority_for_doctor_consulting";
    //    }
    //    #endregion
    //}

    public class End_Call_ConsultationReqDTO
    {
        public long consultation_bookings_id { get; set; }
        public string booking_status { get; set; }
        public string payment_status { get; set; }
        public DateTime? completed_datetime { get; set; }
        public DateTime? cancel_datetime { get; set; }
        public long? consultation_notes_id { get; set; }
        public string cancelled_by { get; set; }
        public string cancelled_reason { get; set; }
        public string notes { get; set; }

        #region Query

        internal static string consultation_bookings_update()
        {
            return $@"UPDATE {Tbl.consultation_bookings}
                    SET  completed_datetime = @completed_datetime, cancel_datetime = @cancel_datetime, booking_status = @booking_status, cancelled_by = @cancelled_by, reason = @cancelled_reason
                    WHERE consultation_bookings_id = @consultation_bookings_id;";
        }

        internal static string consultation_notes_select()
        {
            return $@"Select consultation_notes_id 
                    FROM {Tbl.consultation_notes}
                    WHERE consultation_bookings_id = @consultation_bookings_id;";
        }

        internal static string consultation_notes_insert()
        {
            return $@"INSERT INTO {Tbl.consultation_notes}
                    (consultation_bookings_id, notes)
                    VALUES(@consultation_bookings_id, @notes);";
        }

        internal static string consultation_notes_update()
        {
            return $@"UPDATE {Tbl.consultation_notes}
                    SET notes = notes,modified_datetime = GETDATE()
                    WHERE consultation_notes_id = @consultation_notes_id AND consultation_bookings_id = @consultation_bookings_id";
        }


        #endregion

    }

    public class ReminderSchedulerResDTO
    {
        public long booking_id { get; set; }
        public Guid gu_id { get; set; }

        public DateTime? booking_datetime { get; set; }

        public int? consult_type_id { get; set; }
        public string consult_type { get; set; }

        public TimeSpan? consultation_time { get; set; }

        public long? patient_id { get; set; }
        public string patient_name { get; set; }
        public string patient_phone_no { get; set; }
        public Guid? patient_gu_id { get; set; }

        public long? doctors_id { get; set; }
        public string doctor_name { get; set; }
        public string doctor_phone_no { get; set; }
        public Guid? doctor_gu_id { get; set; }

        public string clinic_name { get; set; }
        public string direction_link { get; set; }

        public int minutes_remaining { get; set; }

        #region Query
        internal static string consultation_bookings_select()
        {
            return $@"SELECT a.consultation_bookings_id as booking_id,
                    a.gu_id,
                    a.booking_datetime, 
                    a.consult_type_id,
                    d.constult_type as consult_type,
                    b.consultation_time,
                    c.patient_id,
                    c.patient_name,
					c.phone_no as patient_phone_no,
                    c.gu_id as patient_gu_id,
                    e.doctors_id, 
                    e.doctor_name,
					e.phone_no as doctor_phone_no,
                    e.gu_id as doctor_gu_id,
					f.direction_link,
					f.google_review_link,
					 DATEDIFF(MINUTE, CONVERT(TIME, SYSDATETIME()), b.consultation_time) AS minutes_remaining,
                    CASE 
                        WHEN DATEDIFF(MINUTE, CONVERT(TIME, SYSDATETIME()), b.consultation_time) > 0 
                        THEN 'Upcoming'
                        WHEN DATEDIFF(MINUTE, CONVERT(TIME, SYSDATETIME()), b.consultation_time) < 0 
                        THEN 'Passed'
                        ELSE 'Now'
                    END AS status

                    FROM {Tbl.consultation_bookings} AS a
                    LEFT JOIN {Tbl.consultation_timings} AS b
                    ON a.consultation_timings_id = b.consultation_timings_id
                    LEFT JOIN {Tbl.patients} AS c
                    ON a.patient_id = c.patient_id and c.is_active = 1
                    LEFT JOIN {Tbl.consult_type} AS d
                    ON a.consult_type_id = d.consult_type_id
                    LEFT JOIN {Tbl.doctors} AS e
                    ON a.doctors_id = e.doctors_id
					LEFT JOIN {Tbl.clinic_master} AS f
					ON a.clinic_id = f.clinic_id
                    WHERE a.is_active = 1
                    AND (@doctors_id IS NULL OR a.doctors_id = @doctors_id)
                    AND (@patient_id IS NULL OR a.patient_id = @patient_id)
                    AND (@consult_type_id IS NULL OR a.consult_type_id = @consult_type_id)
                    AND a.booking_status = 'booking'
                    AND CAST(a.booking_datetime AS DATE) = CAST(GETDATE() AS DATE)
                    AND CONVERT(TIME, DATEADD(MINUTE, 20, SYSDATETIME())) > b.consultation_time
                    AND b.consultation_time BETWEEN 
                            CONVERT(TIME, DATEADD(MINUTE, -20, SYSDATETIME())) AND 
                            CONVERT(TIME, DATEADD(MINUTE, 30, SYSDATETIME()));";
        }

        internal static string physiotherapy_bookings_select()
        {
            return $@"
                        SELECT
                            a.physiotheraphy_bookings_id AS booking_id,
                            a.gu_id,
                            a.booking_datetime,
                            a.consult_type_id,
                            ct.constult_type AS consult_type,
                            t.consultation_time,

                            p.patient_id,
                            p.patient_name,
                            p.phone_no AS patient_phone_no,
                            p.gu_id AS patient_gu_id,

                            d.doctors_id,
                            d.doctor_name,
                            d.phone_no AS doctor_phone_no,
                            d.gu_id AS doctor_gu_id,

                            cm.direction_link,
                            cm.google_review_link,

                            DATEDIFF(MINUTE, CONVERT(TIME, SYSDATETIME()), t.consultation_time) AS minutes_remaining,

                            CASE
                                WHEN DATEDIFF(MINUTE, CONVERT(TIME, SYSDATETIME()), t.consultation_time) > 0 THEN 'Upcoming'
                                WHEN DATEDIFF(MINUTE, CONVERT(TIME, SYSDATETIME()), t.consultation_time) < 0 THEN 'Passed'
                                ELSE 'Now'
                            END AS status

                        FROM {Tbl.physiotheraphy_booking} a

                        LEFT JOIN {Tbl.consultation_timings} t
                            ON a.consultation_timings_id = t.consultation_timings_id

                        LEFT JOIN {Tbl.patients} p
                            ON a.patient_id = p.patient_id
                            AND p.is_active = 1

                        LEFT JOIN {Tbl.consult_type} ct
                            ON a.consult_type_id = ct.consult_type_id

                        LEFT JOIN {Tbl.doctors} d
                            ON a.doctors_id = d.doctors_id

                        LEFT JOIN {Tbl.clinic_master} cm
                            ON a.clinic_id = cm.clinic_id

                        WHERE a.is_active = 1
                        AND (@doctors_id IS NULL OR a.doctors_id = @doctors_id)
                        AND (@patient_id IS NULL OR a.patient_id = @patient_id)
                        AND (@consult_type_id IS NULL OR a.consult_type_id = @consult_type_id)
                        AND a.booking_status = 'booking'
                        AND a.consult_type_id IN (3,4,5)
                        AND CAST(a.booking_datetime AS DATE) = CAST(GETDATE() AS DATE)
                        AND CONVERT(TIME, DATEADD(MINUTE, 20, SYSDATETIME())) > t.consultation_time
                        AND t.consultation_time BETWEEN
                            CONVERT(TIME, DATEADD(MINUTE, -20, SYSDATETIME()))
                            AND CONVERT(TIME, DATEADD(MINUTE, 30, SYSDATETIME()));
                        ";
        }

        #endregion
    }
}

public class Get_15Mins_Upcomming_AppointmentListResDTO
{
    public long consultation_bookings_id { get; set; }
    public Guid gu_id { get; set; }
    public DateTime? booking_datetime { get; set; }
    public int? consult_type_id { get; set; }
    public string constult_type { get; set; }
    public TimeSpan? consultation_time { get; set; }
    public long? patient_id { get; set; }
    public string patient_name { get; set; }
    public Guid patient_gu_id { get; set; }
    public long? doctors_id { get; set; }
    public string doctor_name { get; set; }
    public Guid doctor_gu_id { get; set; }

    #region Query
    internal static string consultation_bookings_select()
    {
        return $@"SELECT a.consultation_bookings_id,
                    a.gu_id,
                    a.booking_datetime, 
                    a.consult_type_id,
                    d.constult_type,
                    b.consultation_time,
                    c.patient_id,
                    c.patient_name,
                    c.gu_id as patient_gu_id,
                    e.doctors_id, 
                    e.doctor_name,
                    e.gu_id as doctor_gu_id
                    FROM {Tbl.consultation_bookings} AS a
                    LEFT JOIN {Tbl.consultation_timings} AS b
                    ON a.consultation_timings_id = b.consultation_timings_id
                    LEFT JOIN {Tbl.patients} AS c
                    ON a.patient_id = c.patient_id and c.is_active = 1
                    LEFT JOIN {Tbl.consult_type} AS d
                    ON a.consult_type_id = d.consult_type_id
                    LEFT JOIN {Tbl.doctors} AS e
                    ON a.doctors_id = e.doctors_id
                    WHERE a.is_active = 1
                    AND (@doctors_id IS NULL OR a.doctors_id = @doctors_id)
                    AND (@patient_id IS NULL OR a.patient_id = @patient_id)
                    AND (@consult_type_id IS NULL OR a.consult_type_id = @consult_type_id)
                    AND a.booking_status = 'booking'
                    AND CAST(a.booking_datetime AS DATE) = CAST(GETDATE() AS DATE)
                    AND CONVERT(TIME, DATEADD(MINUTE, 30, SYSDATETIME())) > b.consultation_time
                    AND b.consultation_time BETWEEN 
                            CONVERT(TIME, DATEADD(MINUTE, -30, SYSDATETIME())) AND 
                            CONVERT(TIME, DATEADD(MINUTE, 30, SYSDATETIME()));";
    }

    #endregion
}

public class GetAgoraTokenReqDTO
{
    public string channelName { get; set; }
    public string callerType { get; set; }
}


public class Consultation_Reminding_SchedularResDTO
{
    public long consultation_bookings_id { get; set; }
    public Guid? gu_id { get; set; }
    public DateTime? booking_datetime { get; set; }
    public int? consult_type_id { get; set; }
    public string constult_type { get; set; }
    public TimeSpan consultation_time { get; set; }
    public long? patient_id { get; set; }
    public string patient_name { get; set; }
    public string patient_phone_no { get; set; }
    public Guid? patient_gu_id { get; set; }
    public long? doctors_id { get; set; }
    public string doctor_name { get; set; }
    public string doctor_phone_no { get; set; }
    public Guid? doctor_gu_id { get; set; }
    public string direction_link { get; set; }
    public string google_review_link { get; set; }
    public int? minutes_remaining { get; set; }
    public string status { get; set; }


    #region Query

    internal static string consultation_bookings_select()
    {
        return $@"SELECT a.consultation_bookings_id,
                    a.gu_id,
                    a.booking_datetime, 
                    a.consult_type_id,
                    d.constult_type,
                    b.consultation_time,
                    c.patient_id,
                    c.patient_name,
					c.phone_no as patient_phone_no,
                    c.gu_id as patient_gu_id,
                    e.doctors_id, 
                    e.doctor_name,
					e.phone_no as doctor_phone_no,
                    e.gu_id as doctor_gu_id,
					f.direction_link,
					f.google_review_link,
					 DATEDIFF(MINUTE, CONVERT(TIME, SYSDATETIME()), b.consultation_time) AS minutes_remaining,
    CASE 
        WHEN DATEDIFF(MINUTE, CONVERT(TIME, SYSDATETIME()), b.consultation_time) > 0 
        THEN 'Upcoming'
        WHEN DATEDIFF(MINUTE, CONVERT(TIME, SYSDATETIME()), b.consultation_time) < 0 
        THEN 'Passed'
        ELSE 'Now'
    END AS status

                    FROM {Tbl.consultation_bookings} AS a
                    LEFT JOIN {Tbl.consultation_timings} AS b
                    ON a.consultation_timings_id = b.consultation_timings_id
                    LEFT JOIN {Tbl.patients} AS c
                    ON a.patient_id = c.patient_id and c.is_active = 1
                    LEFT JOIN {Tbl.consult_type} AS d
                    ON a.consult_type_id = d.consult_type_id
                    LEFT JOIN {Tbl.doctors} AS e
                    ON a.doctors_id = e.doctors_id
					LEFT JOIN {Tbl.clinic_master} AS f
					ON a.clinic_id = f.clinic_id
                    WHERE a.is_active = 1
                    AND (@doctors_id IS NULL OR a.doctors_id = @doctors_id)
                    AND (@patient_id IS NULL OR a.patient_id = @patient_id)
                    AND (@consult_type_id IS NULL OR a.consult_type_id = @consult_type_id)
                    AND a.booking_status = 'booking'
                    AND CAST(a.booking_datetime AS DATE) = CAST(GETDATE() AS DATE)
                    AND CONVERT(TIME, DATEADD(MINUTE, 20, SYSDATETIME())) > b.consultation_time
                    AND b.consultation_time BETWEEN 
                            CONVERT(TIME, DATEADD(MINUTE, -20, SYSDATETIME())) AND 
                            CONVERT(TIME, DATEADD(MINUTE, 30, SYSDATETIME()));";
    }

    #endregion
}


