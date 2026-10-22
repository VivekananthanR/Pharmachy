using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class PhysiotheraphyReqDTO
    {
    }


    public class AddUpdate_Physiotheraphy_specialty_typeReqDTO
    {
        public long? physiotherapy_specialty_type_id { get; set; }

        public Guid gu_id { get; set; }

        public string specialty_type { get; set; }

        public long? priority { get; set; }

        public long? created_by { get; set; }

        public DateTime? created_datetime { get; set; }

        public long? deleted_by { get; set; }

        public DateTime? deleted_datetime { get; set; }

        public bool? is_active { get; set; } = true;

        public IFormFile? img_name { get; set; }

        public decimal? home_fee { get; set; }
        public decimal? clinic_fee { get; set; }
        public decimal? online_fee { get; set; }


        #region  Query  

        public static string tbl_physiotherapy_specialty_type_mast_insert()
        {



            return $@" INSERT INTO {Tbl.physiotherapy_specialty_type_mast}
            (
                gu_id,
                specialty_type,
                is_active,
                created_datetime,
                created_by,
                priority
            )
                    VALUES
                    (
                        @gu_id,
                        @specialty_type,
                        @is_active,
                        GETDATE(),
                        @created_by,
                        ISNULL((SELECT MAX(priority) + 1 FROM {Tbl.physiotherapy_specialty_type_mast}), 1)
                    );

            SELECT CAST(SCOPE_IDENTITY() AS BIGINT); ";
        }


        public static string tbl_physiotherapy_specialty_type_mast_update()
        {
            return $@"
                    UPDATE {Tbl.physiotherapy_specialty_type_mast}
                    SET
                        specialty_type = @specialty_type,
                        is_active = @is_active
                    WHERE physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id";
        }

        public static string physiotherapy_specialty_type_img_insert()
        {
            return $@"UPDATE {Tbl.physiotherapy_specialty_type_mast}
                    SET img_name = @File_path
                    WHERE  physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id";
        }
        internal static string physiotherapy_specialty_type_get_img()
        {
            return $@"SELECT img_name FROM {Tbl.physiotherapy_specialty_type_mast} 
              WHERE physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id";
        }
        public static string physiotherapy_specialty_type_get_guid()
        {
            return $@"
                    SELECT gu_id
                    FROM {Tbl.physiotherapy_specialty_type_mast}
                    WHERE physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id";
        }


        internal static string tbl_physiotherapy_specialty_mast_select()
        {
            return $@"SELECT 
                physiotherapy_specialty_type_id,
                gu_id,
                specialty_type,
                img_name,
                priority,
                is_active
            FROM {Tbl.physiotherapy_specialty_type_mast}
            WHERE is_active = 1
            AND (@specialty_type IS NULL OR specialty_type LIKE '%' + @specialty_type + '%')
            ORDER BY priority ASC;";
        }
        public static string tbl_physiotherapy_specialty_type_trans_insert()
        {
            return @"
        INSERT INTO tbl_physiotherapy_specialty_type_trans
        (
            physiotherapy_specialty_type_id,
            home_fee,
            clinic_fee,
            online_fee
        )
        VALUES
        (
            @physiotherapy_specialty_type_id,
            @home_fee,
            @clinic_fee,
            @online_fee
        );";
        }
        public static string tbl_physiotherapy_specialty_type_trans_update()
        {
            return @"
        UPDATE tbl_physiotherapy_specialty_type_trans
        SET
            home_fee = @home_fee,
            clinic_fee = @clinic_fee,
            online_fee = @online_fee
        WHERE physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id";
        }

        public static string tbl_physiotherapy_specialty_with_fee_select()
        {
            return $@"
        SELECT 
            m.physiotherapy_specialty_type_id,
            m.specialty_type,
            m.img_name,
            m.is_active,
            t.home_fee,
            t.clinic_fee,
            t.online_fee

        FROM {Tbl.physiotherapy_specialty_type_mast} m
        LEFT JOIN {Tbl.physiotherapy_specialty_type_trans} t
            ON m.physiotherapy_specialty_type_id = t.physiotherapy_specialty_type_id

        WHERE m.is_active = 1";
        }
        #endregion
    }


    public class GetPhysiotheraphySpecialityType_SPReqDTO
    {
        public long physiotherapy_specialty_type_id { get; set; }
        public Guid? gu_id { get; set; }
        public string specialty_type { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;

        #region Query

        internal static string physiotherapy_specialty_type_select(GetPhysiotheraphySpecialityType_SPReqDTO obj)
        {
            string condition = $@"
                            (@physiotherapy_specialty_type_id = 0 OR dst.physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id)
                            AND dst.is_active = 1
                            AND (@gu_id IS NULL OR dst.gu_id = @gu_id)
                            AND (@specialty_type IS NULL OR @specialty_type = '' 
                                 OR dst.specialty_type LIKE '%' + @specialty_type + '%')";

            string query = $@"
                            SELECT COUNT(1) AS totalRecord 
                            FROM {Tbl.physiotherapy_specialty_type_mast} dst
                            WHERE {condition};
                            SELECT 
                                dst.physiotherapy_specialty_type_id, 
                                dst.gu_id, 
                                dst.specialty_type, 
                                dst.img_name, 
                                dst.priority
                            FROM {Tbl.physiotherapy_specialty_type_mast} dst
                            WHERE {condition}
                            ORDER BY dst.priority, dst.physiotherapy_specialty_type_id";

            return query += (obj.pageSize == 0)
                ? ";"
                : " OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }

        #endregion
    }

    public class UpdatePhysiotherapySpecialtyTypePriorityReqDTO
    {
        public List<PhysiotherapyPriorityItem> items { get; set; }
        public long? created_by { get; set; }

        public class PhysiotherapyPriorityItem
        {
            public long physiotherapy_specialty_type_id { get; set; }
            public long priority { get; set; }
        }


        #region Query

        // temp set to avoid unique clash (optional but safest)
        internal static string temp_priority_reset()
        {
            return $@"
            UPDATE {Tbl.physiotherapy_specialty_type_mast}
            SET priority = priority + 30
            WHERE is_active = 1;";
        }

        internal static string priority_update()
        {
            return $@"
            UPDATE {Tbl.physiotherapy_specialty_type_mast}
            SET priority = @priority,
                created_by = ISNULL(@created_by, created_by),
                created_datetime = GETDATE()
            WHERE physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id
              AND is_active = 1;";
        }

        #endregion

    }

    //Master physiotheraphy doctor lis DTO
    public class GetAvailableDoctorPhysiotheraphyReqDTO
    {
        public long doctors_id { get; set; }
        public long physiotherapy_specialty_type_id { get; set; }
        public string doctor_name { get; set; }
        public string specialty_type { get; set; }
        public bool? is_available_at_clinic { get; set; }
        public string phone_no { get; set; }
        public long main_city_id { get; set; }
        public string main_city { get; set; }
        public bool? is_available_on_call { get; set; }
        public bool? is_active { get; set; }


        #region Query
        internal static string physiotherapy_doctors_specialty_type_select()
        {
            return $@"
                    SELECT DISTINCT
                        d.doctors_id,
                        d.doctor_name,
                        pst.specialty_type,
                        d.is_available_at_clinic,
                        d.is_available_on_call,
                        d.phone_no,
                        d.city AS main_city,
                        d.is_active
                    FROM {Tbl.doctors} d
                    INNER JOIN {Tbl.doctor_physiotheraphy_trans} t
                        ON d.doctors_id = t.doctors_id
                    INNER JOIN {Tbl.physiotherapy_specialty_type_mast} pst
                        ON t.physiotherapy_specialty_type_id = pst.physiotherapy_specialty_type_id
                    where pst.is_active= 1";
        }
        #endregion
    }

    public class GetAvailableDoctorPhysiotheraphyResDTO
    {
        public long doctors_id { get; set; }
        public string doctor_name { get; set; }
        public bool is_available_at_clinic { get; set; }
        public bool is_available_on_call { get; set; }
        public bool is_active { get; set; }
    }



    public class PhysiotheraphyBookingReqDTO
    {
        public long physiotheraphy_bookings_id { get; set; }
        public Guid gu_id { get; set; }
        public long doctors_id { get; set; }
        public string? doctor_name { get; set; }
        public string img_name { get; set; }
        public long patient_id { get; set; }
        public int physiotheraphy_consult_type_id { get; set; }
        public long physiotherapy_day_time_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public DateTime? booking_datetime { get; set; }
        public DateTime? completed_datetime { get; set; }
        public DateTime? cancel_datetime { get; set; }
        public string booking_status { get; set; }
        public string? payment_status { get; set; }
        public double amount { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool is_active { get; set; }
        public string? payment_method { get; set; }
        public DateTime? payment_datetime { get; set; }
        public string? transaction_id { get; set; }
        public long? clinic_id { get; set; }


        #region Query

        internal static string physiotheraphy_bookings_insert()
        {
            return $@"INSERT INTO {Tbl.physiotheraphy_booking}
                    (doctors_id, patient_id, physiotheraphy_consult_type_id, consultation_timings_id,
                    booking_datetime,booking_status, payment_status, amount, clinic_id)
                    VALUES(@doctors_id, @patient_id, @physiotheraphy_consult_type_id, @consultation_timings_id, 
                    @booking_datetime, @booking_status, @payment_status, @amount, @clinic_id);";
        }

        internal static string physiotheraphy_bookings_update()
        {
            return $@"UPDATE {Tbl.physiotheraphy_booking}
                    SET doctors_id = @doctors_id, patient_id = @patient_id, physiotheraphy_consult_type_id = @physiotheraphy_consult_type_id,
                    consultation_timings_id = @consultation_timings_id,	booking_datetime = @booking_datetime,
                    completed_datetime = @completed_datetime, cancel_datetime = @cancel_datetime, booking_status = @booking_status,	
                    payment_status = @payment_status, amount = @amount, clinic_id = @clinic_id
                    WHERE physiotheraphy_bookings_id = @physiotheraphy_bookings_id;";
        }

        internal static string physiotheraphy_bookings_select()
        {
            return $@"SELECT a.physiotheraphy_bookings_id,
                        a.gu_id,
                        a.doctors_id,   
						c.doctor_name,
                        c.img_name,
                        a.patient_id,
                        a.physiotheraphy_consult_type_id,
                        a.consultation_timings_id,
						d.consultation_time,
                        a.booking_datetime,
                        a.completed_datetime,
                        a.cancel_datetime,
                        a.booking_status,
                        a.payment_status,
                        a.amount,
						b.payment_method,
						b.payment_datetime,
						b.payment_status,
						b.transaction_id,
                        a.created_datetime,
                        a.clinic_id,
                        a.is_active 
                        FROM {Tbl.physiotheraphy_booking} AS a
						LEFT JOIN {Tbl.payment_details}  AS b						
						ON a.physiotheraphy_bookings_id = b.physiotheraphy_bookings_id
						LEFT JOIN {Tbl.doctors} AS c
						ON a.doctors_id = c.doctors_id
						LEFT JOIN {Tbl.physiotherapy_day_time} as d
						ON a.consultation_timings_id = d.consultation_timings_id
                        WHERE (@physiotheraphy_bookings_id = 0 OR a.physiotheraphy_bookings_id = @physiotheraphy_bookings_id)
                        AND (@doctors_id = 0 OR a.doctors_id = @doctors_id)
                        AND (@patient_id = 0 OR a.patient_id = @patient_id)
                        AND (@booking_status IS NULL OR a.booking_status = @booking_status)
                        ORDER BY a.physiotheraphy_bookings_id DESC;";
        }


        internal static string Reschedule_consultation_bookings_update()
        {
            return $@"UPDATE {Tbl.physiotheraphy_booking}
                    SET booking_datetime = @booking_datetime, consultation_timings_id = @consultation_timings_id
                    WHERE physiotheraphy_bookings_id = @physiotheraphy_bookings_id";
        }

        #endregion
    }

    public class PhysiotheraphyAppointmentBookingResDTO
    {
        public long patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public long? doctors_id { get; set; }
        public string doctor_name { get; set; }
        public string doctor_phone_no { get; set; }
        public long? physiotherapy_specialty_type_id { get; set; }
        public string specialty_type { get; set; }
        public DateTime? booking_datetime { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan consultation_time { get; set; }
        public long physiotheraphy_day_time_id { get; set; }
        public string direction_link { get; set; }
        public Guid? patient_gu_id { get; set; }
        public Guid? doc_gu_id { get; set; }

        internal static string Physiotheraphy_appointmentBooking_trigger_message()
        {
            return $@"
                    SELECT a.patient_id,
                    b.patient_name,
                    b.phone_no,
                    a.doctors_id,
                    c.doctor_name,
                    c.phone_no as doctor_phone_no,
                    d.physiotherapy_specialty_type_id,
                    d.specialty_type,
                    a.booking_datetime,
                    a.consultation_timings_id,
                    g.physiotherapy_day_time_id,
                    g.day_id,
                    f.direction_link,
                    b.gu_id as patient_gu_id, c.gu_id as doc_gu_id

                    FROM {Tbl.physiotheraphy_booking} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id

                    LEFT JOIN {Tbl.doctors} AS c
                    ON a.doctors_id = c.doctors_id

                    LEFT JOIN {Tbl.doctor_physiotheraphy_trans} AS d
                    ON c.doctors_id = d.doctors_id

                    LEFT JOIN {Tbl.clinic_doctor} AS e
                    ON c.doctors_id = e.doctors_id

                    LEFT JOIN {Tbl.clinic_master} AS f
                    ON e.clinic_id = f.clinic_id

                    LEFT JOIN {Tbl.physiotherapy_day_time} AS g
                    ON a.consultation_timings_id = g.consultation_timings_id

                    WHERE physiotheraphy_bookings_id = @physiotheraphy_bookings_id;";
        }

    }
    public class PhysiotheraphyBookingReqDTOV2
    {
        public long? physiotheraphy_bookings_id { get; set; }
        public Guid gu_id { get; set; }
        public long patient_id { get; set; }
        public long? doctors_id { get; set; }
        public long physiotherapy_specialty_type_id { get; set; }
        public int physiotheraphy_consult_type_id { get; set; }//consult_type_id
        public long? consultation_timings_id { get; set; }
        public TimeSpan? consultation_timing { get; set; }
        public DateTime? booking_datetime { get; set; }
        public DateTime? completed_datetime { get; set; }
        public DateTime? cancel_datetime { get; set; }
        public string booking_status { get; set; }
        public double amount { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool is_active { get; set; }
        public long? clinic_id { get; set; }
        public long? address_id { get; set; }
        public long? cancelled_by { get; set; }
        public string? reason { get; set; }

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
        public string? order_from { get; set; }



        #region Query
        internal static string physio_booking_insert()
        {
            return $@" insert into {Tbl.physiotheraphy_booking}
                        (patient_id,physiotherapy_specialty_type_id,consult_type_id,consultation_timings_id,booking_datetime,booking_status,payment_status,amount,clinic_id,address_id,order_from,doctors_id)
                       values(@patient_id,@physiotherapy_specialty_type_id,@physiotheraphy_consult_type_id,@consultation_timings_id,@booking_datetime,@booking_status,@booking_payment_status,@amount,@clinic_id,@address_id,@order_from,@doctors_id)";
        }

        internal static string physio_booking_update()
        {
            return $@"update {Tbl.physiotheraphy_booking}
                        set patient_id = @patient_id,physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id,consult_type_id=@physiotheraphy_consult_type_id,consultation_timings_id=@consultation_timings_id,booking_datetime=@booking_datetime,
                            completed_datetime=@completed_datetime,cancel_datetime=@cancel_datetime,booking_status=@booking_status,payment_status=@booking_payment_status,amount=@amount,
                            clinic_id=@clinic_id,address_id=@address_id,cancelled_by=@cancelled_by,reason=@reason,servicer_name=@servicer_name
                            where physiotheraphy_bookings_id =@physiotheraphy_bookings_id and is_active=1 ";
        }
        #endregion


    }

    public class PhysiotheraphyBookingResDTOV2
    {
        public long physiotheraphy_bookings_id { get; set; }
        public long consult_type_id { get; set; }
        public string consult_type { get; set; }
        public Guid? patient_gu_id { get; set; }
        public Guid? doctor_gu_id { get; set; }
        public string patient_name { get; set; }
        public string patient_phone_no { get; set; }
        public DateTime? booking_datetime { get; set; }
        public long? consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public long? physiotherapy_specialty_type_id { get; set; }
        public string specialty_type { get; set; }
        public long? clinic_id { get; set; }
        public string? clinic_phone_no { get; set; }
        public string clinic_name { get; set; }
        public string clinic_area_name { get; set; }
        public string direction_link { get; set; }

        public long doctors_id { get; set; }
        public string doctor_name { get; set; }
        public string doctor_phone_no { get; set; }

        public long? address_id { get; set; }

        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string postal_code { get; set; }

        #region Query
        internal static string physio_booking_trigger_message()
        {
            return $@" SELECT
                    a.physiotheraphy_bookings_id,
                    ctm.consult_type_id,
                    ctm.constult_type,
                    b.patient_id,
                    b.patient_name,
                    b.phone_no as patient_phone_no,
                    d.physiotherapy_specialty_type_id,
                    d.specialty_type,
                    a.booking_datetime,
                    a.consultation_timings_id,
                    ct.consultation_time,
                    g.physiotherapy_day_time_id,
                    f.direction_link,
                    f.clinic_id,
                    f.wp_number as clinic_phone_no,
                    f.clinic_name,
                    f.area_name as clinic_area_name ,
                    b.gu_id as patient_gu_id,
                    dts.gu_id as doctor_gu_id,
                    dts.doctors_id ,
                    dts.doctor_name ,
                    dts.phone_no as doctor_phone_no,
                    ads.house_no_and_name,
                    ads.street_name, 
                    ads.area_name,
                    ads.city,
                    ads.postal_code

                    FROM {Tbl.physiotheraphy_booking} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id

                    LEFT JOIN {Tbl.address} AS ads
                    ON a.address_id = ads.address_id

                    LEFT JOIN {Tbl.physiotherapy_specialty_type_mast} AS d
                    ON a.physiotherapy_specialty_type_id = d.physiotherapy_specialty_type_id

                    LEFT JOIN {Tbl.doctors} AS dts
                    ON dts.doctors_id  = a.doctors_id 


                    LEFT JOIN {Tbl.clinic_master} AS f
                    ON a.clinic_id = f.clinic_id

                    LEFT JOIN {Tbl.physiotherapy_day_time} AS g
                    ON a.consultation_timings_id = g.consultation_timings_id

                    LEFT JOIN {Tbl.consultation_timings} AS ct
                    ON ct.consultation_timings_id = a.consultation_timings_id
                    left join tbl_consult_type as ctm
                    on ctm.consult_type_id = a.consult_type_id

                    WHERE a.physiotheraphy_bookings_id = @physiotheraphy_bookings_id;";
        }
        #endregion
    }

    public class GetPhysiotheraphyCurrentAvailableListReqDTO
    {
        public int consult_type_id { get; set; }
        public long doctors_id { get; set; }
        public int? day_id { get; set; }
        public long? available_id { get; set; }
        public long? clinic_id { get; set; }

        #region Query
        internal static string days_select()
        {
            return $@"SELECT a.day_id,
                        a.day_type, 
                        b.available_id,
                        b.consult_type_id
                        FROM {Tbl.days} AS a
                        LEFT JOIN {Tbl.doctor_available} AS b
                        ON a.day_id = b.day_id AND (b.consult_type_id = @consult_type_id AND b.doctors_id = @doctors_id AND b.is_active = 1)
                        WHERE (@day_id is null OR a.day_id = @day_id);";
        }

        internal static string consultation_timings_select()
        {
            return $@"select b.available_id,
                    b.day_time_id,
                    a.consultation_timings_id,
                    a.consultation_time,
                    b.clinic_id 
                    from {Tbl.consultation_timings} as a
                    left join {Tbl.doctor_day_time} as b
                    on a.consultation_timings_id = b.consultation_timings_id and (b.is_active = 1 and( @clinic_id IS NULL OR  b.clinic_id = @clinic_id) and b.available_id = @available_id)  
                    where a.is_active = 1 and a.priority_for_doctor_consulting is not null
                    order by priority_for_doctor_consulting ;";
        }

        #endregion
    }

    public class UpdatePhysiotheraphyAvailableTimeReqDTO
    {
        public long? physiotheraphy_day_time_id { get; set; }
        public long? doctors_id { get; set; }
        public long? clinic_id { get; set; }
        public int? day_id { get; set; }
        public long? consultation_timings_id { get; set; }
        public bool is_active { get; set; }
        public DateTime? booking_datetime { get; set; }

        #region Query

        //internal static string doctor_available_select()
        //{
        //    return $@"select available_id from {Tbl.doctor_available}
        //            where doctors_id = @doctors_id AND day_id = @day_id AND consult_type_id = @consult_type_id";
        //}
        //internal static string doctor_day_time_update()
        //{
        //    return $@"UPDATE {Tbl.doctor_day_time}
        //            SET available_id = @available_id, consultation_timings_id = @consultation_timings_id,
        //            clinic_id = @clinic_id, is_active = @is_active
        //            WHERE (day_time_id = @day_time_id)  
        //            OR (available_id = @available_id AND consultation_timings_id = @consultation_timings_id)";
        //}


        internal static string physiotherapy_day_time_insert()
        {
            return $@"INSERT INTO {Tbl.physiotherapy_day_time}
                    (doctors_id, consultation_timings_id,  clinic_id)
                    VALUES(@available_id, @consultation_timings_id, @clinic_id)";
        }

        internal static string doctor_available_insert()
        {
            return $@"INSERT INTO {Tbl.doctor_available}
                    (doctors_id, day_id, consult_type_id)
                    VALUES(@doctors_id, @day_id, @consult_type_id)";
        }

        internal static string doctor_available_update()
        {
            return $@"UPDATE {Tbl.doctor_available}
                    SET is_active = 1
                    WHERE available_id = @available_id";
        }

        internal static string days_select()
        {
            return $@"SELECT day_type 
                    FROM {Tbl.days}
                    WHERE day_id = @day_id";
        }

        internal static string consultation_bookings_select()
        {
            return $@"SELECT consult_type_id
                    FROM {Tbl.consultation_bookings}
                    WHERE CAST(booking_datetime AS DATE) = CAST(@booking_datetime AS DATE)
                    AND consultation_timings_id = @consultation_timings_id
                    AND consult_type_id = @consult_type_id
                    AND booking_status = 'booking' 
                    AND is_active = 1";
        }

        #endregion

    }

    public class BookingDetailesMasterReqDTO
    {
        public long physiotheraphy_bookings_id { get; set; }
        public long? patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public long consult_type_id { get; set; }
        public long? clinic_id { get; set; }
        public long? address_id { get; set; }
        public string address_name { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string state_name { get; set; }
        public string postal_code { get; set; }
        public long physiotherapy_specialty_type_id { get; set; }
        public string specialty_type { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public string cancelled_by { get; set; }
        public long cancelled_by_id { get; set; }
        public string reason { get; set; }
        public string servicer_name { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public DateTime? booking_datetime { get; set; }
        public DateTime? assigned_datetime { get; set; }
        public DateTime? completed_datetime { get; set; }
        public DateTime? cancel_datetime { get; set; }
        public string booking_status { get; set; }//all,assigned,booking,cancelled,completed
        public string payment_status { get; set; }//pending,completed,cancelled
        public double amount { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }

        #region Query
        internal static string bookingDetailsMasterSelect(BookingDetailesMasterReqDTO obj)
        {

            string conditon = $@" a.is_active = 1
                                and (@physiotheraphy_bookings_id = 0 or a.physiotheraphy_bookings_id = @physiotheraphy_bookings_id)
                                and (@patient_name is null or @patient_name = '' or c.patient_name like '%' + @patient_name + '%')
                                and (@from_date is null or @to_date  is null or
                                    (booking_datetime BETWEEN CAST(@from_date AS DATETIME)  AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME))) ))
                                and (@booking_status = 'all' or booking_status = @booking_status)
                                and(@clinic_id = 0 or a.clinic_id = @clinic_id)
                                and(@consult_type_id = 0 or a.consult_type_id = @consult_type_id)";

            return $@" select count(1) as totalRecord
                        from {Tbl.physiotheraphy_booking} as a
                              left join {Tbl.consult_type} as b
                                on a.consult_type_id = b.consult_type_id
                              left join {Tbl.patients} as c
                                on a.patient_id = c.patient_id
                              left join {Tbl.clinic_master} as d
                                on a.clinic_id = d.clinic_id
                        where {conditon};


                    select a.physiotheraphy_bookings_id,a.patient_id,a.consult_type_id,a.booking_status,a.booking_datetime,a.order_from,
                            a.payment_status,a.clinic_id,a.amount,c.patient_name,c.phone_no,d.area_name,c.patient_name,c.phone_no

                             from {Tbl.physiotheraphy_booking} as a
                              left join {Tbl.consult_type} as b
                                on a.consult_type_id = b.consult_type_id
                              left join {Tbl.patients} as c
                                on a.patient_id = c.patient_id
                              left join {Tbl.clinic_master} as d
                                on a.clinic_id = d.clinic_id
                             where {conditon}
                            ORDER BY {obj.sortColumn} {obj.orderBy}
                            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }

        internal static string GetbookingDetailsMasterSelect()
        {
            return $@"select a.physiotheraphy_bookings_id,a.order_from,a.booking_datetime,a.assigned_datetime,a.completed_datetime,a.patient_id,c.patient_name,c.phone_no,
                             a.cancel_datetime,a.physiotherapy_specialty_type_id,e.specialty_type,a.address_id,a.consult_type_id,a.clinic_id,
                             a.amount,a.servicer_name,a.booking_status,a.payment_status,a.reason,
                             COALESCE(f.address_name, d.clinic_name) AS address_name,
                             COALESCE(f.house_no_and_name, d.house_no_and_name) AS house_no_and_name,
                             COALESCE(f.street_name, d.street_name) AS street_name,
                             COALESCE(f.area_name, d.area_name) AS area_name,
                             COALESCE(f.city, d.city) AS city,
                             COALESCE(f.postal_code, d.postal_code) AS postal_code ,
                             ct.consultation_timings_id,
                             ct.consultation_time

                             from {Tbl.physiotheraphy_booking}  a
                             left join {Tbl.consult_type}  b
                             on a.consult_type_id = b.consult_type_id
                             left join {Tbl.patients}  c
                             on a.patient_id = c.patient_id
                             left join {Tbl.clinic_master}  d
                             on a.clinic_id = d.clinic_id
                             left join {Tbl.physiotherapy_specialty_type_mast} e
                             on e.physiotherapy_specialty_type_id = a.physiotherapy_specialty_type_id
                             left join {Tbl.address} f
                             on f.address_id = a.address_id
                             left join {Tbl.consultation_timings} as ct 
                             on ct.consultation_timings_id = a.consultation_timings_id
                             where a.is_active = 1 and a.physiotheraphy_bookings_id = @physiotheraphy_bookings_id";
        }

        internal static string UpdateBookingDetailesMaster()
        {
            return $@"UPDATE {Tbl.physiotheraphy_booking}
                     SET booking_status = @booking_status,
                      payment_status = @payment_status,
                      servicer_name = CASE 
                                         WHEN @booking_status = 'assigned' THEN @servicer_name
                                         ELSE servicer_name
                                      END,
                      reason = @reason,
                      assigned_datetime = CASE 
                                             WHEN @booking_status = 'assigned' THEN GETDATE()
                                             ELSE assigned_datetime
                                          END,
                      completed_datetime = CASE 
                                              WHEN @booking_status = 'completed' THEN GETDATE()
                                              ELSE completed_datetime
                                           END,
                      cancel_datetime = CASE 
                                           WHEN @booking_status = 'cancelled' THEN GETDATE()
                                           ELSE cancel_datetime
                                        END
                  WHERE physiotheraphy_bookings_id = @physiotheraphy_bookings_id 
                  AND is_active = 1";
        }

        #endregion
    }




}
